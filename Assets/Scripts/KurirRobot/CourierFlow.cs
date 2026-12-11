using UnityEngine;
using UnityEngine.SceneManagement;

namespace KurirRobot
{
    internal static class CourierFlow
    {
        internal const string Main = "MenuUtama";
        internal const string Stages = "PilihTahap";
        internal const string Tutorial = "Tutorial";
        internal const string Trial = "UjiCoba";
        internal const string Final = "Final";
        internal const string Story = "Cerita";
        internal const string WorkshopLevels = "PilihLevelBengkel";
        internal const string Workshop = "Bengkel";
        internal const string MarketLevels = "PilihLevelPasar";
        internal const string Market = "Pasar";
        internal const string GardenLevels = "PilihLevelTamanKota";
        internal const string Garden = "TamanKota";
        private const string CompletionKey = "KurirRobot.Completed.";

        internal enum Chapter { Workshop, Market, Garden }
        internal enum StoryPage { Chapters, Prologue, WorkshopEnding, MarketEnding, GardenEnding }

        internal static int StoryLevelIndex { get; private set; }
        internal static string ChapterScene(Chapter chapter) => chapter switch
        {
            Chapter.Market => Market,
            Chapter.Garden => Garden,
            _ => Workshop
        };
        internal static string ChapterTitle(Chapter chapter) => chapter == Chapter.Garden ? "Taman Kota" : ChapterScene(chapter);
        internal static string LevelSelectionScene(Chapter chapter) => chapter switch
        {
            Chapter.Market => MarketLevels,
            Chapter.Garden => GardenLevels,
            _ => WorkshopLevels
        };
        internal static int LevelCount(Chapter chapter) => chapter switch
        {
            Chapter.Market => MarketLevel.Count,
            Chapter.Garden => GardenLevel.Count,
            _ => WorkshopLevel.Count
        };
        internal static string LevelTitle(Chapter chapter, int index) => chapter switch
        {
            Chapter.Market => MarketLevel.Get(index).Title,
            Chapter.Garden => GardenLevel.Get(index).Title,
            _ => WorkshopLevel.Get(index).Title
        };

        private static string ProgressKey(Chapter chapter) => $"KurirRobot.Story.{chapter}LevelsCompleted";
        private static string IntroKey(Chapter chapter) => $"KurirRobot.Story.{chapter}IntroSeen";
        internal static int LevelsCompleted(Chapter chapter) =>
            Mathf.Clamp(PlayerPrefs.GetInt(ProgressKey(chapter)), 0, LevelCount(chapter));
        internal static bool ChapterCompleted(Chapter chapter) => LevelsCompleted(chapter) == LevelCount(chapter);
        internal static bool ChapterUnlocked(Chapter chapter) => chapter == Chapter.Workshop ||
            (ChapterCompleted(Chapter.Workshop) && (chapter != Chapter.Garden || ChapterCompleted(Chapter.Market)));
        internal static bool IntroSeen(Chapter chapter) =>
            LevelsCompleted(chapter) > 0 || PlayerPrefs.GetInt(IntroKey(chapter)) == 1;

        private static StoryPage nextStoryPage;

        internal static void OpenStory(StoryPage page)
        {
            nextStoryPage = page;
            Open(Story);
        }

        internal static StoryPage TakeStoryPage()
        {
            var page = nextStoryPage;
            nextStoryPage = StoryPage.Chapters;
            return page;
        }

        internal static bool IsLevelUnlocked(Chapter chapter, int level) =>
            ChapterUnlocked(chapter) && level >= 0 && level < LevelCount(chapter) && level <= LevelsCompleted(chapter);

        internal static void OpenLevel(Chapter chapter, int level)
        {
            var scene = ChapterScene(chapter);
            if (!IsLevelUnlocked(chapter, level) || !IsAvailable(scene))
                return;

            if (!IntroSeen(chapter))
            {
                PlayerPrefs.SetInt(IntroKey(chapter), 1);
                PlayerPrefs.Save();
            }

            StoryLevelIndex = level;
            Open(scene);
        }

        internal static void ContinueStory(Chapter chapter)
        {
            if (StoryLevelIndex + 1 < LevelCount(chapter))
                Open(LevelSelectionScene(chapter));
            else
                OpenStory(chapter switch
                {
                    Chapter.Market => StoryPage.MarketEnding,
                    Chapter.Garden => StoryPage.GardenEnding,
                    _ => StoryPage.WorkshopEnding
                });
        }

        internal static void ResetChapterProgress(Chapter chapter)
        {
            PlayerPrefs.DeleteKey(ProgressKey(chapter));
            PlayerPrefs.DeleteKey(IntroKey(chapter));
            StoryLevelIndex = 0;
            PlayerPrefs.Save();
        }

        internal static bool IsAvailable(string scene) => Application.CanStreamedLevelBeLoaded(scene);

        internal static bool Completed(string scene) => PlayerPrefs.GetInt(CompletionKey + scene) == 1;

        internal static void RecordCompletion()
        {
            var scene = SceneManager.GetActiveScene().name;
            if (scene is Workshop or Market or Garden)
            {
                var chapter = scene switch
                {
                    Market => Chapter.Market,
                    Garden => Chapter.Garden,
                    _ => Chapter.Workshop
                };
                if (ChapterUnlocked(chapter) && StoryLevelIndex == LevelsCompleted(chapter))
                {
                    PlayerPrefs.SetInt(ProgressKey(chapter), StoryLevelIndex + 1);
                    PlayerPrefs.Save();
                }
                return;
            }

            if (scene != Tutorial && scene != Trial && scene != Final)
                return;

            PlayerPrefs.SetInt(CompletionKey + scene, 1);
            PlayerPrefs.Save();
        }

        internal static void ResetProgress()
        {
            PlayerPrefs.DeleteKey(CompletionKey + Tutorial);
            PlayerPrefs.DeleteKey(CompletionKey + Trial);
            PlayerPrefs.DeleteKey(CompletionKey + Final);
            PlayerPrefs.Save();
        }

        internal static void Open(string scene)
        {
            if (IsAvailable(scene))
                SceneManager.LoadScene(scene);
        }
    }
}
