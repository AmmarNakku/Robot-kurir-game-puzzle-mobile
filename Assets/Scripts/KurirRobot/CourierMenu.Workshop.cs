using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KurirRobot
{
    public sealed partial class CourierMenu
    {
        private static readonly Color32 LockedLevelPaper = new Color32(229, 218, 197, 255);
        private static readonly Color32 CompletedLevelPaper = new Color32(218, 240, 213, 255);

        private CourierFlow.Chapter levelsChapter;

        private void ShowChapterLevels(CourierFlow.Chapter chapter)
        {
            inChapterIntro = false;
            levelsChapter = chapter;
            var chapterName = CourierFlow.ChapterTitle(chapter);
            NewStoryContent(CourierFlow.LevelSelectionScene(chapter));
            var background = StoryArt(storyContent, "IlustrasiBab", new Rect(Vector2.zero, ReferenceSize),
                ChapterIntroArt(chapter));
            background.color = new Color(1f, 1f, 1f, 0.22f);

            Button(storyContent, "Kembali", new Rect(48, 36, 246, 70), "Kembali", secondarySkin,
                BackFromStory, 31, glyph: CourierGlyph.Shape.Arrow);
            openReset = Button(storyContent, "ResetCerita", new Rect(1070, 36, 322, 70), "Reset Cerita",
                secondarySkin, () => ShowResetConfirmation(true), 29, glyph: CourierGlyph.Shape.Reset);

            var completed = CourierFlow.LevelsCompleted(chapter);
            var levelCount = CourierFlow.LevelCount(chapter);
            Skin(storyContent, "PapanProgres", new Rect(420, 24, 600, 180), panelSkin, Color.white);
            Label(storyContent, "Judul", new Rect(439, 32, 562, 75), chapterName, 60);
            Label(storyContent, "ProgresLevel", new Rect(439, 111, 562, 43),
                $"{completed} dari {levelCount} level selesai", 30);
            for (var index = 0; index < levelCount; index++)
            {
                var bar = Image(storyContent, $"Progres_{index + 1}", new Rect(474 + index * 50, 165, 42, 14),
                    null, Ink).rectTransform;
                Image(bar, "Isi", new Rect(2, 2, 38, 10), null, index < completed ? Accent : LockedLevelPaper);
            }

            Button selected = null;
            for (var index = 0; index < levelCount; index++)
            {
                var card = BuildLevelCard(chapter, index, completed);
                if (index == Mathf.Min(completed, levelCount - 1))
                    selected = card;
            }

            stageActions = storyContent.GetComponentsInChildren<Button>();
            if (resetConfirmation == null)
                BuildResetConfirmation(chapter);
            if (selected != null)
                FocusStoryButton(selected);
        }

        private Button BuildLevelCard(CourierFlow.Chapter chapter, int index, int completed)
        {
            const int columns = 5;
            var bounds = new Rect(56 + index % columns * 269, 240 + index / columns * 250, 252, 222);
            var finished = index < completed;
            var current = index == completed;
            var tint = finished ? CompletedLevelPaper : current ? Accent : LockedLevelPaper;
            var face = Skin(storyContent, $"Level_{index + 1}", bounds, panelSkin, tint);
            var card = face.rectTransform;

            Label(card, "NomorLevel", new Rect(22, 31, 208, 70), $"Level {index + 1}", 44);
            var title = Label(card, "NamaLevel", new Rect(26, 100, 200, 54), CourierFlow.LevelTitle(chapter, index), 22);
            title.textWrappingMode = TextWrappingModes.Normal;

            var status = current ? "Mainkan" : finished ? "Selesai" : "Terkunci";
            var badge = Skin(card, "LatarStatus", new Rect(34, 158, 184, 46),
                current ? secondarySkin : panelSkin, Color.white);
            // Keep the sliced corners small enough to leave straight edges on the short badge.
            badge.pixelsPerUnitMultiplier = 4f;
            if (!current)
                Image(badge.rectTransform, "IkonStatus", new Rect(27, 11, 24, 24),
                    finished ? completedIcon : lockedIcon, Color.white);
            var statusText = Label(badge.rectTransform, "StatusLevel",
                current ? new Rect(14, 0, 156, 46) : new Rect(62, 0, 108, 46), status, 22,
                current ? TextAlignmentOptions.Center : TextAlignmentOptions.MidlineLeft);
            FitLabelWidth(statusText);
            return CourierFlow.IsLevelUnlocked(chapter, index) ? BindButton(face, () => ChooseLevel(chapter, index)) : null;
        }

        private void ChooseLevel(CourierFlow.Chapter chapter, int index)
        {
            if (navigating || !CourierFlow.IsLevelUnlocked(chapter, index))
                return;

            if (index == 0 && !CourierFlow.IntroSeen(chapter))
            {
                inChapterIntro = true;
                ShowDialogue(chapter, 0, ending: false);
            }
            else
            {
                LoadLevel(chapter, index);
            }
        }

        private void LoadLevel(CourierFlow.Chapter chapter, int index)
        {
            if (navigating || !CourierFlow.IsLevelUnlocked(chapter, index) || !CourierFlow.IsAvailable(CourierFlow.ChapterScene(chapter)))
                return;

            navigating = true;
            CourierFlow.OpenLevel(chapter, index);
        }
    }
}
