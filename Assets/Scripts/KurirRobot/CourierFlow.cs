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
        private const string CompletionKey = "KurirRobot.Completed.";

        internal static bool IsAvailable(string scene) => Application.CanStreamedLevelBeLoaded(scene);

        internal static bool Completed(string scene) => PlayerPrefs.GetInt(CompletionKey + scene) == 1;

        internal static void RecordCompletion()
        {
            var scene = SceneManager.GetActiveScene().name;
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
