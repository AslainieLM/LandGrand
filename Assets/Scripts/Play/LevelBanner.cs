using System; // Gives access to Action
using System.Collections; // Gives access to IEnumerator for the wait
using TMPro; // Gives access to TMP_Text
using UnityEngine; // Gives access to MonoBehaviour, RectTransform and Mathf

namespace LandGrand.Play // Level play scripts live here
{
    /// <summary>
    /// The level start banner (D-055): the level's name shows on a plate for a moment, then goes. It does not slide (D-080).
    /// The level controller holds the clock until it has gone. It runs on real time, so nothing can stall it.
    /// </summary>
    public class LevelBanner : MonoBehaviour // Shows the level name for a moment
    {
        public RectTransform plate; // The plate with the name on it
        public TMP_Text label; // The level name
        public float shownY = 0f; // The plate's height offset while shown
        public float holdSeconds = 0.9f; // Time the name stays on screen

        /// <summary>Shows the name, then calls done. An empty name calls done at once.</summary>
        public void Play(string levelName, Action done) // Starts the banner
        {
            if (string.IsNullOrEmpty(levelName) || plate == null) { gameObject.SetActive(false); done?.Invoke(); return; } // No banner
            label.text = levelName; // The name to show
            gameObject.SetActive(true); // Make it visible
            StartCoroutine(Run(done)); // Show it, wait, hide it
        }

        IEnumerator Run(Action done) // The whole banner
        {
            SetY(shownY); // Put the plate in view
            for (float t = 0f; t < holdSeconds; t += Time.unscaledDeltaTime) yield return null; // Stay a moment
            done?.Invoke(); // The level may start
            gameObject.SetActive(false); // Hide it last, since this stops the banner's own steps
        }

        void SetY(float y) // Puts the plate at a height offset, on a whole pixel
        {
            var p = plate.anchoredPosition; // Where it is
            p.y = Mathf.Round(y); // Whole pixels keep the plate sharp
            plate.anchoredPosition = p; // Move it
        }
    }
}
