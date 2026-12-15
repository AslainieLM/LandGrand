using System.Collections.Generic; // Gives access to Dictionary
using UnityEngine; // Gives access to Unity basics such as MonoBehaviour and AudioSource

namespace LandGrand.StartScreen
{
    /// <summary>
    /// Plays this screen's music and ambience as two seamless loops.
    /// The sound players are shared by every screen: the same sound plays on when the next screen opens,
    /// and a sound that was replaced (for example by a level tune) goes on from where it stopped (D-083).
    /// </summary>
    public class StartScreenMusic : MonoBehaviour
    {
        public AudioClip music; // The music loop
        public AudioClip ambience; // The wind-and-birds loop
        [Range(0f, 1f)] public float musicVolume = 0.55f; // Base music loudness
        [Range(0f, 1f)] public float ambienceVolume = 0.35f; // Base ambience loudness
        public float fadeInSeconds = 1.5f; // How long the fade-in takes

        sealed class Loop // One shared sound player that stays when the screen changes
        {
            public AudioSource Source; // Plays the sound
            public float Fade; // 0..1 multiplier that fades a new sound in
        }

        static Loop musicLoop; // Plays the music on every screen
        static Loop ambienceLoop; // Plays the ambience on every screen
        static readonly Dictionary<string, int> Stopped = new Dictionary<string, int>(); // Where each replaced sound stopped, by file name
        static float duck = 1f; // 0..1 multiplier that makes the sound quieter while the game is paused (ticket 12)
        float duckTarget = 1f; // Duck level to move toward; every screen opens at the normal level

        /// <summary>Makes everything quieter (for example 0.3) while the game is paused, or back to normal (1). It changes smoothly.</summary>
        public void DuckTo(float level) => duckTarget = Mathf.Clamp01(level); // The next frames glide to this level

        void Start() // Runs once before the first frame
        {
            if (musicLoop == null) // The first screen of the game makes the shared players
            {
                var host = new GameObject("Shared Music"); // Holds both players
                DontDestroyOnLoad(host); // Stays when the next screen opens
                musicLoop = CreateLoop(host); // Make the music player
                ambienceLoop = CreateLoop(host); // Make the ambience player
            }
            Switch(musicLoop, music); // Start the music, or let it play on
            Switch(ambienceLoop, ambience); // Start the ambience, or let it play on
        }

        static Loop CreateLoop(GameObject host) // Makes one looping, silent sound player
        {
            var source = host.AddComponent<AudioSource>(); // New sound player
            source.loop = true; // Play it again and again
            source.playOnAwake = false; // Wait for Switch to begin
            source.volume = 0f; // Start silent
            return new Loop { Source = source }; // Give it back
        }

        static void Switch(Loop loop, AudioClip clip) // Changes the sound only when this screen uses another one
        {
            var source = loop.Source; // The shared player
            if (source.clip != null && clip != null && source.clip.name == clip.name && source.isPlaying) return; // The same sound plays on
            if (source.clip != null) Stopped[source.clip.name] = source.timeSamples; // Remember where the old sound stopped
            source.Stop(); // Stop the old sound
            source.clip = clip; // The new sound, or none
            loop.Fade = 0f; // Fade in from silent
            source.volume = 0f; // No loud first moment
            if (clip == null) return; // This screen has no such sound
            source.timeSamples = Stopped.TryGetValue(clip.name, out int place) ? place % clip.samples : 0; // Go on from where it stopped, or start at the beginning
            source.Play(); // Start it
        }

        void Update() // Runs every frame
        {
            duck = Mathf.MoveTowards(duck, duckTarget, 3f * Time.unscaledDeltaTime); // Glide to the paused or normal level
            SetVolume(musicLoop, musicVolume); // Music loudness
            SetVolume(ambienceLoop, ambienceVolume); // Ambience loudness
        }

        void SetVolume(Loop loop, float level) // Sets one player's loudness: base level, fade, pause level and the player's setting
        {
            loop.Fade = fadeInSeconds > 0f ? Mathf.MoveTowards(loop.Fade, 1f, Time.unscaledDeltaTime / fadeInSeconds) : 1f; // Move the fade toward full
            loop.Source.volume = level * loop.Fade * duck * GameSettings.MusicVolume; // The music volume from Settings is 0 to 1
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] // Runs each time Play mode starts
        static void ForgetLastGame() // Forgets the last game when Play mode starts again; not named Reset, which Unity calls on a new component and refuses when static
        {
            musicLoop = ambienceLoop = null; // The old players are gone
            Stopped.Clear(); // Every sound starts at the beginning
            duck = 1f; // Normal loudness
        }
    }
}
