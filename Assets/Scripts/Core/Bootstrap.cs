using UnityEngine;

namespace Evo
{
    /// <summary>Runs the game from any scene. "-smoke" (desktop) or "?smoke" (browser) starts the self-test.</summary>
    public static class Bootstrap
    {
        public static bool SmokeRequested =>
            System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-smoke") >= 0 ||
            (Application.absoluteURL ?? "").Contains("?smoke");

        /// <summary>The output folder's name, so that tests running side by side do not share a save.</summary>
        static string SmokeName()
        {
            var args = System.Environment.GetCommandLineArgs();
            int i = System.Array.IndexOf(args, "-smokeOut");
            return i >= 0 && i + 1 < args.Length ? "." + System.IO.Path.GetFileName(args[i + 1]) : "";
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Before()
        {
            // Before any Awake, so the smoke test never loads or overwrites real progress.
            SaveData.Key = SmokeRequested ? "Evolution.SmokeSave" + SmokeName() : "Evolution.Save";
            if (SmokeRequested) SaveData.Wipe();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void After()
        {
            var gm = Object.FindAnyObjectByType<GameManager>();
            if (gm == null) gm = new GameObject("GameManager").AddComponent<GameManager>();
            if (SmokeRequested) gm.gameObject.AddComponent<SmokeTest>();
        }
    }
}
