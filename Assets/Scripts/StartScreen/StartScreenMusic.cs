using UnityEngine; // Gives access to Unity basics such as MonoBehaviour and AudioSource

namespace LandGrand.StartScreen
{
    /// <summary>
    /// Plays the start-screen music and the wind-and-birds ambience as two seamless loops.
    /// Both start softly when the screen opens and stop when the next screen opens (D-080).
    /// </summary>
    public class StartScreenMusic : MonoBehaviour
    {
        public AudioClip music; // The music loop
        public AudioClip ambience; // The wind-and-birds loop
        [Range(0f, 1f)] public float musicVolume = 0.55f; // Base music loudness
        [Range(0f, 1f)] public float ambienceVolume = 0.35f; // Base ambience loudness
        public float fadeInSeconds = 1.5f; // How long the fade-in takes

        AudioSource musicSource; // Plays the music
        AudioSource ambienceSource; // Plays the ambience
        float fade;          // 0..1 multiplier applied to both volumes
        float fadeTarget = 1f; // Fade level to move toward
        float fadeRate; // How fast the fade moves, per second
        float duck = 1f; // 0..1 multiplier that makes the sound quieter while the game is paused (ticket 12)
        float duckTarget = 1f; // Duck level to move toward

        /// <summary>Makes everything quieter (for example 0.3) while the game is paused, or back to normal (1). It changes smoothly.</summary>
        public void DuckTo(float level) => duckTarget = Mathf.Clamp01(level); // The next frames glide to this level

        void Awake() // Runs once when the object is created
        {
            musicSource = CreateSource(music); // Make the music player
            ambienceSource = CreateSource(ambience); // Make the ambience player
        }

        AudioSource CreateSource(AudioClip clip) // Makes one looping, silent sound player
        {
            var source = gameObject.AddComponent<AudioSource>(); // New sound player
            source.clip = clip; // Sound to play
            source.loop = true; // Play it again and again
            source.playOnAwake = false; // Wait for Start() to begin
            source.volume = 0f; // Start silent
            return source; // Give it back
        }

        void Start() // Runs once before the first frame
        {
            if (music != null) musicSource.Play(); // Start the music
            if (ambience != null) ambienceSource.Play(); // Start the ambience
            fade = 0f; // Begin silent
            fadeTarget = 1f; // Fade up to full
            fadeRate = fadeInSeconds > 0f ? 1f / fadeInSeconds : float.MaxValue; // Speed of the fade-in
        }

        void Update() // Runs every frame
        {
            fade = Mathf.MoveTowards(fade, fadeTarget, fadeRate * Time.unscaledDeltaTime); // Move the fade level toward its target
            duck = Mathf.MoveTowards(duck, duckTarget, 3f * Time.unscaledDeltaTime); // Glide to the paused or normal level
            float setting = GameSettings.MusicVolume * duck; // The player's music volume from Settings (0 to 1), lowered while the game is paused
            musicSource.volume = musicVolume * fade * setting; // Music loudness: base level, fade, and the player's setting
            ambienceSource.volume = ambienceVolume * fade * setting; // Wind-and-birds loudness: base level, fade, and the player's setting
        }
    }
}
