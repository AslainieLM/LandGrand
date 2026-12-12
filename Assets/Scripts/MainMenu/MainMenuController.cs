using LandGrand.StartScreen; // Gives access to the shared music player and background scrolling
using UnityEngine; // Gives access to MonoBehaviour, AudioSource and Application
using UnityEngine.InputSystem; // Gives access to the keyboard, where Android's Back button shows up as Escape
using LandGrand.Rules; // Gives access to Collection
using TMPro; // Gives access to TMP_Text
using UnityEngine.UI; // Gives access to Button

namespace LandGrand.MainMenu
{
    /// <summary>
    /// Runs the Main Menu (requirement LG-16): Play, Settings, Tutorial and Exit, around the base camp (D-054),
    /// with the player badge in the top-left corner that opens the Profile (D-052).
    /// Only one panel is open at a time. Android's Back button closes the open panel,
    /// or asks "Exit game?" when no panel is open.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [Header("Main buttons")]
        public Button playButton; // Opens the Landform Map, or "Coming soon" until that scene exists
        public Button settingsButton; // Opens the Settings panel
        public Button tutorialButton; // Opens the Tutorial panel
        public Button exitButton; // Asks "Exit game?"
        public GameObject mainButtons; // Group that holds the four main buttons
        public Button profileButton; // Player badge in the top-left corner: opens the Profile (D-052, D-054)
        public TMP_Text profileName; // The explorer's name on the badge
        public TMP_Text profileStars; // Stars earned, on the badge
        public TMP_Text profileFound; // Rock and mineral kinds found out of all, on the badge

        [Header("Panels")]
        public GameObject dim; // Dark see-through layer behind an open panel
        public GameObject settingsPanel; // Music and sound-effects volume
        public GameObject tutorialPanel; // Picture pages that explain how to play
        public NamePanel namePanel; // Asks for the player's name the first time Play is tapped
        public GameObject comingSoonPanel; // Shown by Play while the Landform Map is not built
        public GameObject exitPanel; // "Exit game?" with Yes and No

        [Header("Panel buttons")]
        public Button[] backButtons; // Every Back button; each one closes its panel
        public Button exitYesButton; // Quits the game
        public Button exitNoButton; // Closes the "Exit game?" panel

        [Header("Play")]
        [Tooltip("Scene that Play opens. Until it is in the build list, Play shows the Coming Soon panel.")]
        public string playScene = "LandformMap"; // Name of the Landform Map scene (requirement LG-17)
        public string profileScene = "Profile"; // Name of the Profile scene (D-052)

        [Header("Sound")]
        public StartScreenMusic music; // Plays the Quest music and the ambience
        public AudioClip clickSound; // Short sound played by every button
        public CanvasGroup ui; // Whole menu; used to stop taps while leaving

        AudioSource sfx; // Plays the click sound
        GameObject openPanel; // The panel that is open now, or null when none is open
        bool leaving; // True once the menu is loading another scene or quitting

        void Awake() // Runs once when the menu opens: sets up sounds and buttons
        {
            ParallaxLayer.WalkSpeedScale = 1f; // The start screen may leave the background stopped; make it scroll again
            sfx = gameObject.AddComponent<AudioSource>(); // Make a sound player for the click
            sfx.playOnAwake = false; // Do not play anything by itself

            playButton.onClick.AddListener(Play); // Play button runs Play()
            settingsButton.onClick.AddListener(() => Open(settingsPanel)); // Settings button opens Settings
            tutorialButton.onClick.AddListener(() => Open(tutorialPanel)); // Tutorial button opens Tutorial
            exitButton.onClick.AddListener(() => Open(exitPanel)); // Exit button asks "Exit game?"
            foreach (var back in backButtons) back.onClick.AddListener(Close); // Every Back button closes its panel
            exitYesButton.onClick.AddListener(Quit); // Yes quits the game
            exitNoButton.onClick.AddListener(Close); // No closes the question
            namePanel.Accepted += OpenPlayScene; // A saved name carries on to the Landform Map
            settingsPanel.GetComponent<SettingsPanel>().Saved += Close; // Save closes the Settings panel
            profileButton.onClick.AddListener(OpenProfile); // The portrait opens the Profile
            var explorer = GameProgress.Current.Name; // The saved name, empty before the first Play
            profileName.text = string.IsNullOrEmpty(explorer) ? "Explorer" : explorer; // The name, or "Explorer" before one is set
            profileStars.text = GameProgress.Current.TotalStars.ToString(); // Best stars over every level
            profileFound.text = Collection.FoundCount(GameProgress.Current) + "/" + Collection.TotalCount; // Kinds found out of all kinds

            var everyButton = ui.GetComponentsInChildren<Button>(true); // All menu buttons, also those in closed panels
            foreach (var button in everyButton) button.onClick.AddListener(PlayClick); // Every button makes the click sound

            Close(); // Start with no panel open
        }

        void Update() // Runs every frame: watches for the Back button
        {
            if (leaving || SceneSwitch.IsBusy) return; // Ignore the Back button while leaving or loading
            var keyboard = Keyboard.current; // The keyboard; on Android it carries the Back button
            if (keyboard == null || !keyboard.escapeKey.wasPressedThisFrame) return; // Do nothing unless Back (or Escape) was just pressed
            PlayClick(); // Back makes the same click as a button
            if (openPanel != null) Close(); // Back closes the open panel
            else Open(exitPanel); // With no panel open, Back asks "Exit game?"
        }

        void Open(GameObject panel) // Shows one panel (or none) and hides the rest
        {
            settingsPanel.SetActive(panel == settingsPanel); // Show Settings only if it is the one asked for
            tutorialPanel.SetActive(panel == tutorialPanel); // Show Tutorial only if it is the one asked for
            namePanel.gameObject.SetActive(panel == namePanel.gameObject); // Show the name panel only if it is the one asked for
            comingSoonPanel.SetActive(panel == comingSoonPanel); // Show Coming Soon only if it is the one asked for
            exitPanel.SetActive(panel == exitPanel); // Show "Exit game?" only if it is the one asked for
            dim.SetActive(panel != null); // Darken the background while a panel is open
            mainButtons.SetActive(panel == null); // Hide the main buttons while a panel is open
            openPanel = panel; // Remember which panel is open
        }

        void Close() => Open(null); // Closing means "open no panel"

        void OpenProfile() // What the explorer portrait does
        {
            if (!Application.CanStreamedLevelBeLoaded(profileScene)) { Open(comingSoonPanel); return; } // Not in the build yet: say it is coming soon
            BeginLeaving(); // Stop taps
            SceneSwitch.LoadScene(profileScene); // Open the Profile
        }

        void Play() // What the Play button does
        {
            if (string.IsNullOrEmpty(GameProgress.Current.Name)) Open(namePanel.gameObject); // First time: ask for the name before anything else
            else OpenPlayScene(); // Name already saved: go straight on
        }

        void OpenPlayScene() // Opens the Landform Map, or says it is coming soon
        {
            if (Application.CanStreamedLevelBeLoaded(playScene)) // If the Landform Map is in the build
            {
                BeginLeaving(); // Stop taps
                SceneSwitch.LoadScene(playScene); // Open the Landform Map
            }
            else Open(comingSoonPanel); // Otherwise tell the player it is coming soon
        }

        void Quit() // What the Yes button in "Exit game?" does
        {
            BeginLeaving(); // Stop taps
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false; // In the Unity Editor, stop Play mode
#else
            Application.Quit(); // On Android, close the game
#endif
        }

        void BeginLeaving() // Shared first step before leaving the menu
        {
            leaving = true; // Stop more taps and Back presses
            ui.interactable = false; // Make every button stop reacting
        }

        void PlayClick() // Plays the button click sound
        {
            if (clickSound != null) sfx.PlayOneShot(clickSound, GameSettings.SfxVolume); // Play the click at the player's sound-effects volume
        }
    }
}
