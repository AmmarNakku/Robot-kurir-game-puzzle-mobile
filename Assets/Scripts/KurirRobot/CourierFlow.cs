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
        internal const string Workshop = "Bengkel";
        private const string CompletionKey = "KurirRobot.Completed.";
        private const string WorkshopProgressKey = "KurirRobot.Story.WorkshopLevelsCompleted";

        internal enum StoryPage { Chapters, Prologue, WorkshopEnding }

        internal static int WorkshopLevelIndex { get; private set; }
        internal static int WorkshopLevelsCompleted =>
            Mathf.Clamp(PlayerPrefs.GetInt(WorkshopProgressKey), 0, WorkshopLevel.Count);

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

        internal static void OpenWorkshop()
        {
            var completed = WorkshopLevelsCompleted;
            WorkshopLevelIndex = completed < WorkshopLevel.Count ? completed : 0;
            Open(Workshop);
        }

        internal static void ContinueWorkshop(int completedLevel)
        {
            if (completedLevel != WorkshopLevelIndex)
                return;

            if (completedLevel + 1 < WorkshopLevel.Count)
            {
                WorkshopLevelIndex++;
                Open(Workshop);
            }
            else
            {
                OpenStory(StoryPage.WorkshopEnding);
            }
        }

        internal static bool IsAvailable(string scene) => Application.CanStreamedLevelBeLoaded(scene);

        internal static bool Completed(string scene) => PlayerPrefs.GetInt(CompletionKey + scene) == 1;

        internal static void RecordCompletion()
        {
            var scene = SceneManager.GetActiveScene().name;
            if (scene == Workshop)
            {
                if (WorkshopLevelIndex == WorkshopLevelsCompleted)
                {
                    PlayerPrefs.SetInt(WorkshopProgressKey, WorkshopLevelIndex + 1);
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
