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
        [SerializeField] private Texture2D marketDialogue;
        [SerializeField] private Texture2D parkGate;
        [SerializeField] private Texture2D gardenDialogue;
        [SerializeField] private Texture2D gardenEnding;

        private static readonly string[] Prologue =
        {
            "Semalam, badai besar melanda kota.",
            "Dahan tumbang merusak motor gerbang. Jalan ke Pasar pun tertutup.",
            "Paginya, Kurir Robot mendapat kiriman suku cadang untuk bengkel.",
            "Dengan gerbang utama masih macet, Robot mencari Rani di pintu servis."
        };

        private static readonly (bool Resident, string Text)[] WorkshopIntro =
        {
            (false, "Paket suku cadang buat Bengkel Rani. Aku taruh di mana?"),
            (true, "Di meja dekat bendera hijau. Tapi pintu servisnya masih terkunci."),
            (false, "Petak kuning itu buat buka pintu?"),
            (true, "Iya. Injak petaknya. Pintunya tetap terbuka setelah kamu turun."),
            (false, "Oke. Aku cari rute yang lewat paket, sakelar, dan meja.")
        };

        private static readonly (bool Resident, string Text)[] WorkshopEnding =
        {
            (true, "Nah, motornya hidup lagi. Coba lihat, gerbangnya mulai bergerak!"),
            (false, "Jalan ke Pasar terbuka. Ada kiriman yang menunggu di sana?")
        };

        private static readonly (bool Resident, string Text)[] MarketIntro =
        {
            (false, "Bu Sari, ada dua paket di sini. Yang mana dulu?"),
            (true, "Yang berlogo apel dulu, ke Kios Buah. Setelah itu, antar paket roti ke Kios Roti."),
            (false, "Kalau aku lewat paket roti dulu, boleh langsung kuambil?"),
            (true, "Tunggu sampai kiriman pertama sampai. Urutan tiap pengiriman ada di daftar."),
            (false, "Siap! Aku susun satu rute untuk kedua paket.")
        };

        private static readonly (bool Resident, string Text)[] MarketEnding =
        {
            (true, "Semua paket sudah sampai. Kami juga sudah memindahkan peti dari lorong belakang."),
            (false, "Oh, lorong itu tembus ke Taman Kota!"),
            (true, "Betul. Terima kasih, Kurir. Sekarang warga bisa lewat lagi.")
        };

        private static readonly (bool Resident, string Text)[] GardenIntro =
        {
            (false, "Pak Jaya, baki benihnya aku antar ke mana?"),
            (true, "Ke meja semai dekat bendera hijau. Kalau terguncang, benihnya bisa tumpah."),
            (false, "Batu yang mencuat itu boleh kulewati waktu masih kosong?"),
            (true, "Boleh. Setelah ambil baki, cari jalur yang rata."),
            (false, "Siap. Aku cek jalur ke baki dan ke meja sebelum berangkat.")
        };

        private static readonly (bool Resident, string Text)[] GardenEnding =
        {
            (true, "Baki benih sampai dengan selamat. Ayo kita mulai menanam."),
            (false, "Gerbang, pasar, dan taman sudah bisa dilalui lagi. Aku bantu siram, ya?"),
            (true, "Boleh! Nanti kalau bunganya mekar, mampir lagi, Kurir.")
        };

        private static readonly Color32 BubblePaper = new Color32(255, 245, 215, 255);
        private static readonly Color32 Amber = new Color32(255, 209, 100, 255);
        private RectTransform storyContent;
        private CourierFlow.StoryPage storyPage;
        private bool inChapterIntro;

        private void ShowStoryPage(CourierFlow.StoryPage page)
        {
            storyPage = page;
            inChapterIntro = false;
            switch (page)
            {
                case CourierFlow.StoryPage.Prologue:
                    ShowPrologue(0);
                    break;
                case CourierFlow.StoryPage.WorkshopEnding:
                    ShowDialogue(CourierFlow.Chapter.Workshop, 0, ending: true);
                    break;
                case CourierFlow.StoryPage.MarketEnding:
                    ShowDialogue(CourierFlow.Chapter.Market, 0, ending: true);
                    break;
                case CourierFlow.StoryPage.GardenEnding:
                    ShowDialogue(CourierFlow.Chapter.Garden, 0, ending: true);
                    break;
                default:
                    BuildChapterSelection();
                    break;
            }
        }

        private void BackFromStory()
        {
            if (inChapterIntro)
                ShowChapterLevels(levelsChapter);
            else if (gameObject.scene.name == CourierFlow.LevelSelectionScene(levelsChapter))
                NavigateStory(CourierFlow.StoryPage.Chapters);
            else if (storyPage is CourierFlow.StoryPage.WorkshopEnding or CourierFlow.StoryPage.MarketEnding or CourierFlow.StoryPage.GardenEnding)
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

            var workshopButton = AddPlayableChapter(0, CourierFlow.Chapter.Workshop, workshopDialogue);
            var marketButton = AddPlayableChapter(1, CourierFlow.Chapter.Market, marketDialogue, "Selesaikan Bengkel");
            var gardenButton = AddPlayableChapter(2, CourierFlow.Chapter.Garden, gardenDialogue, "Selesaikan Pasar");
            FocusStoryButton(gardenButton ?? marketButton ?? workshopButton);
        }

        private Button AddPlayableChapter(int index, CourierFlow.Chapter chapter, Texture2D preview, string prerequisite = null)
        {
            var allowed = CourierFlow.ChapterUnlocked(chapter);
            var scene = CourierFlow.LevelSelectionScene(chapter);
            var available = allowed && CourierFlow.IsAvailable(scene);
            var title = CourierFlow.ChapterTitle(chapter);
            var card = ChapterCard(index, title, preview, available);
            var buttonRect = new Rect(25, 477, 388, 85);
            if (!available)
            {
                Status(card, buttonRect, allowed ? "Segera Hadir" : prerequisite, allowed ? null : lockedIcon);
                return null;
            }

            var completed = CourierFlow.LevelsCompleted(chapter);
            Label(card, "Progres", new Rect(25, 397, 388, 47),
                $"{completed} / {CourierFlow.LevelCount(chapter)} level selesai", 28);
            if (CourierFlow.ChapterCompleted(chapter) && completedIcon != null)
                Image(card, "Selesai", new Rect(367, 38, 44, 44), completedIcon, Color.white);
            return Button(card, "Mainkan" + CourierFlow.ChapterScene(chapter), buttonRect, "Pilih Level", primarySkin, () => Navigate(scene), 38,
                glyph: CourierGlyph.Shape.Play);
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

        private Texture2D ChapterIntroArt(CourierFlow.Chapter chapter) => chapter switch
        {
            CourierFlow.Chapter.Market => marketDialogue,
            CourierFlow.Chapter.Garden => gardenDialogue,
            _ => workshopDialogue
        };

        private void ShowDialogue(CourierFlow.Chapter chapter, int index, bool ending)
        {
            var (endingScene, endingArt, introLines, endingLines, residentName) = chapter switch
            {
                CourierFlow.Chapter.Market => ("JalurKeTaman", parkGate, MarketIntro, MarketEnding, "Bu Sari"),
                CourierFlow.Chapter.Garden => ("TamanTumbuhKembali", gardenEnding, GardenIntro, GardenEnding, "Pak Jaya"),
                _ => ("JalurKePasar", marketGate, WorkshopIntro, WorkshopEnding, "Rani")
            };
            var scene = ending ? endingScene : "Dialog" + CourierFlow.ChapterScene(chapter);
            var art = ending ? endingArt : ChapterIntroArt(chapter);
            NewStoryContent(scene);
            StoryArt(storyContent, "Latar", new Rect(Vector2.zero, ReferenceSize), art);
            Button(storyContent, "Kembali", new Rect(36, 28, 205, 64), "Kembali", secondarySkin, BackFromStory, 28,
                glyph: CourierGlyph.Shape.Arrow);

            var lines = ending ? endingLines : introLines;
            var (resident, dialogue) = lines[index];
            var workshop = chapter == CourierFlow.Chapter.Workshop;
            var reverse = ending && workshop;
            var left = resident != reverse ? 470f : 70f;
            var tailX = !workshop ? (resident ? 1030f : 365f) :
                reverse ? (resident ? 360f : 876f) : (resident ? 840f : 390f);
            var bubbleRect = new Rect(left, 654, 765, 132);
            Skin(storyContent, "BubbleOutline", bubbleRect, panelSkin, Ink);
            var bubble = Skin(storyContent, "Bubble", new Rect(left + 4, 658, 757, 124), panelSkin, BubblePaper).rectTransform;
            var tail = Region(storyContent, "EkorBubble", new Rect(tailX, 616, 46, 46)).gameObject.AddComponent<CourierGlyph>();
            tail.color = BubblePaper;
            tail.SetShape(CourierGlyph.Shape.SpeechTail);
            var label = Label(bubble, "Dialog", new Rect(27, 22, 700, 91), dialogue, 32, TextAlignmentOptions.MidlineLeft);
            label.textWrappingMode = TextWrappingModes.Normal;
            var residentWidth = chapter == CourierFlow.Chapter.Garden ? 184 : 155;
            var nameRect = new Rect(left + 25, 624, resident ? residentWidth : 235, 49);
            Skin(storyContent, "LatarNama", nameRect, secondarySkin, resident ? Amber : Accent);
            var nameTextRect = new Rect(nameRect.x + 14, nameRect.y, nameRect.width - 28, nameRect.height);
            FitLabelWidth(Label(storyContent, "Nama", nameTextRect, resident ? residentName : "Kurir Robot", 28));

            var last = index + 1 == lines.Length;
            FocusStoryButton(Button(storyContent, "LanjutDialog", new Rect(1245, 724, 160, 64),
                last ? (ending ? "Pilih Cerita" : "Mainkan") : "Lanjut", primarySkin, () =>
                {
                    if (!last)
                        ShowDialogue(chapter, index + 1, ending);
                    else if (ending)
                        ShowStoryPage(CourierFlow.StoryPage.Chapters);
                    else
                        LoadLevel(chapter, 0);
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
            if (button != null && EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(button.gameObject);
        }
    }
}
