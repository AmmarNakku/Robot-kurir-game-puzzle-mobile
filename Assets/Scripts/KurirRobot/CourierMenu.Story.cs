using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KurirRobot
{
    public sealed partial class CourierMenu
    {
        [SerializeField] private Texture2D stormStoryboard;
        [SerializeField] private Texture2D workshopDialogue;
        [SerializeField] private Texture2D marketGate;

        private static readonly string[] Prologue =
        {
            "Semalam, badai besar melanda kota.",
            "Dahan tumbang merusak motor gerbang. Jalan ke Pasar pun tertutup.",
            "Paginya, Kurir Robot mendapat kiriman suku cadang untuk bengkel.",
            "Dengan gerbang utama masih macet, Robot mencari Rani di pintu servis."
        };

        private static readonly (bool Rani, string Text)[] WorkshopIntro =
        {
            (false, "Paket suku cadang buat Bengkel Rani. Aku taruh di mana?"),
            (true, "Di meja dekat bendera hijau. Tapi pintu servisnya masih terkunci."),
            (false, "Petak kuning itu buat buka pintu?"),
            (true, "Iya. Injak petaknya. Pintunya tetap terbuka setelah kamu turun."),
            (false, "Oke. Aku cari rute yang lewat paket, sakelar, dan meja.")
        };

        private static readonly (bool Rani, string Text)[] WorkshopEnding =
        {
            (true, "Nah, motornya hidup lagi. Coba lihat, gerbangnya mulai bergerak!"),
            (false, "Jalan ke Pasar terbuka. Ada kiriman yang menunggu di sana?")
        };

        private static readonly Color32 BubblePaper = new Color32(255, 245, 215, 255);
        private static readonly Color32 Amber = new Color32(255, 209, 100, 255);
        private RectTransform storyContent;
        private CourierFlow.StoryPage storyPage;
        private bool inWorkshopIntro;

        private void ShowStoryPage(CourierFlow.StoryPage page)
        {
            storyPage = page;
            inWorkshopIntro = false;
            switch (page)
            {
                case CourierFlow.StoryPage.Prologue:
                    ShowPrologue(0);
                    break;
                case CourierFlow.StoryPage.WorkshopEnding:
                    ShowDialogue(0, ending: true);
                    break;
                default:
                    BuildChapterSelection();
                    break;
            }
        }

        private void BackFromStory()
        {
            if (inWorkshopIntro || storyPage == CourierFlow.StoryPage.WorkshopEnding)
                ShowStoryPage(CourierFlow.StoryPage.Chapters);
            else
                Navigate(CourierFlow.Main);
        }

        private void NewStoryContent(string name)
        {
            if (storyContent != null)
            {
                storyContent.gameObject.SetActive(false);
                Destroy(storyContent.gameObject);
            }
            storyContent = Region(layout, name, new Rect(Vector2.zero, ReferenceSize));
        }

        private void ShowPrologue(int index)
        {
            NewStoryContent("PrologBadai");
            Label(storyContent, "Judul", new Rect(282, 31, 876, 63), "Prolog Badai", 48);
            Button(storyContent, "Kembali", new Rect(36, 35, 220, 64), "Kembali", secondarySkin,
                BackFromStory, 28, glyph: CourierGlyph.Shape.Arrow);

            var image = StoryArt(storyContent, "PanelProlog", new Rect(248, 115, 944, 530), stormStoryboard);
            // Sample the four illustrated panels inside the storyboard gutters.
            image.uvRect = new Rect(index % 2 == 0 ? 0.006f : 0.505f, index < 2 ? 0.507f : 0.011f,
                0.489f, 0.482f);
            Label(storyContent, "Narasi", new Rect(147, 659, 1146, 51), Prologue[index], 29);
            Label(storyContent, "PanelKe", new Rect(42, 732, 123, 55), $"{index + 1} / {Prologue.Length}", 25);
            var last = index + 1 == Prologue.Length;
            FocusStoryButton(Button(storyContent, "LanjutProlog", new Rect(1113, 724, 288, 66),
                last ? "Pilih Cerita" : "Lanjut", primarySkin,
                () =>
                {
                    if (last)
                        ShowStoryPage(CourierFlow.StoryPage.Chapters);
                    else
                        ShowPrologue(index + 1);
                }, 27, glyph: CourierGlyph.Shape.Play));
        }

        private void BuildChapterSelection()
        {
            NewStoryContent("PilihCerita");
            Button(storyContent, "Kembali", new Rect(36, 35, 246, 71), "Kembali", secondarySkin,
                BackFromStory, 31, glyph: CourierGlyph.Shape.Arrow);
            Label(storyContent, "Heading", new Rect(286, 23, 868, 105), "Pilih Cerita", 79);
            Image(storyContent, "Underline", new Rect(493, 131, 454, 6), null, Accent);

            var completed = CourierFlow.WorkshopLevelsCompleted;
            var finished = completed == WorkshopLevel.Count;
            var workshop = ChapterCard(0, "Bengkel", workshopDialogue, CourierFlow.IsAvailable(CourierFlow.Workshop));
            Label(workshop, "Progres", new Rect(25, 397, 388, 47), $"{completed} / {WorkshopLevel.Count} level selesai", 28);
            if (finished && completedIcon != null)
                Image(workshop, "Selesai", new Rect(367, 38, 44, 44), completedIcon, Color.white);
            FocusStoryButton(Button(workshop, "MainkanBengkel", new Rect(25, 477, 388, 85),
                finished ? "Main Lagi" : completed > 0 ? "Lanjutkan" : "Mainkan", primarySkin, () =>
                {
                    inWorkshopIntro = true;
                    ShowDialogue(0, ending: false);
                }, 38, glyph: CourierGlyph.Shape.Play));

            var market = ChapterCard(1, "Pasar", marketGate, false);
            Status(market, new Rect(25, 477, 388, 85),
                finished ? "Segera Hadir" : "Selesaikan Bengkel", finished ? null : lockedIcon);
            var park = ChapterCard(2, "Taman Kota", null, false);
            Status(park, new Rect(25, 477, 388, 85), "Selesaikan Pasar", lockedIcon);
        }

        private RectTransform ChapterCard(int index, string title, Texture2D preview, bool available)
        {
            var bounds = new Rect(37 + index * 464, 184, 438, 594);
            var card = Skin(storyContent, title + "Card", bounds, panelSkin, available ? Accent : Color.white).rectTransform;
            if (available)
                Skin(card, "Inner", new Rect(8, 8, 422, 578), panelSkin, Color.white);
            Label(card, "Judul", new Rect(19, 20, 400, 76), title, 55);
            var frame = new Rect(25, 110, 388, 270);
            if (preview != null)
            {
                var art = StoryArt(card, "Ilustrasi", frame, preview);
                art.uvRect = new Rect(0.1f, 0.15f, 0.8f, 0.85f);
                art.color = available ? Color.white : MutedArt;
            }
            else
            {
                Skin(card, "LatarIlustrasi", frame, panelSkin, Paper);
                Image(card, "Gembok", new Rect(169, 192, 100, 100), lockedIcon, Color.white);
            }
            return card;
        }

        private void ShowDialogue(int index, bool ending)
        {
            NewStoryContent(ending ? "JalurKePasar" : "DialogBengkel");
            StoryArt(storyContent, "Latar", new Rect(Vector2.zero, ReferenceSize), ending ? marketGate : workshopDialogue);
            Button(storyContent, "Kembali", new Rect(36, 28, 205, 64), "Kembali", secondarySkin, BackFromStory, 28,
                glyph: CourierGlyph.Shape.Arrow);

            var lines = ending ? WorkshopEnding : WorkshopIntro;
            var (rani, dialogue) = lines[index];
            var left = ending ? (rani ? 70f : 470f) : (rani ? 470f : 70f);
            var tailX = ending ? (rani ? 360f : 876f) : (rani ? 840f : 390f);
            var bubbleRect = new Rect(left, 654, 765, 132);
            Skin(storyContent, "BubbleOutline", bubbleRect, panelSkin, Ink);
            var bubble = Skin(storyContent, "Bubble", new Rect(left + 4, 658, 757, 124), panelSkin, BubblePaper).rectTransform;
            var tail = Region(storyContent, "EkorBubble", new Rect(tailX, 616, 46, 46)).gameObject.AddComponent<CourierGlyph>();
            tail.color = BubblePaper;
            tail.SetShape(CourierGlyph.Shape.SpeechTail);
            var label = Label(bubble, "Dialog", new Rect(27, 22, 700, 91), dialogue, 32, TextAlignmentOptions.MidlineLeft);
            label.textWrappingMode = TextWrappingModes.Normal;
            Skin(storyContent, "LatarNama", new Rect(left + 25, 624, rani ? 130 : 235, 49), secondarySkin,
                rani ? Amber : Accent);
            Label(storyContent, "Nama", new Rect(left + 25, 624, rani ? 130 : 235, 49), rani ? "Rani" : "Kurir Robot", 28);

            var last = index + 1 == lines.Length;
            FocusStoryButton(Button(storyContent, "LanjutDialog", new Rect(1245, 724, 160, 64),
                last ? (ending ? "Pilih Cerita" : "Mainkan") : "Lanjut", primarySkin, () =>
                {
                    if (!last)
                        ShowDialogue(index + 1, ending);
                    else if (ending)
                        ShowStoryPage(CourierFlow.StoryPage.Chapters);
                    else if (!navigating && CourierFlow.IsAvailable(CourierFlow.Workshop))
                    {
                        navigating = true;
                        CourierFlow.OpenWorkshop();
                    }
                }, 25));
        }

        private static RawImage StoryArt(RectTransform parent, string name, Rect rect, Texture texture)
        {
            var art = Region(parent, name, rect).gameObject.AddComponent<RawImage>();
            art.texture = texture;
            art.raycastTarget = false;
            return art;
        }

        private static void FocusStoryButton(Button button)
        {
            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(button.gameObject);
        }
    }
}
