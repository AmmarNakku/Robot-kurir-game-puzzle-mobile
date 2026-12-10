using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace KurirRobot
{
    [RequireComponent(typeof(Canvas))]
    public sealed partial class CourierMenu : MonoBehaviour
    {
        [SerializeField] private bool stageSelection;
        [SerializeField] private TMP_FontAsset font;
        [SerializeField] private Sprite backdrop;
        [SerializeField] private Sprite logo;
        [SerializeField] private Sprite chatGptLogo;
        [SerializeField] private Sprite primary;
        [SerializeField] private Sprite secondary;
        [SerializeField] private Sprite panel;
        [SerializeField] private Sprite stageIcon;
        [SerializeField] private Sprite settingsIcon;
        [SerializeField] private Sprite exitIcon;
        [SerializeField] private Sprite lockedIcon;
        [SerializeField] private Sprite completedIcon;
        [SerializeField] private Sprite track;
        [SerializeField] private Sprite fill;
        [SerializeField] private Sprite thumb;
        [SerializeField] private Sprite[] stagePreviews;

        private static readonly Color32 Ink = new Color32(26, 44, 64, 255);
        private static readonly Color32 Paper = new Color32(248, 236, 213, 255);
        private static readonly Color32 Accent = new Color32(80, 209, 195, 255);
        private static readonly Color32 MutedArt = new Color32(218, 211, 192, 255);
        private static readonly Vector2 ReferenceSize = new Vector2(1440, 810);
        private readonly List<Sprite> generatedSprites = new List<Sprite>();
        private readonly Button[] mainActions = new Button[5];
        private CourierAudio sound;
        private RectTransform layout;
        private RectTransform settings;
        private RectTransform credits;
        private RectTransform resetConfirmation;
        private Button openReset;
        private Button cancelReset;
        private Button[] stageActions;
        private Button openSettings;
        private Button closeSettings;
        private Button openCredits;
        private Button closeCredits;
        private Slider music;
        private Slider effects;
        private bool navigating;
        private Sprite primarySkin;
        private Sprite secondarySkin;
        private Sprite panelSkin;

        private void Awake()
        {
            sound = GetComponent<CourierAudio>();
            primarySkin = Sliced(primary, 36f);
            secondarySkin = Sliced(secondary, 36f);
            panelSkin = Sliced(panel, 50f);
            var canvas = (RectTransform)transform;
            var paper = Image(canvas, "Paper", new Rect(), null, Paper);
            paper.rectTransform.anchorMin = Vector2.zero;
            paper.rectTransform.anchorMax = Vector2.one;
            paper.rectTransform.offsetMin = paper.rectTransform.offsetMax = Vector2.zero;
            layout = Centered(canvas, "MenuLayout");
            if (gameObject.scene.name == CourierFlow.Story)
                ShowStoryPage(CourierFlow.TakeStoryPage());
            else if (gameObject.scene.name == CourierFlow.WorkshopLevels)
                ShowChapterLevels(CourierFlow.Chapter.Workshop);
            else if (gameObject.scene.name == CourierFlow.MarketLevels)
                ShowChapterLevels(CourierFlow.Chapter.Market);
            else if (gameObject.scene.name == CourierFlow.GardenLevels)
                ShowChapterLevels(CourierFlow.Chapter.Garden);
            else if (stageSelection)
                BuildStageSelection();
            else
                BuildMain();
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null || !keyboard.escapeKey.wasPressedThisFrame || navigating)
                return;

            if (settings != null && settings.gameObject.activeSelf)
                ShowSettings(false);
            else if (credits != null && credits.gameObject.activeSelf)
                ShowCredits(false);
            else if (resetConfirmation != null && resetConfirmation.gameObject.activeSelf)
                ShowResetConfirmation(false);
            else if (storyContent != null)
                BackFromStory();
            else if (stageSelection)
                Navigate(CourierFlow.Main);
        }

        private void BuildMain()
        {
            Image(layout, "Backdrop", new Rect(Vector2.zero, ReferenceSize), backdrop, Color.white, preserve: false);
            Image(layout, "Logo", new Rect(78, 32, 437, 247), logo, Color.white);
            mainActions[0] = Button(layout, "Mulai", new Rect(63, 310, 466, 94), "Mulai", primarySkin,
                () => NavigateStory(CourierFlow.StoryPage.Prologue), 46, glyph: CourierGlyph.Shape.Play);
            mainActions[1] = Button(layout, "Tutorial", new Rect(63, 428, 466, 94), "Tutorial", secondarySkin,
                () => Navigate(CourierFlow.Stages), 42, stageIcon);
            mainActions[2] = openSettings = Button(layout, "Pengaturan", new Rect(63, 546, 466, 94), "Pengaturan", secondarySkin,
                () => ShowSettings(true), 46, settingsIcon);
            mainActions[3] = Button(layout, "Keluar", new Rect(63, 664, 466, 94), "Keluar", secondarySkin,
                Exit, 46, exitIcon);
            mainActions[4] = openCredits = Button(layout, "BukaKredit", new Rect(1327, 707, 82, 72), "©", secondarySkin,
                () => ShowCredits(true), 40);
            BuildSettings();
            BuildCredits();
        }

        private void NavigateStory(CourierFlow.StoryPage page)
        {
            if (navigating || !CourierFlow.IsAvailable(CourierFlow.Story))
                return;

            navigating = true;
            CourierFlow.OpenStory(page);
        }

        private void BuildCredits()
        {
            credits = Modal("KreditOverlay", out var content);
            Skin(content, "Panel", new Rect(426, 180, 588, 450), panelSkin, Color.white);
            Label(content, "Judul", new Rect(462, 208, 516, 66), "Kredit", 50);
            Label(content, "Pengembang", new Rect(462, 292, 516, 42), "Pengembang", 25);
            var author = Label(content, "Nama", new Rect(468, 335, 504, 48), "Ammar Mohamad Qatar", 36);
            FitLabelWidth(author);
            Image(content, "LogoChatGPT", new Rect(684, 408, 72, 72), chatGptLogo, Color.white);
            Label(content, "Atribusi", new Rect(462, 486, 516, 37), "Dibantu ChatGPT dari OpenAI", 25);
            closeCredits = Button(content, "TutupKredit", new Rect(570, 546, 300, 59), "Kembali", primarySkin,
                () => ShowCredits(false), 30);
            credits.gameObject.SetActive(false);
        }

        private void ShowCredits(bool visible)
        {
            foreach (var action in mainActions)
                action.interactable = !visible;
            credits.gameObject.SetActive(visible);
            var events = EventSystem.current;
            if (events != null)
                events.SetSelectedGameObject(visible ? closeCredits.gameObject : openCredits.gameObject);
        }

        private void BuildStageSelection()
        {
            Button(layout, "Kembali", new Rect(36, 35, 246, 71), "Kembali", secondarySkin,
                () => Navigate(CourierFlow.Main), 31, glyph: CourierGlyph.Shape.Arrow);
            openReset = Button(layout, "ResetProgres", new Rect(1078, 35, 326, 71), "Reset Progres", secondarySkin,
                () => ShowResetConfirmation(true), 28, glyph: CourierGlyph.Shape.Reset);
            Label(layout, "Heading", new Rect(286, 23, 868, 105), "Pilih Tahap", 79);
            Image(layout, "Underline", new Rect(493, 131, 454, 6), null, Accent);

            CreateStage(0, "Tutorial", CourierFlow.Tutorial, null, null);
            CreateStage(1, "Uji Coba", CourierFlow.Trial, CourierFlow.Tutorial, "Tutorial");
            CreateStage(2, "Final", CourierFlow.Final, CourierFlow.Trial, "Uji Coba");
            stageActions = layout.GetComponentsInChildren<Button>();
            BuildResetConfirmation();
        }

        private void CreateStage(int index, string title, string scene, string requiredScene, string requiredLabel)
        {
            const float width = 438f;
            var ready = requiredScene == null || CourierFlow.Completed(requiredScene);
            var available = ready && CourierFlow.IsAvailable(scene);
            var completed = CourierFlow.Completed(scene);
            var bounds = new Rect(37 + index * 464, 184, width, 594);
            var card = Skin(layout, scene + "Card", bounds, panelSkin, available ? Accent : Color.white).rectTransform;
            if (available)
                Skin(card, "Inner", new Rect(8, 8, width - 16, bounds.height - 16), panelSkin, Color.white);
            Label(card, "StageTitle", new Rect(19, 20, width - 38, 76), title, 55);
            if (completed)
                Image(card, "Selesai", new Rect(width - 70, 32, 44, 44), completedIcon, Color.white);
            Image(card, "Preview", new Rect(25, 111, width - 50, 343), stagePreviews[index],
                available ? Color.white : MutedArt);
            var buttonRect = new Rect(25, 477, width - 50, 85);
            if (available)
            {
                Button(card, "Mainkan", buttonRect, completed ? "Main Lagi" : "Mainkan", primarySkin,
                    () => Navigate(scene), 38, glyph: CourierGlyph.Shape.Play);
            }
            else
            {
                Status(card, buttonRect, ready ? "Segera Hadir" : "Selesaikan " + requiredLabel, lockedIcon);
            }
        }

        private void BuildSettings()
        {
            settings = Modal("PengaturanOverlay", out var content);
            Skin(content, "Panel", new Rect(432, 187, 576, 429), panelSkin, Color.white);
            Label(content, "Title", new Rect(464, 216, 512, 77), "Pengaturan", 49);
            Label(content, "MusicLabel", new Rect(478, 324, 182, 44), "Musik", 29, TextAlignmentOptions.MidlineLeft);
            Label(content, "EffectsLabel", new Rect(478, 400, 182, 44), "Efek Suara", 29, TextAlignmentOptions.MidlineLeft);
            music = CourierVolumeControl.Add(content, "Musik", new Rect(676, 325, 269, 42),
                track, fill, thumb, CourierAudio.MusicVolume, CourierAudio.SetMusicVolume);
            effects = CourierVolumeControl.Add(content, "EfekSuara", new Rect(676, 401, 269, 42),
                track, fill, thumb, CourierAudio.EffectsVolume, CourierAudio.SetEffectsVolume);
            closeSettings = Button(content, "Kembali", new Rect(547, 493, 346, 77), "Kembali", primarySkin,
                () => ShowSettings(false), 33);
            settings.gameObject.SetActive(false);
        }

        private void BuildResetConfirmation(CourierFlow.Chapter? chapter = null)
        {
            resetConfirmation = Modal(chapter.HasValue ? "ResetCeritaOverlay" : "ResetProgresOverlay", out var content);
            Skin(content, "Panel", new Rect(420, 232, 600, 346), panelSkin, Color.white);
            var title = Label(content, "Title", new Rect(450, 254, 540, 70),
                chapter.HasValue ? $"Ulangi cerita {CourierFlow.ChapterTitle(chapter.Value)}?" : "Reset progres?", 44);
            FitLabelWidth(title);
            Label(content, "Message", new Rect(470, 333, 500, 90),
                chapter.HasValue ? $"Progres bab ini kembali ke awal.\nLevel 2–{CourierFlow.LevelCount(chapter.Value)} akan terkunci."
                    : "Uji Coba dan Final akan terkunci lagi.\nTutorial bisa dimainkan dari awal.", 26);
            cancelReset = Button(content, "Batal", new Rect(457, 457, 249, 74), "Batal", primarySkin,
                () => ShowResetConfirmation(false), 32);
            Button(content, "KonfirmasiReset", new Rect(734, 457, 249, 74), "Ya, Reset", secondarySkin,
                () =>
                {
                    if (chapter.HasValue)
                    {
                        CourierFlow.ResetChapterProgress(chapter.Value);
                        ShowResetConfirmation(false);
                        ShowChapterLevels(chapter.Value);
                    }
                    else
                    {
                        CourierFlow.ResetProgress();
                        Navigate(CourierFlow.Stages);
                    }
                }, 32);
            resetConfirmation.gameObject.SetActive(false);
        }

        private void ShowResetConfirmation(bool visible)
        {
            foreach (var action in stageActions)
                action.interactable = !visible;
            resetConfirmation.gameObject.SetActive(visible);
            var events = EventSystem.current;
            if (events != null)
                events.SetSelectedGameObject(visible ? cancelReset.gameObject : openReset.gameObject);
        }

        private RectTransform Modal(string name, out RectTransform content)
        {
            var shade = Image((RectTransform)transform, name, new Rect(), null,
                new Color(0.09f, 0.14f, 0.21f, 0.65f));
            shade.raycastTarget = true;
            var overlay = shade.rectTransform;
            overlay.anchorMin = Vector2.zero;
            overlay.anchorMax = Vector2.one;
            overlay.offsetMin = overlay.offsetMax = Vector2.zero;
            content = Centered(overlay, "Content");
            return overlay;
        }

        private void ShowSettings(bool visible)
        {
            if (visible)
            {
                music.SetValueWithoutNotify(CourierAudio.MusicVolume);
                effects.SetValueWithoutNotify(CourierAudio.EffectsVolume);
            }
            else
            {
                PlayerPrefs.Save();
            }
            foreach (var action in mainActions)
                action.interactable = !visible;
            settings.gameObject.SetActive(visible);
            var events = EventSystem.current;
            if (events != null)
                events.SetSelectedGameObject(visible ? closeSettings.gameObject : openSettings.gameObject);
        }

        private void Navigate(string scene)
        {
            if (navigating || !CourierFlow.IsAvailable(scene))
                return;

            navigating = true;
            CourierFlow.Open(scene);
        }

        private void Exit()
        {
            if (navigating)
                return;

            navigating = true;
            foreach (var action in mainActions)
                action.interactable = false;
            StartCoroutine(FadeAndExit());
        }

        private IEnumerator FadeAndExit()
        {
            const float fadeTime = 0.24f;
            CourierMusic.FadeOut(fadeTime);
            yield return new WaitForSecondsRealtime(fadeTime);
            PlayerPrefs.Save();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.ExitPlaymode();
#else
            Application.Quit();
#endif
        }

        private void Status(RectTransform parent, Rect rect, string title, Sprite icon)
        {
            var surface = Skin(parent, "Terkunci", rect, secondarySkin, Color.white).rectTransform;
            if (icon != null)
                Image(surface, "Icon", new Rect(28, 20, 44, 44), icon, Color.white);
            var left = icon != null ? 88 : 28;
            var label = Label(surface, "Label", new Rect(left, 8, rect.width - left - 28, rect.height - 16), title, 25.5f,
                icon != null ? TextAlignmentOptions.MidlineLeft : TextAlignmentOptions.Center);
            FitLabelWidth(label);
        }

        private Button Button(RectTransform parent, string name, Rect rect, string title, Sprite skin,
            UnityEngine.Events.UnityAction action, float size, Sprite icon = null, CourierGlyph.Shape? glyph = null)
        {
            var face = Skin(parent, name, rect, skin, Color.white);
            var withIcon = icon != null || glyph.HasValue;
            const float padding = 24f;
            const float iconGap = 16f;
            var iconSize = rect.height * 0.47f;
            var left = withIcon ? padding + iconSize + iconGap : padding;
            var label = Label(face.rectTransform, "Label", new Rect(left, 8, rect.width - left - padding, rect.height - 16), title, size,
                withIcon ? TextAlignmentOptions.MidlineLeft : TextAlignmentOptions.Center);
            FitLabelWidth(label);
            var iconRect = new Rect(padding, (rect.height - iconSize) / 2, iconSize, iconSize);
            if (icon != null)
                Image(face.rectTransform, "Icon", iconRect, icon, Color.white);
            if (glyph.HasValue)
            {
                var mark = Region(face.rectTransform, "Icon", iconRect);
                mark.pivot = new Vector2(0.5f, 0.5f);
                mark.anchoredPosition = new Vector2(iconRect.center.x, -iconRect.center.y);
                var graphic = mark.gameObject.AddComponent<CourierGlyph>();
                graphic.color = Ink;
                graphic.SetShape(glyph.Value);
                if (glyph == CourierGlyph.Shape.Arrow)
                    graphic.Face(Direction.Left);
            }
            return BindButton(face, action);
        }

        private Button BindButton(Image face, UnityEngine.Events.UnityAction action)
        {
            face.raycastTarget = true;
            var button = face.gameObject.AddComponent<Button>();
            button.targetGraphic = face;
            var colors = button.colors;
            colors.highlightedColor = new Color32(231, 250, 240, 255);
            colors.selectedColor = new Color32(231, 250, 240, 255);
            colors.pressedColor = new Color32(170, 207, 202, 255);
            button.colors = colors;
            button.onClick.AddListener(() =>
            {
                sound?.Play(CourierAudio.Effect.Click);
                action();
            });
            return button;
        }

        private TMP_Text Label(RectTransform parent, string name, Rect rect, string value, float size,
            TextAlignmentOptions alignment = TextAlignmentOptions.Center)
        {
            var label = Region(parent, name, rect).gameObject.AddComponent<TextMeshProUGUI>();
            label.font = font;
            label.text = value;
            label.fontSize = size;
            label.fontStyle = FontStyles.Bold;
            label.fontWeight = FontWeight.Bold;
            label.alignment = alignment;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.color = Ink;
            label.raycastTarget = false;
            return label;
        }

        private static void FitLabelWidth(TMP_Text label)
        {
            var preferredWidth = label.GetPreferredValues(label.text).x;
            var availableWidth = label.rectTransform.rect.width;
            if (preferredWidth > availableWidth)
                label.fontSize *= availableWidth / preferredWidth;
        }

        private Sprite Sliced(Sprite source, float border)
        {
            var sprite = Sprite.Create(source.texture, source.rect, new Vector2(0.5f, 0.5f),
                source.pixelsPerUnit, 0, SpriteMeshType.FullRect, Vector4.one * border, false);
            generatedSprites.Add(sprite);
            return sprite;
        }

        private RectTransform Centered(RectTransform parent, string name)
        {
            var region = Region(parent, name, new Rect(Vector2.zero, ReferenceSize));
            region.anchorMin = region.anchorMax = region.pivot = new Vector2(0.5f, 0.5f);
            region.anchoredPosition = Vector2.zero;
            return region;
        }

        private static Image Skin(RectTransform parent, string name, Rect rect, Sprite sprite, Color tint)
        {
            var image = Image(parent, name, rect, sprite, tint, preserve: false);
            image.type = UnityEngine.UI.Image.Type.Sliced;
            return image;
        }

        private static Image Image(RectTransform parent, string name, Rect rect, Sprite sprite, Color tint, bool preserve = true)
        {
            var image = Region(parent, name, rect).gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = tint;
            image.preserveAspect = preserve;
            image.raycastTarget = false;
            return image;
        }

        private static RectTransform Region(RectTransform parent, string name, Rect rect)
        {
            var region = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            region.SetParent(parent, false);
            region.anchorMin = region.anchorMax = region.pivot = new Vector2(0, 1);
            region.anchoredPosition = new Vector2(rect.x, -rect.y);
            region.sizeDelta = rect.size;
            return region;
        }

        private void OnDestroy()
        {
            foreach (var sprite in generatedSprites)
                Destroy(sprite);
        }
    }
}
