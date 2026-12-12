using UnityEngine; // Gives access to PlayerPrefs and Mathf

namespace LandGrand
{
    /// <summary>
    /// Player preferences that every scene shares: music volume and sound-effects volume.
    /// Values are saved on this device with PlayerPrefs, so they stay after the game closes.
    /// </summary>
    public static class GameSettings
    {
        const string MusicKey = "LandGrand.MusicVolume"; // Save name for the music volume
        const string CompletionSeenKey = "LandGrand.CompletionSeen"; // Saves the ending flag on this device
        const string SfxKey = "LandGrand.SfxVolume"; // Save name for the sound-effects volume

        static float? music; // Music volume kept in memory, so it is read from the device only once
        static float? sfx; // Sound-effects volume kept in memory, so it is read from the device only once

        /// <summary>Music volume from 0 (silent) to 1 (full). Starts at full the first time.</summary>
        public static float MusicVolume // Read or change the music volume
        {
            get => music ??= PlayerPrefs.GetFloat(MusicKey, 1f); // Use the value in memory, or read the saved one (1 if none)
            set { music = Mathf.Clamp01(value); PlayerPrefs.SetFloat(MusicKey, music.Value); } // Keep it between 0 and 1 and remember it; Save() writes it to the device
        }

        /// <summary>Sound-effects volume from 0 (silent) to 1 (full). Starts at full the first time.</summary>
        public static float SfxVolume // Read or change the sound-effects volume
        {
            get => sfx ??= PlayerPrefs.GetFloat(SfxKey, 1f); // Use the value in memory, or read the saved one (1 if none)
            set { sfx = Mathf.Clamp01(value); PlayerPrefs.SetFloat(SfxKey, sfx.Value); } // Keep it between 0 and 1 and remember it; Save() writes it to the device
        }

        /// <summary>How loud gameplay effects are compared with menu sounds: half, so the level music is heard (D-085).</summary>
        public const float GameplaySfxMix = 0.5f; // Lowered at the user's request; menu clicks and chimes keep full loudness

        /// <summary>The sound-effects volume for effects inside a level: the player's setting times the gameplay mix (D-085).</summary>
        public static float GameplaySfxVolume => SfxVolume * GameplaySfxMix; // Used by every level effect

        public static bool CompletionSeen => PlayerPrefs.GetInt(CompletionSeenKey) != 0; // Reads whether this device opened the ending

        public static void MarkCompletionSeen() // Saves the one-time ending flag
        { // Opens the flag update
            if (CompletionSeen) return; // Later book visits keep the same value
            PlayerPrefs.SetInt(CompletionSeenKey, 1); // Remembers the first opening
            Save(); // Keeps the flag after the game closes
        } // Ends the flag update

        /// <summary>Writes the settings to the device now. Call it when the player closes the Settings panel.</summary>
        public static void Save() => PlayerPrefs.Save(); // Write every changed setting to the device's storage
    }
}
