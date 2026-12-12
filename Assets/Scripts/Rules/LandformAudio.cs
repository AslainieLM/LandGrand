using System.Collections.Generic; // Gives Dictionary for the audio tables

namespace LandGrand.Rules // Plain C# rules with no Unity types
{ // Opens the block
    /// <summary>
    /// Which music and ambience files each landform and difficulty uses (D-066, D-079), and which script makes each file. File names have no extension.
    /// Every landform has its own row; Plateaus was added last (D-072).
    /// </summary>
    public static class LandformAudio // The audio table for levels
    { // Opens the block
        static readonly Dictionary<Episode, Dictionary<Difficulty, string>> Music = new Dictionary<Episode, Dictionary<Difficulty, string>> // One tune per landform and difficulty (D-079)
        { // Opens the block
            { Episode.Mountains, new Dictionary<Difficulty, string> // Mountains tunes
                { // Opens the block
                    { Difficulty.Easy, "bgm_mountains_easy" }, // "Fun in the wood" by Nia Mi
                    { Difficulty.Normal, "bgm_mountains_normal" }, // "To The Wind" by Bobjt
                    { Difficulty.Hard, "bgm_mountains_hard" }, // "Pirate Adventure" by Eldritch Grim
                } }, // Ends Mountains tunes
            { Episode.Hills, new Dictionary<Difficulty, string> // Hills tunes
                { // Opens the block
                    { Difficulty.Easy, "bgm_hills_easy" }, // "Fun Background" by Nia Mi
                    { Difficulty.Normal, "bgm_hills_normal" }, // "Loop Town" by Fupi
                    { Difficulty.Hard, "bgm_hills_hard" }, // "Bamboo Blitz" by Tsorthan Grove
                } }, // Ends Hills tunes
            { Episode.Plains, new Dictionary<Difficulty, string> // Plains tunes
                { // Opens the block
                    { Difficulty.Easy, "bgm_plains_easy" }, // "Recorder Jam" by Of Far Different Nature
                    { Difficulty.Normal, "bgm_plains_normal" }, // "Gone Fishin'" by memoraphile (You're Perfect Studio)
                    { Difficulty.Hard, "bgm_plains_hard" }, // "Medieval: Market Day" by RandomMind
                } }, // Ends Plains tunes
            { Episode.Plateaus, new Dictionary<Difficulty, string> // Plateaus tunes
                { // Opens the block
                    { Difficulty.Easy, "bgm_plateaus_easy" }, // "Desert Travel (Loop)" by DJ CrisP
                    { Difficulty.Normal, "bgm_plateaus_normal" }, // "Sunny City" by MintoDog
                    { Difficulty.Hard, "bgm_plateaus_hard" }, // "Joyful Jungle" by MintoDog
                } }, // Ends Plateaus tunes
        }; // Ends the music table

        static readonly Dictionary<Episode, Dictionary<Difficulty, string>> Ambience = new Dictionary<Episode, Dictionary<Difficulty, string>> // One ambience set per landform, by difficulty
        { // Opens the block
            { Episode.Mountains, new Dictionary<Difficulty, string> // Mountains ambience
                { // Opens the block
                    { Difficulty.Easy, "amb_breeze_easy" }, // Light breeze
                    { Difficulty.Normal, "amb_wind_normal" }, // Stronger wind
                    { Difficulty.Hard, "amb_wind_hard" }, // Near-storm wind
                } }, // Ends Mountains ambience
            { Episode.Hills, new Dictionary<Difficulty, string> // Hills ambience
                { // Opens the block
                    { Difficulty.Easy, "amb_stream_easy" }, // A stream
                    { Difficulty.Normal, "amb_stream_normal" }, // A stream
                    { Difficulty.Hard, "amb_rain_hard" }, // Rain
                } }, // Ends Hills ambience
            { Episode.Plains, new Dictionary<Difficulty, string> // Plains ambience
                { // Opens Plains ambience
                    { Difficulty.Easy, "amb_grass_easy" }, // Wind and crickets
                    { Difficulty.Normal, "amb_wetland_normal" }, // Frogs and water birds
                    { Difficulty.Hard, "amb_dry_hard" }, // Dry wind and far thunder
                } }, // Ends Plains ambience
            { Episode.Plateaus, new Dictionary<Difficulty, string> // Plateaus ambience (D-072)
                { // Opens Plateaus ambience
                    { Difficulty.Easy, "amb_highland_easy" }, // Dry wind and a hawk
                    { Difficulty.Normal, "amb_canyon_normal" }, // Canyon wind, an echoing hawk and a far waterfall
                    { Difficulty.Hard, "amb_highwind_hard" }, // Strong high wind with blowing sand
                } }, // Ends Plateaus ambience
        }; // Ends the ambience table

        public const string MusicScript = "make_game_music.py"; // The script that makes every tune (D-079)

        static readonly Dictionary<string, string> AmbienceScripts = new Dictionary<string, string> // The generator for each ambience file
        { // Opens the table
            { "amb_breeze_easy", "make_mountains_audio.py" }, // The Easy Mountains breeze
            { "amb_wind_normal", "make_normal_audio.py" }, // The Normal Mountains wind
            { "amb_wind_hard", "make_hard_audio.py" }, // The Hard Mountains wind
            { "amb_stream_easy", "make_hills_audio.py" }, // The Easy Hills stream
            { "amb_stream_normal", "make_hills_audio.py" }, // The Normal Hills stream
            { "amb_rain_hard", "make_hills_audio.py" }, // The Hard Hills rain
            { "amb_cave_drips", "make_hills_normal_audio.py" }, // The Callao Cave loop
            { "amb_wind_turbines", "make_hills_hard_audio.py" }, // The Pililla wind farm loop
            { "amb_city_hills", "make_hills_hard_audio.py" }, // The Seven Hills of Rome loop
            { "amb_grass_easy", "make_plains_audio.py" }, // Makes the grass loop
            { "amb_wetland_normal", "make_plains_audio.py" }, // Makes the wetland loop
            { "amb_dry_hard", "make_plains_audio.py" }, // Makes the dry wind loop
            { "amb_cold_plain", "make_plains_hard_audio.py" }, // Makes the West Siberian Plain cold wind (D-071)
            { "amb_highland_easy", "make_plateaus_audio.py" }, // Makes the Plateaus Easy loop (D-072)
            { "amb_canyon_normal", "make_plateaus_audio.py" }, // Makes the Plateaus Normal loop (D-072)
            { "amb_highwind_hard", "make_plateaus_audio.py" }, // Makes the Plateaus Hard loop (D-072)
        }; // Ends the ambience script table

        /// <summary>The level tune for this landform and difficulty (D-079).</summary>
        public static string MusicFor(Episode episode, Difficulty difficulty) => (Music.TryGetValue(episode, out var files) ? files : Music[Episode.Mountains])[difficulty]; // Landforms without their own tunes use the Mountains tunes

        /// <summary>The level ambience for this landform and difficulty.</summary>
        public static string AmbienceFor(Episode episode, Difficulty difficulty) => (Ambience.TryGetValue(episode, out var files) ? files : Ambience[Episode.Mountains])[difficulty]; // Landforms without their own sounds use the Mountains sounds

        public static string AmbienceFor(LevelData level) => level.Layout.AmbienceOverride ?? AmbienceFor(level.Episode, level.Difficulty); // Uses the level's own sound if it has one

        /// <summary>The script that makes this landform's ambience for this difficulty, for the missing-file message.</summary>
        public static string AmbienceScriptFor(Episode episode, Difficulty difficulty) => AmbienceScripts[AmbienceFor(episode, difficulty)]; // Finds the script for the chosen table entry

        public static string AmbienceScriptFor(LevelData level) => AmbienceScripts.TryGetValue(AmbienceFor(level), out var script) ? script : null; // Finds the script for the level's chosen loop if one is listed
    } // Ends the block
} // Ends the block
