using UnityEngine; // Gives access to AsyncOperation
using UnityEngine.SceneManagement; // Gives access to scene loading

namespace LandGrand
{
    /// <summary>
    /// Opens the next screen at once, with no fade or other effect (D-080). It loads one scene at a time,
    /// so a second tap cannot start another load while the first one is still running.
    /// </summary>
    public static class SceneSwitch
    {
        static AsyncOperation loading; // The running load, or null before the first one

        /// <summary>True while the next scene is still loading.</summary>
        public static bool IsBusy => loading != null && !loading.isDone; // Lets screens ignore taps during a load

        /// <summary>Opens the scene. Does nothing if another scene is already loading.</summary>
        public static void LoadScene(string sceneName) // Goes to another screen
        {
            if (IsBusy) return; // Only one load at a time
            loading = SceneManager.LoadSceneAsync(sceneName); // The old screen stays until the new one is ready
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] // Runs each time Play mode starts
        static void Reset() => loading = null; // Forgets a load that was cut short when Play mode stopped
    }
}
