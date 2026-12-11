using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace KurirRobot
{
    public enum Direction { Up, Right, Down, Left }

    [RequireComponent(typeof(CourierView))]
    public sealed class CourierGame : MonoBehaviour
    {
        public const int BoardSize = 5;
        private const int DefaultCapacity = 8;
        private const int MaxCapacity = 12;

        [SerializeField] private bool guided = true;
        [SerializeField] private bool allowHints;
        [SerializeField, Range(DefaultCapacity, MaxCapacity)] private int commandCapacity = DefaultCapacity;
        [SerializeField] private bool showShortestRoute;
        [SerializeField] private Vector2Int start = Vector2Int.zero;
        [SerializeField] private Vector2Int parcel = new Vector2Int(2, 2);
        [SerializeField] private Vector2Int goal = new Vector2Int(4, 4);
        [SerializeField] private Vector2Int[] walls = System.Array.Empty<Vector2Int>();

        private static readonly Vector2Int[] Offsets =
        {
            new Vector2Int(0, -1), Vector2Int.right, new Vector2Int(0, 1), Vector2Int.left
        };

        private static readonly Direction[] TutorialRoute =
        {
            Direction.Down, Direction.Down, Direction.Right, Direction.Right,
            Direction.Right, Direction.Right, Direction.Down, Direction.Down
        };

        private enum Phase { TutorialCard, TutorialRun, Delivery, Complete }

        private readonly List<Direction> commands = new List<Direction>(DefaultCapacity);
        private CourierView view;
        private CourierAudio sound;
        private Phase phase;
        private Coroutine execution;
        private Vector2Int position;
        private Direction facing;
        private bool carrying;
        private int deliveriesCompleted;
        private bool gateOpen;
        private bool paused;
        private bool hintVisible;
        private int activeIndex = -1;
        private int errorIndex = -1;
        private int attempts;
        private int hints;
        private int steps;
        private string message;

        internal int CommandCapacity => Mathf.Clamp(commandCapacity, DefaultCapacity, MaxCapacity);
        internal int? ShortestRoute { get; private set; }
        internal WorkshopLevel Workshop { get; private set; }
        internal MarketLevel Market { get; private set; }
        internal GardenLevel Garden { get; private set; }
        internal CourierFlow.Chapter? StoryChapter => Garden != null ? CourierFlow.Chapter.Garden
            : Market != null ? CourierFlow.Chapter.Market
            : Workshop != null ? CourierFlow.Chapter.Workshop : null;

        private bool CanEdit => execution == null && !paused && phase is Phase.TutorialCard or Phase.Delivery;

        internal bool CanDrag(Direction direction, int source) =>
            CanEdit && (!guided || (source < 0 && direction == TutorialRoute[steps]));

        internal bool CanDrop(Direction direction, int source, int destination) =>
            CanDrag(direction, source) && destination >= 0 && destination < CommandCapacity &&
            (!guided || destination == steps);

        private void Awake()
        {
            view = GetComponent<CourierView>();
            sound = GetComponent<CourierAudio>();
            if (gameObject.scene.name == CourierFlow.Workshop)
            {
                Workshop = WorkshopLevel.Get(CourierFlow.StoryLevelIndex);
                start = Workshop.Start;
                parcel = Workshop.Parcel;
                goal = Workshop.Goal;
                walls = Workshop.Walls;
                commandCapacity = Workshop.Capacity;
            }
            else if (gameObject.scene.name == CourierFlow.Market)
            {
                Market = MarketLevel.Get(CourierFlow.StoryLevelIndex);
                start = Market.Start;
                walls = Market.Walls;
                commandCapacity = Market.Capacity;
            }
            else if (gameObject.scene.name == CourierFlow.Garden)
            {
                Garden = GardenLevel.Get(CourierFlow.StoryLevelIndex);
                start = Garden.Start;
                parcel = Garden.Parcel;
                goal = Garden.Goal;
                walls = Garden.Walls;
                commandCapacity = Garden.Capacity;
            }
            if (showShortestRoute)
                ShortestRoute = FindShortestRoute();
            view.Build(this, walls, guided, allowHints, sound);
            Restart();
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (phase != Phase.Complete && keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            {
                sound?.Play(CourierAudio.Effect.Click);
                TogglePause();
            }
        }

        public Direction? CommandAt(int index) =>
            index >= 0 && index < commands.Count ? commands[index] : null;

        public bool PlaceCard(Direction direction, int source, int destination)
        {
            if (!CanDrop(direction, source, destination))
                return false;

            if (guided)
            {
                commands.Add(direction);
                phase = Phase.TutorialRun;
                Present();
                return true;
            }
            else if (source >= 0)
            {
                if (source >= commands.Count)
                    return false;

                commands.RemoveAt(source);
                commands.Insert(Mathf.Min(destination, commands.Count), direction);
            }
            else if (destination >= commands.Count && commands.Count < CommandCapacity)
            {
                commands.Add(direction);
            }
            else if (destination < commands.Count)
            {
                commands[destination] = direction;
            }
            else
            {
                return false;
            }

            AfterEdit();
            return true;
        }

        public void ClickCard(Direction? direction, int index)
        {
            if (!CanEdit || guided)
                return;

            if (direction.HasValue)
            {
                if (commands.Count < CommandCapacity && PlaceCard(direction.Value, -1, commands.Count))
                    sound?.Play(CourierAudio.Effect.Click);
            }
            else if (index >= 0 && index < commands.Count)
            {
                commands.RemoveAt(index);
                AfterEdit();
                sound?.Play(CourierAudio.Effect.Click);
            }
        }

        public void Run()
        {
            if (!CanRun)
                return;

            if (guided)
            {
                if (steps == 0)
                    attempts++;
                execution = StartCoroutine(ExecuteRoute(steps, steps + 1));
                Present();
                return;
            }

            ResetBoard();
            attempts++;
            message = "Robot sedang membaca kartu dari kiri ke kanan.";
            execution = StartCoroutine(ExecuteRoute(0, commands.Count));
            Present();
        }

        private bool CanRun => !paused && execution == null &&
            (phase == Phase.TutorialRun || (phase == Phase.Delivery && commands.Count > 0));

        public void ResetRoute()
        {
            if (guided || phase == Phase.Complete || paused)
                return;

            StopRoute();
            ResetBoard();
            message = "Robot kembali ke awal. Edit kartu atau coba lagi.";
            Present();
        }

        public void ShowHint()
        {
            if (!allowHints || execution != null || paused || phase != Phase.Delivery || guided || hintVisible)
                return;

            hintVisible = true;
            hints++;
            message = carrying
                ? "Tujuan berikutnya adalah bendera hijau."
                : "Rencanakan rute dari awal ke paket kuning.";
            Present();
        }

        public void TogglePause()
        {
            if (phase == Phase.Complete)
                return;

            paused = !paused;
            // The movement coroutine owns the in-between position and resumes from there.
            Present(execution == null);
        }

        public void Restart()
        {
            if (phase == Phase.Complete)
                sound?.PlaySceneMusic();
            StopRoute();
            commands.Clear();
            phase = guided ? Phase.TutorialCard : Phase.Delivery;
            attempts = hints = 0;
            paused = false;
            ResetBoard();
            message = guided ? "" : RoutePrompt;
            Present();
        }

        private const string DeliveryPrompt = "Ambil paket, lalu antar ke bendera hijau.";
        private string RoutePrompt => Market != null ? "Antar kedua paket sesuai urutan Daftar Kiriman."
            : Garden != null ? "Ambil baki benih, lalu antar lewat jalur rata."
            : Workshop != null ? "Injak sakelar kuning untuk membuka pintu servis." : DeliveryPrompt;

        private IEnumerator ExecuteRoute(int firstIndex, int endIndex)
        {
            for (var index = firstIndex; index < endIndex; index++)
            {
                activeIndex = index;
                facing = commands[index];
                var target = position + Offsets[(int)facing];
                Present();
                yield return Move(position, position, 0.14f);

                if (!CanEnter(target, gateOpen, carrying))
                {
                    errorIndex = index;
                    var unsafeTile = IsUnsafeWithParcel(target, carrying);
                    view.MarkImpact(target, unsafeTile);
                    FinishRun(unsafeTile ? $"Kartu ke-{index + 1}: baki terguncang. Cari jalur rata."
                        : BlockedMoveMessage(target, index));
                    yield break;
                }

                yield return Move(position, target, 0.29f);
                position = target;
                steps++;
                if (Workshop != null && position == Workshop.Switch && !gateOpen)
                {
                    gateOpen = true;
                    message = "Sakelar aktif. Pintu servis terbuka!";
                }
                var wasCarrying = carrying;
                var previousDeliveries = deliveriesCompleted;
                if (Market == null)
                    carrying |= position == parcel;
                else
                    (deliveriesCompleted, carrying) = Market.Arrive(position, deliveriesCompleted, carrying);
                var collected = !wasCarrying && carrying;
                if (collected)
                {
                    if (Market == null && Garden == null)
                        view.ShowPickupNotice();
                    sound?.Play(CourierAudio.Effect.Pickup);
                }

                Present();
                if (Market == null ? position == goal && carrying : deliveriesCompleted == MarketLevel.DeliveryCount)
                {
                    phase = Phase.Complete;
                    CourierFlow.RecordCompletion();
                    view.HidePickupNotice();
                    sound?.Play(CourierAudio.Effect.Delivered);
                    sound?.PlayVictoryMusic();
                    FinishRun(Garden != null ? "Baki benih sampai dengan selamat!"
                        : Market != null ? "Kedua paket sampai di kios!" : "Paket sampai di tujuan!");
                    yield break;
                }
                if (deliveriesCompleted > previousDeliveries)
                {
                    message = "Kiriman pertama selesai. Ambil paket berikutnya.";
                    sound?.Play(CourierAudio.Effect.Delivered);
                    Present();
                }
                else if (!collected)
                    sound?.Play(CourierAudio.Effect.Step);
            }

            if (guided)
            {
                phase = Phase.TutorialCard;
                FinishRun("");
                yield break;
            }

            if (Market != null)
            {
                var current = Market.GetDelivery(deliveriesCompleted);
                FinishRun(carrying ? $"Tambahkan langkah untuk mengantar paket ke {current.Name}."
                    : $"Lengkapi rute untuk mengambil paket {current.Name}.");
                yield break;
            }

            if (Garden != null)
            {
                FinishRun(carrying ? "Lengkapi jalur rata menuju meja semai."
                    : "Baki benih belum diambil. Ubah rute menuju baki.");
                yield break;
            }

            if (position == goal && !carrying)
            {
                FinishRun("Robot sampai di bendera. Paket belum diambil.");
                yield break;
            }

            FinishRun(carrying ? "Paket sudah diambil. Lanjutkan rute ke bendera."
                : "Paket belum diambil. Ubah rute ke paket.");
        }

        private IEnumerator Move(Vector2 from, Vector2 to, float duration)
        {
            var elapsed = 0f;
            while (elapsed < duration)
            {
                yield return null;
                if (paused)
                    continue;

                elapsed += Time.unscaledDeltaTime;
                var progress = Mathf.Clamp01(elapsed / duration);
                view.SetRobot(Vector2.Lerp(from, to, Mathf.SmoothStep(0f, 1f, progress)), facing, carrying);
            }
        }

        private string BlockedMoveMessage(Vector2Int square, int index)
        {
            if (!IsOnBoard(square))
                return $"Kartu ke-{index + 1} keluar papan. Ubah arahnya.";
            if (Workshop != null && square == Workshop.Gate && !gateOpen)
                return "Pintu masih terkunci. Lewati sakelar kuning dulu.";

            var obstacle = Market != null ? "peti" : Garden != null ? "pagar" : "dinding";
            return $"Kartu ke-{index + 1} menabrak {obstacle}. Ubah arahnya.";
        }

        private bool IsUnsafeWithParcel(Vector2Int square, bool hasParcel) =>
            hasParcel && Garden != null && Garden.IsRough(square);

        private bool CanEnter(Vector2Int target, bool open, bool hasParcel) =>
            IsOnBoard(target) && System.Array.IndexOf(walls, target) < 0 &&
            (Workshop == null || open || target != Workshop.Gate) && !IsUnsafeWithParcel(target, hasParcel);

        private int? FindShortestRoute()
        {
            var initial = (Square: start, Carrying: false, GateOpen: false, Delivered: 0);
            var visited = new HashSet<(Vector2Int Square, bool Carrying, bool GateOpen, int Delivered)> { initial };
            var pending = new Queue<((Vector2Int Square, bool Carrying, bool GateOpen, int Delivered) State, int Steps)>();
            pending.Enqueue((initial, 0));
            while (pending.Count > 0)
            {
                var (current, steps) = pending.Dequeue();
                if (Market == null ? current.Square == goal && current.Carrying : current.Delivered == MarketLevel.DeliveryCount)
                    return steps;

                foreach (var offset in Offsets)
                {
                    var next = current.Square + offset;
                    if (!CanEnter(next, current.GateOpen, current.Carrying))
                        continue;

                    var (delivered, holding) = Market == null ? (0, current.Carrying || next == parcel)
                        : Market.Arrive(next, current.Delivered, current.Carrying);
                    var state = (next, holding,
                        current.GateOpen || (Workshop != null && next == Workshop.Switch), delivered);
                    if (visited.Add(state))
                        pending.Enqueue((state, steps + 1));
                }
            }

            return null;
        }

        internal static bool IsOnBoard(Vector2Int square) =>
            square.x >= 0 && square.y >= 0 && square.x < BoardSize && square.y < BoardSize;

        private void FinishRun(string feedback)
        {
            execution = null;
            activeIndex = -1;
            message = feedback;
            Present();
        }

        private void StopRoute()
        {
            if (execution != null)
                StopCoroutine(execution);
            execution = null;
        }

        private void ResetBoard()
        {
            position = start;
            facing = Direction.Down;
            carrying = hintVisible = gateOpen = false;
            deliveriesCompleted = 0;
            activeIndex = errorIndex = -1;
            steps = 0;
            view.ClearImpact();
            view.HidePickupNotice();
        }

        private void AfterEdit()
        {
            if (phase == Phase.Delivery)
                message = RoutePrompt;
            hintVisible = false;
            errorIndex = -1;
            view.ClearImpact();
            Present();
        }

        private void Present(bool positionRobot = true)
        {
            if (positionRobot)
                view.SetRobot(position, facing, carrying);
            var showCard = phase == Phase.TutorialCard && execution == null;
            var showRun = phase == Phase.TutorialRun && execution == null;
            Direction? nextCard = null;
            Vector2Int? target = hintVisible ? (carrying ? goal : parcel) : null;
            if (showCard || showRun)
            {
                nextCard = showCard ? TutorialRoute[steps] : null;
                target = position + Offsets[(int)TutorialRoute[steps]];
            }
            if (Market != null)
                view.SetMarketDeliveries(deliveriesCompleted, carrying);
            else if (Garden != null)
                view.SetGardenTargets(carrying, phase == Phase.Complete);
            else
                view.SetTargets(parcel, goal, carrying, target);
            view.SetWorkshopGate(gateOpen);
            view.SetCards(commands, activeIndex, errorIndex, nextCard, showCard ? steps : -1, CanEdit, guided);
            PresentObjective(showCard, showRun);
            view.SetFeedback(message, guided);
            view.SetControls(CanRun, allowHints && !guided && !paused && phase == Phase.Delivery && execution == null && !hintVisible,
                !guided && !paused && phase != Phase.Complete, !paused && phase != Phase.Complete, showRun);
            view.SetPaused(paused);
            view.SetResult(phase == Phase.Complete, steps, attempts, guided || allowHints ? hints : null, ShortestRoute);
        }

        private void PresentObjective(bool showCard, bool showRun)
        {
            if (!guided || phase == Phase.Complete)
            {
                view.SetObjective(null, null);
                return;
            }

            var index = activeIndex >= 0 ? activeIndex : steps;
            var direction = TutorialRoute[index] switch
            {
                Direction.Up => "atas",
                Direction.Right => "kanan",
                Direction.Down => "bawah",
                _ => "kiri"
            };
            var instruction = showCard
                ? $"Seret panah {direction} ke kolom kosong yang disorot."
                : showRun
                    ? $"Tekan Jalankan untuk maju satu petak ke {direction}."
                    : $"Robot sedang bergerak ke {direction}.";
            view.SetObjective($"Langkah {index + 1} dari {TutorialRoute.Length}", instruction);
        }
    }
}
