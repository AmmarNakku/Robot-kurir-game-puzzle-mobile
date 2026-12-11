using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KurirRobot
{
    [RequireComponent(typeof(Canvas))]
    public sealed partial class CourierView : MonoBehaviour
    {
        [Header("Arena")]
        [SerializeField] private string levelLabel = "01  Tutorial";
        [SerializeField] private Sprite floor;
        [SerializeField] private Sprite package;
        [SerializeField] private Sprite flag;
        [SerializeField] private Sprite wall;
        [SerializeField] private Sprite impactArt;
        [SerializeField] private Sprite deliveredStamp;
        [SerializeField] private Sprite[] robots;
        [SerializeField] private Sprite[] robotsWithParcel;

        [Header("UI")]
        [SerializeField] private Sprite cardPaper;
        [SerializeField] private Sprite primary;
        [SerializeField] private Sprite pressed;
        [SerializeField] private Sprite disabled;
        [SerializeField] private Sprite secondary;
        [SerializeField] private TMP_FontAsset font;
        [SerializeField] private Sprite homeIcon;
        [SerializeField] private Sprite sliderTrack;
        [SerializeField] private Sprite sliderFill;
        [SerializeField] private Sprite sliderThumb;

        private static readonly Color32 Ink = new Color32(26, 44, 64, 255);
        private static readonly Color32 Paper = new Color32(248, 236, 213, 255);
        private static readonly Color32 Cream = new Color32(255, 244, 220, 255);
        private static readonly Color32 Honey = new Color32(251, 210, 109, 255);
        private static readonly Color32 Teal = new Color32(91, 200, 187, 255);
        private static readonly Color32 Focus = new Color32(227, 148, 28, 255);
        private static readonly Color32 Error = new Color32(173, 57, 45, 255);
        private static readonly Color32 Muted = new Color32(98, 96, 87, 255);

        private const float Cell = 147f;
        private const float PaletteWidth = 132f;
        private const float PaletteHeight = 149f;
        private const float CommandsLeft = 824f;
        private const float ObjectiveRight = 1696f;
        private const float SlotWidth = 117f;
        private const float SlotHeight = 92f;
        private const int SlotColumns = 4;
        private const float FeedbackFontSize = 26f;
        private static readonly Vector2 Board = new Vector2(51, 153);
        private CourierGlyph[] cards;
        private Image[] slotHits;
        private Image[] frames;
        private readonly Image[] paletteHits = new Image[4];
        private readonly CourierGlyph[] paletteArrows = new CourierGlyph[4];
        private readonly Image[] paletteFrames = new Image[4];
        private readonly List<Sprite> generatedSprites = new List<Sprite>();

        private RectTransform layout;
        private Image robot;
        private Image pickup;
        private Image destination;
        private Image switchPlate;
        private TMP_Text switchLabel;
        private RectTransform closedGate;
        private RectTransform openGate;
        private Image impact;
        private Image targetFrame;
        private Image runFrame;
        private TMP_Text mission;
        private RectTransform feedbackPanel;
        private TMP_Text feedback;
        private TMP_Text count;
        private TMP_Text resultStats;
        private TMP_Text resultComparison;
        private CourierAudio sound;
        private CanvasGroup pickupNotice;
        private Coroutine pickupAnimation;
        private RectTransform objectivePanel;
        private TMP_Text objectiveTitle;
        private TMP_Text objectiveBody;
        private bool? objectiveBesideControls;
        private Button run;
        private Button reset;
        private Button hint;
        private Button pauseButton;
        private RectTransform pauseOverlay;
        private Button resume;
        private Slider pauseMusic;
        private Slider pauseEffects;
        private RectTransform resultOverlay;
        private RectTransform dragGhost;
        private CourierGlyph ghostArrow;
        private Sprite rounded;
        private Sprite outline;
        private Sprite cardSkin;
        private Texture2D outlineTexture;
        private Texture2D roundedTexture;

        internal void Build(CourierGame game, IReadOnlyList<Vector2Int> walls, bool guided, bool allowHints, CourierAudio audio)
        {
            sound = audio;
            rounded = RoundedSprite("Rounded paper", false, out roundedTexture);
            outline = RoundedSprite("Rounded outline", true, out outlineTexture);
            cardSkin = cardPaper != null ? NineSlice(cardPaper, 40f, 1.5f) : rounded;

            var canvasRoot = (RectTransform)transform;
            var background = Picture(canvasRoot, "PaperBackground", new Rect(), tint: Paper);
            background.rectTransform.anchorMin = Vector2.zero;
            background.rectTransform.anchorMax = Vector2.one;
            background.rectTransform.offsetMin = Vector2.zero;
            background.rectTransform.offsetMax = Vector2.zero;

            layout = Region(canvasRoot, "ComicLayout", new Rect(0, 0, 1440, 960));
            layout.anchorMin = layout.anchorMax = new Vector2(0.5f, 0.5f);
            layout.pivot = new Vector2(0.5f, 0.5f);
            layout.anchoredPosition = Vector2.zero;
            BuildHeader(game);
            BuildBoard(walls, game);
            if (game.Market != null)
                BuildMarketList(game.Market);
            else if (game.Garden != null)
                BuildGardenBrief();
            BuildPickupNotice();
            BuildCommands(game, guided || allowHints);
            if (guided)
                BuildObjective();
            BuildOverlays(game);

            dragGhost = Skin(layout, "DraggedCard", new Rect(0, 0, 100, 111), cardSkin,
                new Color(1, 1, 1, 0.94f)).rectTransform;
            ghostArrow = Glyph(dragGhost, "Glyph", 50, 55.5f, 61, CourierGlyph.Shape.Arrow);
            HideDragCard();
        }

        private void BuildHeader(CourierGame game)
        {
            Panel(layout, "Header", new Rect(29, 23, 1382, 78), Cream, 4);
            Skin(layout, "TitlePlate", new Rect(34, 27, 400, 70), NineSlice(primary, 33f, 1.1f), Color.white);
            Glyph(layout, "Envelope", 91, 61, 63, CourierGlyph.Shape.Envelope);
            Label(layout, "Title", new Rect(133, 34, 279, 54), "Kurir Robot", 42, true, TextAlignmentOptions.MidlineLeft);
            Picture(layout, "HeaderDivider", new Rect(452, 40, 4, 43), tint: Ink);
            Panel(layout, "LevelBadge", new Rect(481, 35, 190, 53), Honey, 4);
            var chapter = game.StoryChapter;
            var badgeText = chapter.HasValue
                ? $"{CourierFlow.ChapterTitle(chapter.Value)} {CourierFlow.StoryLevelIndex + 1}" : levelLabel;
            var badge = Label(layout, "Level", new Rect(499, 41, 154, 41), badgeText, 28, true);
            var badgeWidth = badge.GetPreferredValues(badgeText).x;
            if (badgeWidth > badge.rectTransform.rect.width)
                badge.fontSize *= badge.rectTransform.rect.width / badgeWidth;
            Picture(layout, "LevelDivider", new Rect(703, 40, 4, 43), tint: Ink);
            if (game.Garden != null)
                Glyph(layout, "MissionIcon", 764, 62, 62, CourierGlyph.Shape.SeedTray);
            else
                Picture(layout, "MissionIcon", new Rect(737, 35, 54, 54), package);
            mission = Label(layout, "Mission", new Rect(803, 28, 483, 66), "", 40, true, TextAlignmentOptions.MidlineLeft);
            pauseButton = Action(layout, "Jeda", new Rect(1327, 32, 65, 58), primary,
                null, CourierGlyph.Shape.Pause, game.TogglePause);
        }

        private void BuildBoard(IReadOnlyList<Vector2Int> walls, CourierGame game)
        {
            var size = CourierGame.BoardSize * Cell;
            Panel(layout, "BoardOutline", new Rect(Board.x - 13, Board.y - 13, size + 26, size + 26), Cream, 5);
            Frame(layout, "BoardInset", new Rect(Board.x - 6, Board.y - 6, size + 12, size + 12), Ink);
            for (var row = 0; row < CourierGame.BoardSize; row++)
            {
                for (var column = 0; column < CourierGame.BoardSize; column++)
                {
                    var square = new Vector2Int(column, row);
                    Picture(layout, $"Tile_{column}_{row}", CenterOn(square, Cell + 1f), floor, preserve: false);
                }
            }

            foreach (var square in walls)
            {
                if (game.Market != null)
                    BuildMarketCrate(square);
                else if (game.Garden != null)
                    BuildGardenFence(square);
                else
                    Picture(layout, $"Wall_{square.x}_{square.y}", CenterOn(square, Cell + 1f), wall, preserve: false);
            }

            if (game.Workshop != null)
                BuildWorkshopTiles(game.Workshop);

            if (game.Market != null)
                BuildMarketTiles(game.Market);
            else if (game.Garden != null)
                BuildGardenTiles(game.Garden);
            else
            {
                destination = Picture(layout, "Goal", CenterOn(Vector2.zero, Cell - 6), flag);
                targetFrame = Frame(layout, "TargetHint", CenterOn(Vector2.zero, Cell - 12), Focus);
                pickup = Picture(layout, "Parcel", CenterOn(Vector2.zero, 107), package);
            }
            robot = Picture(layout, "Robot", CenterOn(Vector2.zero, 126), robots[0]);
            if (game.Garden != null)
                gardenCargo = Glyph(robot.rectTransform, "BakiDiRobot", 63, 17, 48, CourierGlyph.Shape.SeedTray);
            impact = Picture(layout, "Impact", CenterOn(Vector2.zero, 89), impactArt);
            feedbackPanel = Panel(layout, "BoardFeedbackPanel", new Rect(Board.x - 13, 906,
                size + 26, 47), Honey, 3);
            feedback = Label(feedbackPanel, "BoardFeedback", new Rect(24, 5, size - 22, 37),
                "", FeedbackFontSize, true);
        }

        private void BuildWorkshopTiles(WorkshopLevel workshop)
        {
            var plate = Panel(layout, "Sakelar", CenterOn(workshop.Switch, 116), Honey, 5);
            switchPlate = plate.Find("Fill").GetComponent<Image>();
            switchLabel = Label(plate, "Status", new Rect(8, 27, 100, 62), "Sakelar", 23, true);

            var bounds = CenterOn(workshop.Gate, Cell - 6);
            closedGate = Panel(layout, "PintuTertutup", bounds, new Color32(209, 89, 63, 255), 5);
            Picture(closedGate, "PanelAtas", new Rect(11, 12, bounds.width - 22, 16), tint: Honey);
            Picture(closedGate, "PanelBawah", new Rect(11, 113, bounds.width - 22, 16), tint: Honey);
            var gateLabel = Label(closedGate, "Status", new Rect(6, 46, bounds.width - 12, 51), "Terkunci", 24, true);
            gateLabel.color = Color.white;

            openGate = Region(layout, "PintuTerbuka", bounds);
            Picture(openGate, "RelKiri", new Rect(0, 5, 6, bounds.height - 10), tint: Teal);
            Picture(openGate, "RelKanan", new Rect(bounds.width - 6, 5, 6, bounds.height - 10), tint: Teal);
        }

        internal void SetWorkshopGate(bool open)
        {
            if (closedGate == null)
                return;

            closedGate.gameObject.SetActive(!open);
            openGate.gameObject.SetActive(open);
            switchPlate.color = open ? Teal : Honey;
            switchLabel.text = open ? "Aktif" : "Sakelar";
        }

        private void BuildPickupNotice()
        {
            var notice = Panel(layout, "PickupNotice", new Rect(155, 168, 528, 80), Cream, 4);
            Picture(notice, "ParcelIcon", new Rect(16, 13, 54, 54), package);
            Label(notice, "Label", new Rect(90, 10, 414, 60), "Paket berhasil diambil!", 30, true,
                TextAlignmentOptions.MidlineLeft);
            pickupNotice = notice.gameObject.AddComponent<CanvasGroup>();
            pickupNotice.interactable = false;
            pickupNotice.blocksRaycasts = false;
            pickupNotice.gameObject.SetActive(false);
        }

        internal void ShowPickupNotice()
        {
            HidePickupNotice();
            pickupAnimation = StartCoroutine(AnimatePickupNotice());
        }

        internal void HidePickupNotice()
        {
            if (pickupAnimation != null)
                StopCoroutine(pickupAnimation);
            pickupAnimation = null;
            pickupNotice.gameObject.SetActive(false);
        }

        private IEnumerator AnimatePickupNotice()
        {
            const float duration = 2.3f;
            pickupNotice.alpha = 0f;
            pickupNotice.gameObject.SetActive(true);
            for (var elapsed = 0f; elapsed < duration;)
            {
                pickupNotice.alpha = Mathf.Min(Mathf.Clamp01(elapsed / 0.13f),
                    Mathf.Clamp01((duration - elapsed) / 0.29f));
                yield return null;
                if (!pauseOverlay.gameObject.activeSelf)
                    elapsed += Time.unscaledDeltaTime;
            }
            pickupNotice.gameObject.SetActive(false);
            pickupAnimation = null;
        }

        private void BuildCommands(CourierGame game, bool showHint)
        {
            const float left = CommandsLeft;
            var capacity = game.CommandCapacity;
            var hasMissionPanel = game.Market != null || game.Garden != null;
            cards = new CourierGlyph[capacity];
            slotHits = new Image[capacity];
            frames = new Image[capacity];
            Picture(layout, "BoardDivider", new Rect(808, 140, 3, 773), tint: Ink);
            var headingTop = hasMissionPanel ? 302f : 126f;
            Picture(layout, "HeadingRule", new Rect(left, headingTop + 30, 580, 3), tint: Ink);
            Panel(layout, "CommandsHeading", new Rect(924, headingTop, 378, 61), Honey, 4);
            Label(layout, "CommandsTitle", new Rect(944, headingTop + 7, 338, 47), "Susun perintah", 36, true);

            var paletteTop = hasMissionPanel ? 375f : 208f;
            var paletteHeight = hasMissionPanel ? 96f : PaletteHeight;
            for (var index = 0; index < paletteHits.Length; index++)
            {
                var x = left + index * 149f;
                var face = Skin(layout, $"Palette_{(Direction)index}", new Rect(x, paletteTop, PaletteWidth, paletteHeight),
                    cardSkin, Color.white, true);
                paletteHits[index] = face;
                face.gameObject.AddComponent<CourierCard>().Bind(this, game, (Direction)index, -1);
                paletteArrows[index] = Glyph(face.rectTransform, "Glyph", PaletteWidth / 2, paletteHeight / 2,
                    hasMissionPanel ? 59 : 78, CourierGlyph.Shape.Arrow);
                paletteArrows[index].Face((Direction)index);
                paletteFrames[index] = Frame(layout, $"PaletteHighlight_{index}",
                    new Rect(x - 5, paletteTop - 5, PaletteWidth + 10, paletteHeight + 10), Focus);
            }

            var queueTop = hasMissionPanel ? 513f : 405f;
            Panel(layout, "QueuePanel", new Rect(left, queueTop, 580, hasMissionPanel ? 223 : 263), Cream, 4);
            Panel(layout, "CountBadge", new Rect(983, queueTop - 24, 260, 53), Honey, 4);
            count = Label(layout, "CardCount", new Rect(1001, queueTop - 18, 224, 41), "", 30, true);
            var threeRows = capacity > SlotColumns * 2;
            var topRow = hasMissionPanel ? 554f : threeRows ? 448f : 445f;
            var slotHeight = hasMissionPanel ? (threeRows ? 48f : 70f) : threeRows ? 60f : SlotHeight;
            var rowSpacing = hasMissionPanel ? (threeRows ? 57f : 83f) : threeRows ? 73f : 105f;
            var iconSize = hasMissionPanel ? (threeRows ? 38f : 49f) : threeRows ? 46f : 58f;
            for (var index = 0; index < cards.Length; index++)
            {
                var x = left + 37 + index % SlotColumns * 130f;
                var y = topRow + index / SlotColumns * rowSpacing;
                var slot = Panel(layout, $"Slot_{index + 1}", new Rect(x, y, SlotWidth, slotHeight),
                    Paper, 3, true);
                slotHits[index] = slot.GetComponent<Image>();
                slot.gameObject.AddComponent<CourierCard>().Bind(this, game, null, index);
                cards[index] = Glyph(slot, "Glyph", SlotWidth / 2, slotHeight / 2, iconSize, CourierGlyph.Shape.Arrow);
                frames[index] = Frame(layout, $"SlotHighlight_{index}",
                    new Rect(x - 4, y - 4, SlotWidth + 8, slotHeight + 8), Focus);
            }

            var runTop = hasMissionPanel ? 754f : 693f;
            var runHeight = hasMissionPanel ? 88f : 116f;
            run = Action(layout, "Jalankan", new Rect(left, runTop, 580, runHeight), primary,
                "Jalankan", CourierGlyph.Shape.Play, game.Run, hasMissionPanel ? 52 : 62, 56);
            run.transition = Selectable.Transition.SpriteSwap;
            run.spriteState = new SpriteState
            {
                pressedSprite = NineSlice(pressed, 35f, 1.3f),
                disabledSprite = NineSlice(disabled, 35f, 1.3f)
            };
            runFrame = Frame(layout, "RunHighlight", new Rect(left - 5, runTop - 5, 590, runHeight + 10), Focus);

            reset = Action(layout, "Ulangi", new Rect(left, hasMissionPanel ? 861 : 832, showHint ? 278 : 580, hasMissionPanel ? 66 : 84), secondary,
                "Ulangi", CourierGlyph.Shape.Reset, game.ResetRoute, 38, 48);
            if (showHint)
                hint = Action(layout, "Petunjuk", new Rect(left + 294, 832, 286, 84), secondary,
                    "Petunjuk", CourierGlyph.Shape.Hint, game.ShowHint, 37, 48);
        }

        private void BuildObjective()
        {
            objectivePanel = Panel(layout, "TutorialObjective", new Rect(), Honey, 4);
            var fill = (RectTransform)objectivePanel.Find("Fill");
            fill.anchorMin = Vector2.zero;
            fill.anchorMax = Vector2.one;
            fill.offsetMin = Vector2.one * 4;
            fill.offsetMax = Vector2.one * -4;

            objectiveTitle = Label(objectivePanel, "Step", new Rect(), "", 25, true,
                TextAlignmentOptions.MidlineLeft);
            objectiveBody = Label(objectivePanel, "Instruction", new Rect(), "", 26, true,
                TextAlignmentOptions.TopLeft);
            objectiveBody.textWrappingMode = TextWrappingModes.Normal;
            LayoutObjective();
        }

        private void OnRectTransformDimensionsChange() => LayoutObjective();

        private void LayoutObjective()
        {
            if (objectivePanel == null)
                return;

            var canvasWidth = ((RectTransform)transform).rect.width;
            var beside = canvasWidth >= ObjectiveRight;
            if (objectiveBesideControls == beside)
                return;

            objectiveBesideControls = beside;
            layout.anchoredPosition = beside ? new Vector2((1440 - ObjectiveRight) / 2, 0) : Vector2.zero;
            Place(objectivePanel, beside ? new Rect(1424, 208, 252, 230) : new Rect(CommandsLeft, 194, 580, 91));
            Place(objectiveTitle.rectTransform, beside ? new Rect(22, 16, 208, 33) : new Rect(22, 9, 536, 25));
            Place(objectiveBody.rectTransform, beside ? new Rect(22, 60, 208, 151) : new Rect(22, 37, 536, 46));
            objectiveTitle.fontSize = beside ? 23 : 21;
            objectiveBody.fontSize = beside ? 24 : 20;

            var cardTop = beside ? 208f : 296f;
            var cardHeight = beside ? PaletteHeight : 80f;
            var glyphSize = beside ? 78f : 61f;
            for (var index = 0; index < paletteHits.Length; index++)
            {
                var x = CommandsLeft + index * 149f;
                Place(paletteHits[index].rectTransform, new Rect(x, cardTop, PaletteWidth, cardHeight));
                Place(paletteFrames[index].rectTransform, new Rect(x - 5, cardTop - 5, PaletteWidth + 10, cardHeight + 10));
                var glyph = paletteArrows[index].rectTransform;
                glyph.anchoredPosition = new Vector2(PaletteWidth / 2, -cardHeight / 2);
                glyph.sizeDelta = Vector2.one * glyphSize;
            }
        }

        internal void SetObjective(string step, string instruction)
        {
            if (objectivePanel == null)
                return;

            objectivePanel.gameObject.SetActive(step != null);
            objectiveTitle.text = step;
            objectiveBody.text = instruction;
        }

        private void BuildOverlays(CourierGame game)
        {
            pauseOverlay = Modal("PauseOverlay", out var pauseContent);
            Panel(pauseContent, "PausePanel", new Rect(454, 165, 532, 630), Cream, 6);
            Label(pauseContent, "PauseTitle", new Rect(480, 192, 480, 80), "Dijeda", 64, true);
            resume = Action(pauseContent, "Lanjutkan", new Rect(500, 286, 440, 77),
                primary, "Lanjutkan", CourierGlyph.Shape.Play, game.TogglePause, 39, 44);
            Action(pauseContent, "UlangiTahap", new Rect(500, 377, 440, 77),
                secondary, "Ulangi Tahap", CourierGlyph.Shape.Reset, game.Restart, 36, 44);
            var storyChapter = game.StoryChapter;
            if (!storyChapter.HasValue)
                Action(pauseContent, "MenuUtama", new Rect(500, 468, 440, 77),
                    secondary, "Menu Utama", null, () => CourierFlow.Open(CourierFlow.Main), 36, 44, homeIcon);
            else
                Action(pauseContent, "PilihLevel", new Rect(500, 468, 440, 77),
                    secondary, "Pilih Level", null, () => CourierFlow.Open(CourierFlow.LevelSelectionScene(storyChapter.Value)), 36, 44, homeIcon);
            Picture(pauseContent, "Divider", new Rect(500, 571, 440, 3), tint: Ink);
            Label(pauseContent, "MusicLabel", new Rect(503, 598, 163, 40), "Musik", 28, true,
                TextAlignmentOptions.MidlineLeft);
            Label(pauseContent, "EffectsLabel", new Rect(503, 667, 163, 40), "Efek Suara", 28, true,
                TextAlignmentOptions.MidlineLeft);
            pauseMusic = CourierVolumeControl.Add(pauseContent, "Musik", new Rect(679, 597, 255, 42),
                sliderTrack, sliderFill, sliderThumb, CourierAudio.MusicVolume, CourierAudio.SetMusicVolume);
            pauseEffects = CourierVolumeControl.Add(pauseContent, "EfekSuara", new Rect(679, 666, 255, 42),
                sliderTrack, sliderFill, sliderThumb, CourierAudio.EffectsVolume, CourierAudio.SetEffectsVolume);
            pauseOverlay.gameObject.SetActive(false);

            resultOverlay = Modal("Hasil", out var resultContent);
            Panel(resultContent, "ResultPanel", new Rect(428, 262, 584, 432), Cream, 6);
            var stampBox = new Rect(468, 277, 504, 132);
            var stamp = Picture(resultContent, "DeliveredStamp", stampBox, deliveredStamp);
            stamp.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            stamp.rectTransform.anchoredPosition = new Vector2(stampBox.center.x, -stampBox.center.y);
            Label(resultContent, "ResultTitle", new Rect(468, 417, 504, 60),
                game.Garden?.Title ?? game.Market?.Title ?? game.Workshop?.Title ?? "Paket sampai di tujuan!", 36, true);
            var compare = game.ShortestRoute.HasValue;
            resultStats = Label(resultContent, "ResultStats", new Rect(455, compare ? 477 : 490, 530, 48), "", 26);
            if (compare)
                resultComparison = Label(resultContent, "RuteTerpendek", new Rect(455, 525, 530, 35), "", 23, true);
            if (!storyChapter.HasValue)
                Action(resultContent, "PilihTahap", new Rect(451, 571, 259, 79),
                    primary, "Pilih Tahap", null, () => CourierFlow.Open(CourierFlow.Stages), 31).interactable =
                    CourierFlow.IsAvailable(CourierFlow.Stages);
            else
                Action(resultContent, "Lanjut" + CourierFlow.ChapterScene(storyChapter.Value), new Rect(451, 571, 259, 79),
                    primary, "Lanjut", CourierGlyph.Shape.Play, () => CourierFlow.ContinueStory(storyChapter.Value), 31);
            Action(resultContent, "MainLagi", new Rect(730, 571, 259, 79),
                secondary, "Main lagi", null, game.Restart, 31);
        }

        internal void SetRobot(Vector2 square, Direction facing, bool carrying)
        {
            var index = (int)facing;
            var baseSprite = robots[index];
            var box = CenterOn(square, 126);
            robot.sprite = baseSprite;
            if (gardenCargo != null)
                gardenCargo.enabled = carrying;
            else if (carrying && robotsWithParcel != null && index < robotsWithParcel.Length &&
                robotsWithParcel[index] != null)
            {
                var parcelSprite = robotsWithParcel[index];
                var basePixels = baseSprite.rect.size;
                var scale = Mathf.Min(box.width / basePixels.x, box.height / basePixels.y);
                var baseSize = basePixels * scale;
                var parcelSize = parcelSprite.rect.size * scale;
                box.position += new Vector2((baseSize.x - parcelSize.x) / 2f, baseSize.y - parcelSize.y);
                box.size = parcelSize;
                robot.sprite = parcelSprite;
            }
            Place(robot.rectTransform, box);
        }

        internal void SetTargets(Vector2Int parcel, Vector2Int goal, bool carrying, Vector2Int? target)
        {
            Place(pickup.rectTransform, CenterOn(parcel, 107));
            Place(destination.rectTransform, CenterOn(goal, Cell - 6));
            pickup.enabled = !carrying;
            targetFrame.enabled = target.HasValue;
            if (target.HasValue)
                Place(targetFrame.rectTransform, CenterOn(target.Value, Cell - 12));
            mission.text = carrying ? "Antarkan paket" : "Ambil paket";
        }

        internal void SetCards(IReadOnlyList<Direction> commands, int active, int error,
            Direction? guidedCard, int guidedSlot, bool editable, bool guided)
        {
            for (var index = 0; index < cards.Length; index++)
            {
                var filled = index < commands.Count;
                cards[index].enabled = filled;
                if (filled)
                    cards[index].Face(commands[index]);
                frames[index].enabled = index == active || index == error || index == guidedSlot;
                frames[index].color = index == error ? Error : Focus;
                slotHits[index].raycastTarget = editable && (!guided || index == guidedSlot);
            }
            for (var index = 0; index < paletteHits.Length; index++)
            {
                var allowed = editable && (!guided || guidedCard == (Direction)index);
                paletteHits[index].raycastTarget = allowed;
                paletteHits[index].color = guided && !allowed ? new Color32(226, 220, 204, 255) : Color.white;
                paletteArrows[index].color = guided && !allowed ? Muted : Ink;
                paletteFrames[index].enabled = guided && allowed;
            }
            count.text = $"{commands.Count} / {cards.Length} kartu";
        }

        internal void SetFeedback(string message, bool guided)
        {
            feedbackPanel.gameObject.SetActive(!guided);
            if (guided || feedback.text == message)
                return;

            feedback.text = message;
            feedback.fontSize = FeedbackFontSize;
            var width = feedback.GetPreferredValues(message).x;
            if (width > feedback.rectTransform.rect.width)
                feedback.fontSize *= feedback.rectTransform.rect.width / width;
        }

        internal void SetControls(bool canRun, bool canHint, bool canReset, bool canPause, bool emphasizeRun)
        {
            run.interactable = canRun;
            if (hint != null)
                hint.interactable = canHint;
            reset.interactable = canReset;
            pauseButton.interactable = canPause;
            runFrame.enabled = canRun && emphasizeRun;
        }

        internal void SetPaused(bool paused)
        {
            if (pauseOverlay.gameObject.activeSelf == paused)
                return;

            if (paused)
            {
                HideDragCard();
                pauseMusic.SetValueWithoutNotify(CourierAudio.MusicVolume);
                pauseEffects.SetValueWithoutNotify(CourierAudio.EffectsVolume);
            }
            pauseOverlay.gameObject.SetActive(paused);
            var events = UnityEngine.EventSystems.EventSystem.current;
            if (events != null)
                events.SetSelectedGameObject(paused ? resume.gameObject : null);
        }

        internal void SetResult(bool won, int steps, int attempts, int? hints, int? shortestRoute)
        {
            resultOverlay.gameObject.SetActive(won);
            if (won)
            {
                var stats = $"{steps} langkah  •  {attempts} percobaan";
                resultStats.text = hints.HasValue ? $"{stats}  •  {hints.Value} petunjuk" : stats;
                if (resultComparison != null && shortestRoute.HasValue)
                    resultComparison.text = $"Rute terpendek: {shortestRoute.Value} langkah";
            }
        }

        internal void MarkImpact(Vector2 square, bool rough = false)
        {
            if (rough)
            {
                Place(gardenImpact.rectTransform, CenterOn(square, Cell - 4));
                gardenImpact.enabled = true;
                return;
            }

            square.x = Mathf.Clamp(square.x, -0.19f, CourierGame.BoardSize - 0.81f);
            square.y = Mathf.Clamp(square.y, -0.19f, CourierGame.BoardSize - 0.81f);
            Place(impact.rectTransform, CenterOn(square, 86));
            impact.enabled = true;
        }

        internal void ClearImpact()
        {
            impact.enabled = false;
            if (gardenImpact != null)
                gardenImpact.enabled = false;
        }

        internal void DragCard(Direction direction, Vector2 screenPoint)
        {
            sound?.Play(CourierAudio.Effect.CardLift);
            ghostArrow.Face(direction);
            dragGhost.gameObject.SetActive(true);
            MoveDragCard(screenPoint);
        }

        internal void MoveDragCard(Vector2 screenPoint)
        {
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(layout, screenPoint, null, out var point))
            {
                var bounds = layout.rect;
                Place(dragGhost, new Rect(point.x - bounds.xMin - 50, bounds.yMax - point.y - 68, 100, 111));
            }
        }

        internal void HideDragCard() => dragGhost.gameObject.SetActive(false);

        internal void PlayCardDrop() => sound?.Play(CourierAudio.Effect.CardDrop);

        private static Rect CenterOn(Vector2 square, float side) =>
            new Rect(Board + (square + Vector2.one * 0.5f) * Cell - Vector2.one * side * 0.5f,
                Vector2.one * side);

        private RectTransform Modal(string name, out RectTransform content)
        {
            var shade = Picture((RectTransform)transform, name, new Rect(),
                tint: new Color(0.09f, 0.14f, 0.21f, 0.65f), interactive: true).rectTransform;
            shade.anchorMin = Vector2.zero;
            shade.anchorMax = Vector2.one;
            shade.offsetMin = Vector2.zero;
            shade.offsetMax = Vector2.zero;

            content = Region(shade, "Content", new Rect(0, 0, 1440, 960));
            content.anchorMin = content.anchorMax = new Vector2(0.5f, 0.5f);
            content.pivot = new Vector2(0.5f, 0.5f);
            content.anchoredPosition = Vector2.zero;
            return shade;
        }

        private Button Action(RectTransform parent, string name, Rect rect, Sprite sprite, string title,
            CourierGlyph.Shape? icon, UnityEngine.Events.UnityAction callback, float size = 30, float iconSize = 40,
            Sprite artIcon = null)
        {
            var face = Skin(parent, name, rect, NineSlice(sprite, 35f, 1.3f), Color.white, true);
            var button = face.gameObject.AddComponent<Button>();
            button.targetGraphic = face;
            var colors = button.colors;
            colors.highlightedColor = new Color32(235, 249, 242, 255);
            colors.pressedColor = new Color32(177, 210, 197, 255);
            colors.disabledColor = new Color32(212, 205, 185, 255);
            button.colors = colors;
            button.onClick.AddListener(() =>
            {
                sound?.Play(CourierAudio.Effect.Click);
                callback();
            });
            if (title != null)
            {
                const float padding = 24f;
                const float labelAllowance = 6f;
                var label = Label(face.rectTransform, "Label", new Rect(),
                    title, size, true, TextAlignmentOptions.MidlineLeft);
                var hasIcon = icon.HasValue || artIcon != null;
                var iconWidth = hasIcon ? iconSize + 16f : 0f;
                var textWidth = label.GetPreferredValues(title, Mathf.Infinity, Mathf.Infinity).x;
                var availableWidth = rect.width - padding * 2 - iconWidth - labelAllowance;
                if (textWidth > availableWidth)
                {
                    label.fontSize *= availableWidth / textWidth;
                    textWidth = availableWidth;
                }
                var groupWidth = textWidth + iconWidth;
                var left = (rect.width - groupWidth) / 2;
                Place(label.rectTransform, new Rect(left + iconWidth, 8, textWidth + labelAllowance, rect.height - 16));
                if (icon.HasValue)
                    Glyph(face.rectTransform, "Icon", left + iconSize / 2, rect.height / 2, iconSize, icon.Value);
                else if (artIcon != null)
                    Picture(face.rectTransform, "Icon",
                        new Rect(left, (rect.height - iconSize) / 2, iconSize, iconSize), artIcon);
            }
            else if (icon.HasValue)
            {
                Glyph(face.rectTransform, "Icon", rect.width / 2, rect.height / 2, iconSize, icon.Value);
            }
            return button;
        }

        private RectTransform Panel(RectTransform parent, string name, Rect rect, Color color,
            float thickness, bool interactive = false)
        {
            var border = Skin(parent, name, rect, rounded, Ink, interactive).rectTransform;
            Skin(border, "Fill", new Rect(thickness, thickness, rect.width - thickness * 2,
                rect.height - thickness * 2), rounded, color);
            return border;
        }

        private Image Frame(RectTransform parent, string name, Rect rect, Color tint) =>
            Skin(parent, name, rect, outline, tint);

        private static Image Skin(RectTransform parent, string name, Rect rect, Sprite sprite, Color tint,
            bool interactive = false)
        {
            var image = Picture(parent, name, rect, sprite, tint, interactive);
            image.type = Image.Type.Sliced;
            return image;
        }

        private TMP_Text Label(RectTransform parent, string name, Rect rect, string text, float size,
            bool bold = false, TextAlignmentOptions alignment = TextAlignmentOptions.Center)
        {
            var label = Region(parent, name, rect).gameObject.AddComponent<TextMeshProUGUI>();
            label.font = font;
            label.text = text;
            label.fontSize = size;
            label.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
            if (bold)
                label.fontWeight = FontWeight.Bold;
            label.color = Ink;
            label.alignment = alignment;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.raycastTarget = false;
            return label;
        }

        private static CourierGlyph Glyph(RectTransform parent, string name, float x, float y, float size,
            CourierGlyph.Shape shape)
        {
            var rect = Region(parent, name, new Rect(x - size / 2, y - size / 2, size, size));
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(x, -y);
            var glyph = rect.gameObject.AddComponent<CourierGlyph>();
            glyph.color = Ink;
            glyph.SetShape(shape);
            return glyph;
        }

        private static Image Picture(RectTransform parent, string name, Rect rect, Sprite sprite = null,
            Color? tint = null, bool interactive = false, bool preserve = true)
        {
            var image = Region(parent, name, rect).gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = tint ?? Color.white;
            image.preserveAspect = preserve;
            image.raycastTarget = interactive;
            return image;
        }

        private static RectTransform Region(RectTransform parent, string name, Rect rect)
        {
            var region = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            region.SetParent(parent, false);
            region.anchorMin = region.anchorMax = new Vector2(0, 1);
            region.pivot = new Vector2(0, 1);
            Place(region, rect);
            return region;
        }

        private static void Place(RectTransform region, Rect rect)
        {
            region.anchoredPosition = new Vector2(rect.x, -rect.y);
            region.sizeDelta = rect.size;
        }

        private Sprite NineSlice(Sprite sprite, float border, float scale)
        {
            var instance = Sprite.Create(sprite.texture, sprite.rect, new Vector2(0.5f, 0.5f),
                sprite.pixelsPerUnit * scale, 0, SpriteMeshType.FullRect, Vector4.one * border, false);
            instance.name = sprite.name;
            generatedSprites.Add(instance);
            return instance;
        }

        private Sprite RoundedSprite(string name, bool ring, out Texture2D texture)
        {
            const int size = 128;
            const float radius = 36f;
            const float inset = 6f;
            const float stroke = 10f;
            var pixels = new Color32[size * size];
            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    var delta = new Vector2(Mathf.Abs(x + 0.5f - size / 2f), Mathf.Abs(y + 0.5f - size / 2f));
                    delta -= Vector2.one * (size / 2f - inset - radius);
                    var distance = Vector2.Max(delta, Vector2.zero).magnitude +
                        Mathf.Min(Mathf.Max(delta.x, delta.y), 0f) - radius;
                    var coverage = Mathf.Clamp01(0.5f - distance);
                    if (ring)
                        coverage *= Mathf.Clamp01(0.5f + distance + stroke);
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(255 * coverage));
                }
            }
            texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.SetPixels32(pixels);
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.Apply(false, true);
            var sprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f),
                200, 0, SpriteMeshType.FullRect, Vector4.one * (radius + inset + 2), false);
            sprite.name = name;
            generatedSprites.Add(sprite);
            return sprite;
        }

        private void OnDestroy()
        {
            foreach (var sprite in generatedSprites)
                Destroy(sprite);
            Destroy(roundedTexture);
            Destroy(outlineTexture);
        }
    }
}

