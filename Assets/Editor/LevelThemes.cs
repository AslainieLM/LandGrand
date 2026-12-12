using System.Collections.Generic; // Gives access to Dictionary and List
using System.Linq; // Gives access to list helpers such as Any and Where
using LandGrand.Play; // Gives access to the level play scripts such as SummitSnow and EagleFlyOff
using LandGrand.Rules; // Gives access to LevelTheme, LevelData and Hazard
using UnityEngine; // Gives access to GameObject, Transform and Mathf
using M = global::MainMenuBuilder; // Short name for the Main Menu builder, whose UI helpers we reuse

/// <summary>
/// Everything that changes with the level theme, in one place (D-055): the ground, ledge and boulder pictures,
/// the goal at the end of the level, and the living props. A new theme is one new entry in Themes.
/// </summary>
public static partial class LevelBuilder // The theme half of the level builder
{
    /// <summary>The art of one level theme.</summary>
    sealed class ThemeArt // One theme's pictures and props
    {
        public string GroundTop; // Tile along the top edge of the ground
        public string Soil; // Tile for the rock or soil below the top edge
        public string Ledge; // Tile for the stone ledges
        public string BoulderEnding; // Added to "boulder_small" and "boulder_big", for example "_volcanic"
        public string GoalName; // Object name of the goal picture, for example "Cave"
        public string PlatformSprite; // Null uses the standard moving slab
        public int PlatformArtAbove; // Zero puts the top row on the solid top
        public string PlatformCable; // Null leaves the platform without a cable
        public string PlatformLandSound; // Null leaves the platform quiet
        public string PlatformLandSoundScript; // Names the script that makes the landing sound
        public string GoalSprite; // Sprite of the goal, for example "cave"
        public Vector2 GoalOffset; // Middle of the goal picture: pixels right of the goal line, and pixels up from the ground line
        public System.Action<LevelData, List<Hazard>, Transform, ExplorerMotor> Props; // Builds the living props; null when the theme has none
        public string Backdrop; // Folder of the six moving background layers, inside the level sprite folder; every theme names its own (D-049, D-063)
        public string BackdropScript; // Script that draws those layers
        public string ArtScript; // Script that draws the ground and goal for this theme
        public bool PauseBackdropDrift; // True when the backdrop uses the level clock
        public string RollerFrames; // Prefix of the four roll frames; null uses "log" (D-071)
        public string RollerWarnFrames; // Prefix of the two warning frames; null uses "log_warn"
        public string RollerArtScript; // Script that draws the roller frames; null uses the Hills Hard art script
        public string RollerSound; // File of the rolling loop; null uses "sfx_log_roll.wav"
        public string RollerSoundScript; // Script that makes the rolling loop; null uses the Hills Hard audio script
        public bool ClearPropHerdLoops; // Gives decoration extra space around a ground herd
        public string BatFrames; // Prefix of the bat or herd frames; null uses "bat"
        public int BatFrameCount; // Number of those frames; 0 uses 3
        public string BatArtScript; // Script that draws those frames; null uses the Hills Normal art script
        public string BatSound; // File of the touch sound; null uses "sfx_bat_flap.wav"
        public string BatSoundScript; // Script that makes the touch sound; null uses the Hills Normal audio script
        public float BatArtLift; // Pixels the picture sits above the rule's centre; the touch box does not move
        public bool BatArtFacesLeft; // True when the frames face left, so the flip is reversed
        public string IceTop; // Top tile of icy ground; null uses "ice_top"
        public string IceTopScript; // Script that draws that tile; null uses the Hard art script
        public string VentRim; // The vent rim picture, or null for vent
        public string VentRimScript; // Names the generator for vent rim picture
        public string VentSteamFrames; // The prefix of the vent puff frames, or null for Props/steam
        public string VentSteamFramesScript; // Names the generator for prefix of the vent puff frames
        public string VentWarnFrames; // The prefix of the vent warning frames, or null for Props/steam_warn
        public string VentWarnFramesScript; // Names the generator for prefix of the vent warning frames
        public string GustFrames; // The prefix of the gust streak frames, or null for Props/gust
        public string GustFramesScript; // Names the generator for prefix of the gust streak frames
        public string GustSound; // The gust sound file, or null for sfx_gust.wav
        public string GustSoundScript; // Names the generator for gust sound file
        public string SandTop; // The soft sand top tile, or null for soft_top
        public string SandTopScript; // Names the generator for soft sand top tile
        public string UsedRollerFrames => RollerFrames ?? DefaultRollerFrames; // Roll frames after the default
        public string UsedRollerWarnFrames => RollerWarnFrames ?? DefaultRollerWarnFrames; // Warning frames after the default
        public string UsedRollerSound => RollerSound ?? DefaultRollerSound; // Rolling loop after the default
        public string UsedBatFrames => BatFrames ?? DefaultBatFrames; // Bat frames after the default
        public int UsedBatFrameCount => BatFrameCount > 0 ? BatFrameCount : DefaultBatFrameCount; // Frame count after the default
        public string UsedBatSound => BatSound ?? DefaultBatSound; // Touch sound after the default
        public string UsedIceTop => IceTop ?? DefaultIceTop; // Ice tile after the default
        public string UsedVentRim => VentRim ?? "vent"; // Gives vent rim picture after the default
        public string UsedVentSteamFrames => VentSteamFrames ?? "Props/steam"; // Gives prefix of the vent puff frames after the default
        public string UsedVentWarnFrames => VentWarnFrames ?? "Props/steam_warn"; // Gives prefix of the vent warning frames after the default
        public string UsedGustFrames => GustFrames ?? "Props/gust"; // Gives prefix of the gust streak frames after the default
        public string UsedGustSound => GustSound ?? "sfx_gust.wav"; // Gives gust sound file after the default
        public string UsedSandTop => SandTop ?? "soft_top"; // Gives soft sand top tile after the default
    }

    const string DefaultRollerFrames = "log"; // The Hills Hard log frames
    const string DefaultRollerWarnFrames = "log_warn"; // The Hills Hard warning dust
    const string DefaultRollerSound = "sfx_log_roll.wav"; // The wooden rumble
    const string DefaultBatFrames = "bat"; // The Hills Normal bat
    const int DefaultBatFrameCount = 3; // Three wing poses
    const string DefaultBatSound = "sfx_bat_flap.wav"; // The soft wings
    const string DefaultIceTop = "ice_top"; // The Mountains Hard ice tile
    const string HillsHardAudioScript = "Tools/Audio/make_hills_hard_audio.py"; // Makes the log roll sound
    const string HillsNormalAudioScript = "Tools/Audio/make_hills_normal_audio.py"; // Makes the bat flap sound
    const string PlainsHardAudioScript = "Tools/Audio/make_plains_hard_audio.py"; // Makes the hay and hoof sounds (D-071)
    const string PlainsHardBackdropScript = "Tools/Art/make_plains_hard_backdrops.py"; // Draws the Plains Hard backdrops (D-071)

    /// <summary>The themes made before Plains Hard that set any roller, bat or ice field. Old themes must keep today's art, so this list stays empty (D-071).</summary>
    internal static List<LevelTheme> OldThemesWithNewArt() => Themes.Where(t => t.Key < LevelTheme.Prairie).Where(t => // Checks every older theme
        t.Value.RollerFrames != null || t.Value.RollerWarnFrames != null || t.Value.RollerArtScript != null || t.Value.RollerSound != null || t.Value.RollerSoundScript != null // Roller fields stay empty
        || t.Value.BatFrames != null || t.Value.BatFrameCount != 0 || t.Value.BatArtScript != null || t.Value.BatSound != null || t.Value.BatSoundScript != null || t.Value.BatArtLift != 0f || t.Value.BatArtFacesLeft // Bat fields stay empty
        || t.Value.IceTop != null || t.Value.IceTopScript != null).Select(t => t.Key).ToList(); // Ice fields stay empty

    /// <summary>The roller, bat and ice picture names one theme uses after the defaults are applied.</summary>
    internal static string[] ObjectArtNames(LevelTheme theme) // Lists the names in a fixed order for checks
    { // Opens the lookup
        var art = ArtFor(theme); // Finds the theme entry
        return new[] { art.UsedRollerFrames, art.UsedRollerWarnFrames, art.UsedRollerSound, // Roller art and sound
            art.UsedBatFrames, art.UsedBatFrameCount.ToString(), art.UsedBatSound, art.BatArtLift.ToString(), art.BatArtFacesLeft.ToString(), // Bat art and sound
            art.UsedIceTop }; // Ice tile
    } // Ends the lookup

    internal static string[] VentGustAndSandArtNames(LevelTheme theme) // Gives the current art names for the builder tests
    { // Opens the lookup
        var art = ArtFor(theme); // Reads this theme's art
        return new[] { art.UsedVentRim, art.UsedVentSteamFrames, art.UsedVentWarnFrames, art.UsedGustFrames, art.UsedGustSound, art.UsedSandTop }; // Uses the same defaults as the builders
    } // Ends the lookup

    internal static string ThemeGoalName(LevelTheme theme) => ArtFor(theme).GoalName; // Gives the object name tested against the authored goal

    internal static (int Above, string Cable) PlatformArtSettings(LevelTheme theme) // Reads the platform art settings for a theme
    { // Opens the lookup
        var art = ArtFor(theme); // Finds the theme entry
        return (art.PlatformArtAbove, art.PlatformCable); // Returns the standing row offset and optional cable
    } // Ends the lookup

    const string HillsHardBackdropScript = "Tools/Art/make_hills_hard_backdrops.py"; // Draws the Hills Hard backdrops
    const string PlainsEasyBackdropScript = "Tools/Art/make_plains_easy_backdrops.py"; // Draws the Plains Easy backdrops

    const string PlainsNormalBackdropScript = "Tools/Art/make_plains_normal_backdrops.py"; // Draws the Plains Normal backdrops
    const string PlateausNormalBackdropScript = "Tools/Art/make_plateaus_normal_backdrops.py"; // Draws the five Plateaus Normal backdrops
    const string PlateausNormalAudioScript = "Tools/Audio/make_plateaus_normal_audio.py"; // Makes the cable car and llama sounds
    const string PlateausEasyBackdropScript = "Tools/Art/make_plateaus_easy_backdrops.py"; // Draws the Plateaus Easy backdrops (D-072)

    static readonly Dictionary<LevelTheme, ThemeArt> Themes = new Dictionary<LevelTheme, ThemeArt> // Every theme's art
    {
        [LevelTheme.Meadow] = new ThemeArt // Mountain Trail (Easy 1)
        {
            GroundTop = "grass_top", Soil = "soil", Ledge = "ledge", BoulderEnding = "", // Green grass over brown soil
            GoalName = "Cave", GoalSprite = "cave", GoalOffset = new Vector2(20f, 28f), // Cave entrance; its 56-pixel height sits on the ground and its opening is at the goal
            Props = null, // No living props
            Backdrop = "Backdrop/Mountains/", BackdropScript = "Tools/Art/make_mountains_backdrop.py", // The alpine Mountains background (D-049)
        },
        [LevelTheme.Volcanic] = new ThemeArt // Volcano Trail (Easy 2)
        {
            GroundTop = "volcanic_top", Soil = "volcanic_soil", Ledge = "ledge_volcanic", BoulderEnding = "_volcanic", // Dark lava rock
            GoalName = "Arch", GoalSprite = "arch", GoalOffset = new Vector2(12f, 28f), // Lava-rock arch; its 56-pixel height sits on the ground and its open middle starts at the goal
            Props = VolcanicProps, // Lava cracks and fumarole wisps
            Backdrop = "Backdrop/Volcanic/", BackdropScript = "Tools/Art/make_normal_backdrops.py", // Its own background, drawn for its mountain (D-063)
        },
        [LevelTheme.FoldedRock] = new ThemeArt // Folded Peaks (Easy 3)
        {
            GroundTop = "fold_top", Soil = "fold_soil", Ledge = "ledge_fold", BoulderEnding = "_fold", // Grey folded rock
            GoalName = "Cairn", GoalSprite = "cairn", GoalOffset = new Vector2(24f, 22f), // Summit stone pile; its 44-pixel height sits on the ground, just past the goal
            Props = FoldedProps, // Summit snow and the eagle
            Backdrop = "Backdrop/FoldedRock/", BackdropScript = "Tools/Art/make_normal_backdrops.py", // Its own background, drawn for its mountain (D-063)
        },
        [LevelTheme.PineForest] = new ThemeArt // Normal trail art
        { // Opens the theme
            GroundTop = "pine_top", Soil = "pine_soil", Ledge = "ledge_pine", BoulderEnding = "_pine", // Theme ground and stone
            GoalName = "Ranger Hut", GoalSprite = "hut", GoalOffset = new Vector2(0f, 24f), // Grounded goal picture
            Props = PineProps, // Theme decoration
            Backdrop = "Backdrop/PineForest/", BackdropScript = "Tools/Art/make_normal_backdrops.py", // Its own background, drawn for its mountain (D-063)
        }, // Ends the theme
        [LevelTheme.AshGorge] = new ThemeArt // Normal trail art
        { // Opens the theme
            GroundTop = "ash_top", Soil = "ash_soil", Ledge = "ledge_ash", BoulderEnding = "_ash", // Theme ground and stone
            GoalName = "Stone Bridge", GoalSprite = "bridge", GoalOffset = new Vector2(36f, 22f), // Grounded goal picture
            Props = null, // Theme decoration
            Backdrop = "Backdrop/AshGorge/", BackdropScript = "Tools/Art/make_normal_backdrops.py", // Its own background, drawn for its mountain (D-063)
        }, // Ends the theme
        [LevelTheme.MossyForest] = new ThemeArt // Normal trail art
        { // Opens the theme
            GroundTop = "moss_top", Soil = "moss_soil", Ledge = "ledge_moss", BoulderEnding = "_moss", // Theme ground and stone
            GoalName = "Trail Sign", GoalSprite = "trail_sign", GoalOffset = new Vector2(16f, 20f), // Grounded goal picture
            Props = MossProps, // Theme decoration
            Backdrop = "Backdrop/MossyForest/", BackdropScript = "Tools/Art/make_normal_backdrops.py", // Its own background, drawn for its mountain (D-063)
        }, // Ends the theme
        [LevelTheme.SnowPeak] = new ThemeArt // Normal trail art
        { // Opens the theme
            GroundTop = "snow_top", Soil = "snow_soil", Ledge = "ledge_snow", BoulderEnding = "_snow", // Theme ground and stone
            GoalName = "Summit Flags", GoalSprite = "summit_flags", GoalOffset = new Vector2(28f, 28f), // Grounded goal picture
            Props = SnowProps, // Theme decoration
            Backdrop = "Backdrop/SnowPeak/", BackdropScript = "Tools/Art/make_normal_backdrops.py", // Its own background, drawn for its mountain (D-063)
        }, // Ends the theme
        [LevelTheme.LavaSlope] = new ThemeArt // Watch Station trail art
        { // Opens the theme
            GroundTop = "lava_top", Soil = "lava_soil", Ledge = "ledge_lava", BoulderEnding = "_lava", // Ground and stone pictures
            GoalName = "Watch Station", GoalSprite = "watch_station", GoalOffset = new Vector2(24f, 24f), // Goal rests on the ground
            Props = LavaSlopeProps, // Decorations for this theme
            Backdrop = "Backdrop/LavaSlope/", BackdropScript = "Tools/Art/make_hard_backdrops.py", // This trail's six background layers
        }, // Ends the theme
        [LevelTheme.StormRidge] = new ThemeArt // Lookout Tower trail art
        { // Opens the theme
            GroundTop = "storm_top", Soil = "storm_soil", Ledge = "ledge_storm", BoulderEnding = "_storm", // Ground and stone pictures
            GoalName = "Lookout Tower", GoalSprite = "lookout_tower", GoalOffset = new Vector2(20f, 32f), // Goal rests on the ground
            Props = StormRidgeProps, // Decorations for this theme
            Backdrop = "Backdrop/StormRidge/", BackdropScript = "Tools/Art/make_hard_backdrops.py", // This trail's six background layers
        }, // Ends the theme
        [LevelTheme.EagleForest] = new ThemeArt // Eagle Nest trail art
        { // Opens the theme
            GroundTop = "eagle_top", Soil = "eagle_soil", Ledge = "ledge_eagle", BoulderEnding = "_eagle", // Ground and stone pictures
            GoalName = "Eagle Nest", GoalSprite = "eagle_nest", GoalOffset = new Vector2(28f, 28f), // Goal rests on the ground
            Props = EagleForestProps, // Decorations for this theme
            Backdrop = "Backdrop/EagleForest/", BackdropScript = "Tools/Art/make_hard_backdrops.py", // This trail's six background layers
        }, // Ends the theme
        [LevelTheme.BonsaiForest] = new ThemeArt // Sanctuary Sign trail art
        { // Opens the theme
            GroundTop = "bonsai_top", Soil = "bonsai_soil", Ledge = "ledge_bonsai", BoulderEnding = "_bonsai", // Ground and stone pictures
            GoalName = "Sanctuary Sign", GoalSprite = "sanctuary_sign", GoalOffset = new Vector2(20f, 20f), // Goal rests on the ground
            Props = BonsaiForestProps, // Decorations for this theme
            Backdrop = "Backdrop/BonsaiForest/", BackdropScript = "Tools/Art/make_hard_backdrops.py", // This trail's six background layers
        }, // Ends the theme
        [LevelTheme.GlacierHorn] = new ThemeArt // Alpine Hut trail art
        { // Opens the theme
            GroundTop = "glacier_top", Soil = "glacier_soil", Ledge = "ledge_glacier", BoulderEnding = "_glacier", // Ground and stone pictures
            GoalName = "Alpine Hut", GoalSprite = "alpine_hut", GoalOffset = new Vector2(28f, 24f), // Goal rests on the ground
            Props = GlacierHornProps, // Decorations for this theme
            Backdrop = "Backdrop/GlacierHorn/", BackdropScript = "Tools/Art/make_hard_backdrops.py", // This trail's six background layers
        }, // Ends the theme
        [LevelTheme.EquatorSummit] = new ThemeArt // Summit Board trail art
        { // Opens the theme
            GroundTop = "equator_top", Soil = "equator_soil", Ledge = "ledge_equator", BoulderEnding = "_equator", // Ground and stone pictures
            GoalName = "Summit Board", GoalSprite = "summit_board", GoalOffset = new Vector2(24f, 20f), // Goal rests on the ground
            Props = EquatorSummitProps, // Decorations for this theme
            Backdrop = "Backdrop/EquatorSummit/", BackdropScript = "Tools/Art/make_hard_backdrops.py", // This trail's six background layers
        }, // Ends the theme
        [LevelTheme.SeaPeak] = new ThemeArt // Telescope Dome trail art
        { // Opens the theme
            GroundTop = "sea_top", Soil = "sea_soil", Ledge = "ledge_sea", BoulderEnding = "_sea", // Ground and stone pictures
            GoalName = "Telescope Dome", GoalSprite = "telescope_dome", GoalOffset = new Vector2(28f, 24f), // Goal rests on the ground
            Props = SeaPeakProps, // Decorations for this theme
            Backdrop = "Backdrop/SeaPeak/", BackdropScript = "Tools/Art/make_hard_backdrops.py", // This trail's six background layers
        }, // Ends the theme
        [LevelTheme.ChocolateHills] = new ThemeArt // Hills Easy 1 art
        { // Opens the theme
            GroundTop = "choc_top", Soil = "choc_soil", Ledge = "ledge_choc", BoulderEnding = "_choc", // Ground and stone pictures
            GoalName = "Viewing Deck", GoalSprite = "viewing_deck", GoalOffset = new Vector2(24f, 24f), // Goal rests on the ground
            Props = ChocolateHillsProps, // Palm trees and cogon grass
            Backdrop = "Backdrop/ChocolateHills/", BackdropScript = "Tools/Art/make_hills_easy_backdrops.py", // Its own six background layers (D-063)
        }, // Ends the theme
        [LevelTheme.RollingPasture] = new ThemeArt // Hills Easy 2 art
        { // Opens the theme
            GroundTop = "pasture_top", Soil = "pasture_soil", Ledge = "ledge_pasture", BoulderEnding = "_pasture", // Ground and stone pictures
            GoalName = "Stone House", GoalSprite = "stone_house", GoalOffset = new Vector2(8f, 24f), // Goal rests on the ground
            Props = RollingPastureProps, // Goats, cows and stone fences
            Backdrop = "Backdrop/RollingPasture/", BackdropScript = "Tools/Art/make_hills_easy_backdrops.py", // Its own six background layers (D-063)
        }, // Ends the theme
        [LevelTheme.SandDunes] = new ThemeArt // Hills Easy 3 art
        { // Opens the theme
            GroundTop = "dune_top", Soil = "dune_soil", Ledge = "ledge_dune", BoulderEnding = "_dune", // Ground and stone pictures
            GoalName = "Dune Marker", GoalSprite = "dune_marker", GoalOffset = new Vector2(8f, 24f), // Goal rests on the ground
            Props = SandDunesProps, // Beach grass
            Backdrop = "Backdrop/SandDunes/", BackdropScript = "Tools/Art/make_hills_easy_backdrops.py", // Its own six background layers (D-063)
        }, // Ends the theme
        [LevelTheme.IslandHills] = new ThemeArt // Boat Dock trail art
        { // Opens the theme
            GroundTop = "island_top", Soil = "island_soil", Ledge = "ledge_island", BoulderEnding = "_island", // Theme ground and stone
            GoalName = "Boat Dock", GoalSprite = "boat_dock", GoalOffset = new Vector2(24f, 24f), // Goal sits at the authored offset
            Props = IslandHillsProps, // This theme's living props
            ArtScript = PixelSceneKit.HillsNormalArtScript, // Names the sprite generator
            Backdrop = "Backdrop/IslandHills/", BackdropScript = "Tools/Art/make_hills_normal_backdrops.py", // The theme's six backdrop layers
            PauseBackdropDrift = true, // The new theme's drift waits with the level clock
        }, // Ends the theme
        [LevelTheme.LimestoneCave] = new ThemeArt // Cave Mouth trail art
        { // Opens the theme
            GroundTop = "cave_top", Soil = "cave_soil", Ledge = "ledge_cave", BoulderEnding = "_cave", // Theme ground and stone
            GoalName = "Cave Mouth", GoalSprite = "cave_mouth", GoalOffset = new Vector2(24f, 24f), // Goal sits at the authored offset
            Props = LimestoneCaveProps, // This theme's living props
            ArtScript = PixelSceneKit.HillsNormalArtScript, // Names the sprite generator
            Backdrop = "Backdrop/LimestoneCave/", BackdropScript = "Tools/Art/make_hills_normal_backdrops.py", // The theme's six backdrop layers
            PauseBackdropDrift = true, // The new theme's drift waits with the level clock
        }, // Ends the theme
        [LevelTheme.RiverGorge] = new ThemeArt // Falls Landing trail art
        { // Opens the theme
            GroundTop = "gorge_top", Soil = "gorge_soil", Ledge = "ledge_gorge", BoulderEnding = "_gorge", // Theme ground and stone
            GoalName = "Falls Landing", GoalSprite = "falls_landing", GoalOffset = new Vector2(24f, 24f), // Goal sits at the authored offset
            Props = RiverGorgeProps, // This theme's living props
            ArtScript = PixelSceneKit.HillsNormalArtScript, // Names the sprite generator
            Backdrop = "Backdrop/RiverGorge/", BackdropScript = "Tools/Art/make_hills_normal_backdrops.py", // The theme's six backdrop layers
            PauseBackdropDrift = true, // The new theme's drift waits with the level clock
        }, // Ends the theme
        [LevelTheme.RiceTerraces] = new ThemeArt // Ifugao House trail art
        { // Opens the theme
            GroundTop = "terrace_top", Soil = "terrace_soil", Ledge = "ledge_terrace", BoulderEnding = "_terrace", // Theme ground and stone
            GoalName = "Ifugao House", GoalSprite = "ifugao_house", GoalOffset = new Vector2(24f, 28f), // Goal sits at the authored offset
            Props = RiceTerracesProps, // This theme's living props
            ArtScript = PixelSceneKit.HillsNormalArtScript, // Names the sprite generator
            Backdrop = "Backdrop/RiceTerraces/", BackdropScript = "Tools/Art/make_hills_normal_backdrops.py", // The theme's six backdrop layers
            PauseBackdropDrift = true, // The new theme's drift waits with the level clock
        }, // Ends the theme
        [LevelTheme.FairyChimneys] = new ThemeArt // Balloon Field trail art
        { // Opens the theme
            GroundTop = "chimney_top", Soil = "chimney_soil", Ledge = "ledge_chimney", BoulderEnding = "_chimney", // Theme ground and stone
            GoalName = "Balloon Field", GoalSprite = "balloon_field", GoalOffset = new Vector2(24f, 24f), // Goal sits at the authored offset
            Props = FairyChimneysProps, // This theme's living props
            ArtScript = PixelSceneKit.HillsNormalArtScript, // Names the sprite generator
            Backdrop = "Backdrop/FairyChimneys/", BackdropScript = "Tools/Art/make_hills_normal_backdrops.py", // The theme's six backdrop layers
            PauseBackdropDrift = true, // The new theme's drift waits with the level clock
        }, // Ends the theme
        [LevelTheme.TarsierForest] = TrailTheme(LevelTheme.TarsierForest, "tarsier", "Tarsier Lookout", "tarsier_lookout", 24f, PixelSceneKit.HillsHardArtScript, HillsHardBackdropScript, TarsierForestProps), // Uses the Tarsier Lookout art
        [LevelTheme.RainySlope] = TrailTheme(LevelTheme.RainySlope, "slope", "Barangay Hall", "barangay_hall", 24f, PixelSceneKit.HillsHardArtScript, HillsHardBackdropScript, RainySlopeProps), // Uses the Barangay Hall art
        [LevelTheme.KarstRidge] = TrailTheme(LevelTheme.KarstRidge, "karst", "Spider-Web Bridge", "web_bridge", 24f, PixelSceneKit.HillsHardArtScript, HillsHardBackdropScript, KarstRidgeProps), // Uses the Spider-Web Bridge art
        [LevelTheme.WindHills] = TrailTheme(LevelTheme.WindHills, "wind", "Turbine Base", "turbine_base", 32f, PixelSceneKit.HillsHardArtScript, HillsHardBackdropScript, WindHillsProps), // Uses the Turbine Base art
        [LevelTheme.DrumlinBay] = TrailTheme(LevelTheme.DrumlinBay, "drumlin", "Stone Pier", "stone_pier", 24f, PixelSceneKit.HillsHardArtScript, HillsHardBackdropScript, DrumlinBayProps), // Uses the Stone Pier art
        [LevelTheme.CityHills] = TrailTheme(LevelTheme.CityHills, "city", "Temple Ruins", "temple_ruins", 24f, PixelSceneKit.HillsHardArtScript, HillsHardBackdropScript, CityHillsProps), // Uses the Temple Ruins art
        [LevelTheme.KarstTowers] = TrailTheme(LevelTheme.KarstTowers, "tower", "Raft Dock", "raft_dock", 24f, PixelSceneKit.HillsHardArtScript, HillsHardBackdropScript, KarstTowersProps), // Uses the Raft Dock art
        [LevelTheme.RicePlain] = TrailTheme(LevelTheme.RicePlain, "rice", "Rice Granary", "rice_granary", 24f, PixelSceneKit.PlainsEasyArtScript, PlainsEasyBackdropScript, RicePlainProps), // Central Luzon Plain
        [LevelTheme.SaltBeds] = TrailTheme(LevelTheme.SaltBeds, "salt", "Salt Hut", "salt_hut", 24f, PixelSceneKit.PlainsEasyArtScript, PlainsEasyBackdropScript, SaltBedsProps), // Pangasinan Salt Beds
        [LevelTheme.RiverPlain] = TrailTheme(LevelTheme.RiverPlain, "river", "Farm Shed", "farm_shed", 22f, PixelSceneKit.PlainsEasyArtScript, PlainsEasyBackdropScript, RiverPlainProps), // Lowers the shed by the two clear rows at its base
        [LevelTheme.CandabaWetland] = TrailTheme(LevelTheme.CandabaWetland, "candaba", "Bird Hide", "bird_hide", 23f, PixelSceneKit.PlainsNormalArtScript, PlainsNormalBackdropScript, CandabaProps), // Lowers the bird hide by one clear row at its base
        [LevelTheme.LaharPlain] = TrailTheme(LevelTheme.LaharPlain, "lahar", "Lahar Marker", "lahar_marker", 24f, PixelSceneKit.PlainsNormalArtScript, PlainsNormalBackdropScript, LaharProps, goalX: 8f), // Pinatubo Lahar Plain
        [LevelTheme.RiverDelta] = TrailTheme(LevelTheme.RiverDelta, "delta", "Fish Pen Hut", "fish_pen_hut", 24f, PixelSceneKit.PlainsNormalArtScript, PlainsNormalBackdropScript, DeltaProps), // Agno River Delta
        [LevelTheme.FloatingVillage] = TrailTheme(LevelTheme.FloatingVillage, "agusan", "Floating House", "floating_house", 24f, PixelSceneKit.PlainsNormalArtScript, PlainsNormalBackdropScript, MarshProps), // Agusan Marsh
        [LevelTheme.FloatingMarket] = TrailTheme(LevelTheme.FloatingMarket, "mekong", "Market Pier", "market_pier", 24f, PixelSceneKit.PlainsNormalArtScript, PlainsNormalBackdropScript, MarketProps, platformSprite: "market_boat", platformLandSound: "sfx_boat_bump.wav", platformLandSoundScript: "Tools/Audio/make_plains_normal_audio.py"), // Mekong Delta
        [LevelTheme.Prairie] = PlainsHardTheme(LevelTheme.Prairie, "prairie", "Hay Barn", "hay_barn", PrairieProps, hay: true), // Great Plains (D-071)
        [LevelTheme.Savanna] = PlainsHardTheme(LevelTheme.Savanna, "savanna", "Kopje", "kopje", SavannaProps, herd: "wildebeest"), // Serengeti
        [LevelTheme.Pampas] = PlainsHardTheme(LevelTheme.Pampas, "pampas", "Estancia Gate", "estancia_gate", PampasProps, hay: true, herd: "cattle"), // Pampas
        [LevelTheme.FrozenPlain] = PlainsHardTheme(LevelTheme.FrozenPlain, "siberia", "Winter Hut", "winter_hut", FrozenPlainProps, frost: true), // West Siberian Plain
        [LevelTheme.LimestonePlain] = PlainsHardTheme(LevelTheme.LimestonePlain, "nullarbor", "Cave Entrance", "nullarbor_cave", LimestonePlainProps), // Nullarbor Plain; its bats stay bats
        [LevelTheme.GangesPlain] = PlainsHardTheme(LevelTheme.GangesPlain, "ganges", "Stilt House", "stilt_house", GangesPlainProps), // Indo-Gangetic Plain
        [LevelTheme.Steppe] = PlainsHardTheme(LevelTheme.Steppe, "steppe", "Ger", "ger", SteppeProps, hay: true, herd: "horse", frost: true), // Mongolian Steppe
        [LevelTheme.PineapplePlateau] = TrailTheme(LevelTheme.PineapplePlateau, "pineapple", "Farm Lookout", "farm_lookout", 24f, PixelSceneKit.PlateausEasyArtScript, PlateausEasyBackdropScript, PineapplePlateauProps), // Bukidnon Plateau (D-072)
        [LevelTheme.LakePlateau] = TrailTheme(LevelTheme.LakePlateau, "lake", "Torogan", "torogan", 24f, PixelSceneKit.PlateausEasyArtScript, PlateausEasyBackdropScript, LakePlateauProps), // Lake Lanao
        [LevelTheme.FallsEdge] = TrailTheme(LevelTheme.FallsEdge, "falls", "Falls Viewing Deck", "falls_deck", 24f, PixelSceneKit.PlateausEasyArtScript, PlateausEasyBackdropScript, FallsEdgeProps), // Maria Cristina Falls
        [LevelTheme.TableTop] = TableTopArt(), // Table Mountain (D-073)
        [LevelTheme.MesaValley] = PlateausNormalTheme(LevelTheme.MesaValley, "mesa", "Trading Post", "trading_post", MesaValleyProps), // Monument Valley
        [LevelTheme.CanyonRim] = PlateausNormalTheme(LevelTheme.CanyonRim, "canyon", "Canyon Lookout", "canyon_lookout", CanyonRimProps), // Grand Canyon
        [LevelTheme.TepuiTop] = PlateausNormalTheme(LevelTheme.TepuiTop, "tepui", "Explorer Camp", "explorer_camp", TepuiTopProps), // Mount Roraima
        [LevelTheme.SaltFlat] = SaltFlatArt(), // Salar de Uyuni
        [LevelTheme.DeccanTraps] = DeccanTrapsArt(), // Deccan Plateau
        [LevelTheme.SimienHighlands] = SimienHighlandsArt(), // Ethiopian Highlands
        [LevelTheme.SandstoneArches] = SandstoneArchesArt(), // Tassili n'Ajjer
        [LevelTheme.CliffDwellings] = PlateausHardTheme(LevelTheme.CliffDwellings, "mesaverde", "Cliff Palace Ladder", "cliff_palace_ladder", CliffDwellingsProps, "sandstone_slab"), // Mesa Verde
        [LevelTheme.IcePlateau] = IcePlateauArt(), // Antarctic Plateau
        [LevelTheme.LoessTerraces] = LoessTerracesArt(), // Loess Plateau
        [LevelTheme.RoofOfWorld] = RoofOfWorldArt(), // Tibetan Plateau
    };

    static ThemeArt ArtFor(LevelTheme theme) // The art of a theme, or a clear error when the theme has no entry yet
    {
        if (Themes.TryGetValue(theme, out var art)) // Found it
        {
            if (string.IsNullOrEmpty(art.Backdrop)) throw new KeyNotFoundException($"Level theme {theme} has no background. Give it its own Backdrop folder in Assets/Editor/LevelThemes.cs (D-063)."); // Every theme, in every landform, gets its own background
            return art; // Ready to build
        }
        throw new KeyNotFoundException($"Level theme {theme} has no art yet. Add it to Themes in Assets/Editor/LevelThemes.cs."); // Say what to do
    }

    static Sprite ThemeSprite(ThemeArt theme, string name) => PixelSceneKit.Sprite(SpriteFolder, name, theme.ArtScript ?? ArtScript); // Loads this theme's picture with its generator

    static void BuildGoal(LevelData level, ThemeArt art, Transform parent) // The end of the level: the theme's goal picture, with the goal flag
    {
        float goalX = level.Goal.X; // The goal from the level data
        var goal = M.Renderer(art.GoalName, ThemeSprite(art, art.GoalSprite), 4, parent); // The cave, arch or stone pile
        goal.transform.position = LevelGeometry.ToWorld(goalX + art.GoalOffset.x, art.GoalOffset.y); // Placed at the goal
        var goalFlag = M.Renderer("Goal Flag", S("flag"), 6, parent); // Flag before the goal
        goalFlag.transform.position = LevelGeometry.ToWorld(goalX - 28f, 14f); // Just before the goal; its 28-pixel height sits on the ground
    }

    static void BuildProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Living props: decoration only, no effect on play (D-055)
    {
        ArtFor(level.Layout.Theme).Props?.Invoke(level, pits, parent, explorer); // Only themes with props build any
    }

    static void VolcanicProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Volcano Trail: glowing cracks in the rock and faint fumaroles behind the trail
    {
        var layout = level.Layout; // Width and vents
        var crackFrames = Enumerable.Range(0, 4).Select(i => S($"Props/lava_crack_{i:00}")).ToArray(); // Glow cycle
        var wispFrames = Enumerable.Range(0, 4).Select(i => S($"Props/wisp_{i:00}")).ToArray(); // Faint wisp cycle
        int n = 0; // Counts the props, so neighbours glow out of step
        for (float x = 180f; x < layout.Width - 120f; x += 340f) // A crack about every 340 pixels
        {
            if (OverPit(pits, x, 12f)) continue; // Never over a pit
            var crack = M.Renderer("Lava Crack", crackFrames[0], 6, parent); // In front of the rock
            crack.transform.position = LevelGeometry.ToWorld(x, -22f - (n % 3) * 9f); // At different depths in the rock face
            Loop(crack.gameObject, crackFrames, 3f + (n % 3) * 0.7f); // Slow glow, each a little different
            n++; // Next prop
        }
        for (float x = 420f; x < layout.Width - 200f; x += 760f) // A wisp about every 760 pixels
        {
            if (OverPit(pits, x, 8f) || layout.Vents.Any(v => Mathf.Abs(v.CenterX - x) < 60f)) continue; // Not over a pit, and well away from the real vents
            var wisp = M.Renderer("Fumarole Wisp", wispFrames[0], 4, parent); // Behind boulders and the explorer
            wisp.transform.position = LevelGeometry.ToWorld(x, 12f); // Its 24-pixel height starts at the ground line
            Loop(wisp.gameObject, wispFrames, 5f + (n % 2)); // Gentle rising
            n++; // Next prop
        }
    }

    static void FoldedProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Folded Peaks: snow near the summit and an eagle that flies off
    {
        var layout = level.Layout; // Width and boulders
        var snow = new GameObject("Summit Snow").AddComponent<SummitSnow>(); // Drifting flakes
        snow.transform.SetParent(parent, false); // Keep it under the level
        snow.flakeSprites = new[] { S("Props/snow_00"), S("Props/snow_01") }; // Small and big flakes
        snow.fromX = layout.Width - 1500f; // The last stretch before the summit
        snow.toX = layout.Width; // Up to the end
        var bigBoulders = layout.Boulders.Where(b => b.Size == BoulderSize.Big && b.X < level.Goal.X).OrderByDescending(b => b.X).ToList(); // Big boulders before the summit, nearest the summit first
        if (bigBoulders.Count == 0) return; // No boulder for the eagle to sit on
        var perch = bigBoulders[0]; // The last big boulder before the summit
        var eagle = new GameObject("Eagle").AddComponent<EagleFlyOff>(); // The startled eagle
        eagle.transform.SetParent(parent, false); // Keep it under the level
        eagle.body = M.Renderer("Art", S("Props/eagle_00"), 8, eagle.transform); // Its picture, in front of the boulder
        eagle.transform.position = LevelGeometry.ToWorld(perch.X + 24f, 36f + 8f); // Standing on top of the 36-pixel boulder
        eagle.perched = S("Props/eagle_00"); // Sitting
        eagle.flapFrames = Enumerable.Range(1, 3).Select(i => S($"Props/eagle_{i:00}")).ToArray(); // Flying
        eagle.explorer = explorer; // Who startles it
    }

    static void PineProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Trees and very light frost
    { // Starts the pine decoration
        for (float x = 180f; x < level.Layout.Width - 120f; x += 260f) // Spaces the trees along the trail
        { // Opens the tree placement
            if (OverPit(pits, x, 12f) || level.Layout.Ledges.Any(l => x + 12f > l.X && x - 12f < l.X + l.Width) || level.Layout.CrumbleLedges.Any(l => x + 12f > l.X && x - 12f < l.X + CrumbleLedge.Width)) continue; // Keeps trees off pits and ledges
            var tree = M.Renderer("Pine Tree", S("Props/pine_tree"), 3, parent); // Behind the playable stone
            tree.transform.position = LevelGeometry.ToWorld(x, 24f); // Roots on ground
        } // Ends tree placement
        FullTrailSnow(level, parent, 36); // Sparse frost across the whole trail
    } // Ends the pine decoration
    static void MossProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Ferns and vent sulfur
    { // Starts the moss decoration
        for (float x = 90f; x < level.Layout.Width - 80f; x += 180f) // Spaces the ferns
        { // Opens fern placement
            if (OverPit(pits, x, 8f)) continue; // Keeps ferns on ground
            var fern = M.Renderer("Fern", S("Props/fern"), 7, parent); // In front of the ground
            fern.transform.position = LevelGeometry.ToWorld(x, 6f); // Roots on ground
        } // Ends fern placement
        foreach (var vent in level.Layout.Vents) // Decorates every vent in this theme
            foreach (float side in new[] { -1f, 1f }) // Both sides of the rim
            { // Opens sulfur placement
                var crust = M.Renderer("Sulfur Crust", S("Props/sulfur_crust"), 7, parent); // Yellow crust near the vent
                crust.transform.position = LevelGeometry.ToWorld(vent.CenterX + side * 24f, 3f); // Rests beside the rim
            } // Ends sulfur placement
    } // Ends the moss decoration
    static void SnowProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) => FullTrailSnow(level, parent, 192); // Snow across the whole peak
    static void FullTrailSnow(LevelData level, Transform parent, int count, bool useLevelClock = false) // Reuses the existing snow view
    { // Starts the snow setup
        var snow = new GameObject("Trail Snow").AddComponent<SummitSnow>(); // Owns the drifting flakes
        snow.transform.SetParent(parent, false); // Keeps it with the level
        snow.flakeSprites = new[] { S("Props/snow_00"), S("Props/snow_01") }; // Existing snow pictures
        snow.fromX = 0f; snow.toX = level.Layout.Width; // Covers the whole trail
        snow.count = count; // Uses sparse frost or fuller snow
        snow.useLevelClock = useLevelClock; // New Hard snow waits when play pauses
    } // Ends the snow setup

    static void LavaSlopeProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Adds the theme's decoration
    { // Starts the prop setup
        GroundProps(level, parent, "burnt_tree", 210f, 390f); // Scorched trees off the trail objects
    } // Ends the prop setup

    static void StormRidgeProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Adds the theme's decoration
    { // Starts the prop setup
        GroundProps(level, parent, "bent_tree", 220f, 350f); // Trees lean into the rain
        var rain = new GameObject("Ridge Rain").AddComponent<RidgeRain>(); // A light foreground shower
        rain.frames = Enumerable.Range(0, 2).Select(i => HardSprite($"Props/rain_{i:00}")).ToArray(); // Both rain pictures
        rain.cameraTransform = Camera.main.transform; // The streaks follow the camera
        rain.streaks = Enumerable.Range(0, 18).Select(i => M.Renderer("Rain Streak", rain.frames[0], 22, rain.transform)).ToArray(); // Draws rain in front
        foreach (var streak in rain.streaks) streak.color = new Color(1f, 1f, 1f, 0.42f); // The explorer shows through the rain
    } // Ends the prop setup

    static void EagleForestProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Adds the theme's decoration
    { // Starts the prop setup
        GroundProps(level, parent, "tall_tree", 240f, 360f); // Tall forest canopy
        GroundProps(level, parent, "orchid", 135f, 245f); // Flowers at the forest floor
        var eagle = new GameObject("Forest Eagle").AddComponent<ForestEagle>(); // A passing bird above the trail
        eagle.cameraTransform = Camera.main.transform; // Crosses the view from time to time
        eagle.frames = Enumerable.Range(1, 3).Select(i => S($"Props/eagle_{i:00}")).ToArray(); // Reuses the flying frames
        eagle.art = M.Renderer("Art", null, 8, eagle.transform); // The eagle stays behind the explorer
        eagle.art.flipX = true; // Faces left as it flies
    } // Ends the prop setup

    static void BonsaiForestProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Adds the theme's decoration
    { // Starts the prop setup
        GroundProps(level, parent, "bonsai_tree", 210f, 310f); // Small old trees
        GroundProps(level, parent, "pitcher_plant", 135f, 220f); // Pitcher plants on the forest floor
    } // Ends the prop setup

    static void GlacierHornProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Adds the theme's decoration
    { // Starts the prop setup
        GroundProps(level, parent, "edelweiss", 200f, 235f); // Small mountain flowers
        FullTrailSnow(level, parent, 192, useLevelClock: true); // Reuses the peak snow and pauses it with the level
    } // Ends the prop setup

    static void EquatorSummitProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Adds the theme's decoration
    { // Starts the prop setup
        GroundProps(level, parent, "groundsel", 230f, 370f); // Tall groundsels along the climb
    } // Ends the prop setup

    static void SeaPeakProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Adds the theme's decoration
    { // Starts the prop setup
        GroundProps(level, parent, "silversword", 200f, 290f); // Silverswords on the slope
    } // Ends the prop setup

    static void ChocolateHillsProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Palm trees and cogon grass on the hills
    { // Starts the prop setup
        HillsGroundProps(level, parent, "palm_tree", 200f, 420f, 20f, 3); // Palm trees about every 420 pixels, behind the ground
        HillsGroundProps(level, parent, "cogon_tuft", 90f, 150f, 4f, 7); // Cogon grass tufts about every 150 pixels, in front
    } // Ends the prop setup

    static void RollingPastureProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Goats, cows and stone fences on the pasture
    { // Starts the prop setup
        HillsGroundProps(level, parent, "stone_fence", 260f, 520f, 5f, 3); // Stone fences about every 520 pixels, behind the ground
        var goatFrames = new[] { S("Props/goat_00"), S("Props/goat_01") }; // Two goat pictures for the swap
        float[] goatX = { 600f, 1700f, 3950f }; // Where the three goats stand
        float[] goatSeconds = { 1.5f, 2f, 2.5f }; // How long each goat keeps one picture; each goat is a little different
        for (int i = 0; i < goatX.Length; i++) HillsAnimal(level, parent, "Goat", goatFrames, goatX[i], 6f, goatSeconds[i]); // Places each goat, if its spot passes the fit check
        var cowFrames = new[] { S("Props/cow_00"), S("Props/cow_01") }; // Two cow pictures for the swap
        float[] cowX = { 1100f, 2550f, 4550f }; // Where the three cows stand
        float[] cowSeconds = { 2f, 1.8f, 2.4f }; // How long each cow keeps one picture; each cow is a little different
        for (int i = 0; i < cowX.Length; i++) HillsAnimal(level, parent, "Cow", cowFrames, cowX[i], 8f, cowSeconds[i]); // Places each cow, if its spot passes the fit check
    } // Ends the prop setup

    static void SandDunesProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Beach grass on the dunes
    { // Starts the prop setup
        HillsGroundProps(level, parent, "beach_grass", 120f, 200f, 6f, 7); // Beach grass about every 200 pixels, in front
    } // Ends the prop setup

    static void IslandHillsProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Adds coastal trees and sea birds
    { // Opens the island decor
        HillsNormalGroundProps(level, parent, "mangrove", HillsNormalPropFrames("mangrove", 1), 150f, 380f, 10f, 3); // Mangroves grow by the coastal path
        var birds = HillsNormalPropFrames("seabird", 2); // Uses both bird poses
        PlaceHillsNormalProp(level, parent, "Seabird", birds, 700f, 70f, 4, 1.2f); // The first passing bird
        PlaceHillsNormalProp(level, parent, "Seabird", birds, 2585f, 70f, 4, 1.6f); // Moves left of the pickup at 2600
        PlaceHillsNormalProp(level, parent, "Seabird", birds, 5200f, 70f, 4, 2f); // The last passing bird
    } // Ends the island decor

    static void LimestoneCaveProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Adds dark cave shapes and the bat sign
    { // Opens the cave decor
        HillsNormalGroundProps(level, parent, "stalagmite", HillsNormalPropFrames("stalagmite", 1), 120f, 300f, 10f, 3); // Stalagmites along the path
        PlaceHillsNormalProp(level, parent, "Bat Sign", HillsNormalPropFrames("bat_sign", 1), 200f, 10f, 3); // Shows the hush symbol near the start
        PlaceHillsNormalProp(level, parent, "Chapel Glow", HillsNormalPropFrames("chapel_glow", 2), 3600f, 30f, 2, 1.5f); // Lights the chapel in the middle of the cave
    } // Ends the cave decor

    static void RiverGorgeProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Adds ferns and falls spray
    { // Opens the river decor
        var fern = PixelSceneKit.Sprite(SpriteFolder, "Props/fern", "Tools/Art/make_normal_art.py"); // Reuses the existing fern at the specified path
        HillsNormalGroundProps(level, parent, "fern", new[] { fern }, 90f, 220f, 6f, 7); // Ferns sit in front of the trail
        PlaceHillsNormalProp(level, parent, "Falls Mist", HillsNormalPropFrames("falls_mist", 2), level.Goal.X - 60f, 20f, 3, 0.3f); // Flutters beside the falls landing
    } // Ends the river decor

    static void RiceTerracesProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Adds rice, carvings and a farmer
    { // Opens the terrace decor
        HillsNormalGroundProps(level, parent, "rice_stalk", HillsNormalPropFrames("rice_stalk", 2), 60f, 120f, 6f, 7, 1.2f); // Bends the rice stalks next to the trail
        var bulul = HillsNormalPropFrames("bulul", 1); // Shares the carved figure picture
        PlaceHillsNormalProp(level, parent, "Bulul", bulul, 1493f, 10f, 3); // Fits just before the rock at 1500
        PlaceHillsNormalProp(level, parent, "Bulul", bulul, 4781f, 10f, 3); // Fits just before the flag at 4800
        PlaceHillsNormalProp(level, parent, "Farmer", HillsNormalPropFrames("farmer", 2), 2600f, 10f, 3, 2f); // The farmer tends the rice
    } // Ends the terrace decor

    static void FairyChimneysProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Adds houses, shrubs and balloons in the sky
    { // Opens the chimney decor
        HillsNormalGroundProps(level, parent, "dry_shrub", HillsNormalPropFrames("dry_shrub", 1), 110f, 260f, 4f, 7); // Keeps dry shrubs clear of trail objects
        var houses = HillsNormalPropFrames("cone_house", 1); // Shares the stone house picture
        PlaceHillsNormalProp(level, parent, "Cone House", houses, 883f, 24f, 2); // Fits left of the practice basket at 900
        PlaceHillsNormalProp(level, parent, "Cone House", houses, 5633f, 24f, 2); // Fits right of the secret ledge
        var balloons = HillsNormalPropFrames("far_balloon", 2); // Shares the distant balloon frames
        PlaceHillsNormalProp(level, parent, "Far Balloon", balloons, 1800f, 120f, 1, 0.75f); // The first distant balloon
        PlaceHillsNormalProp(level, parent, "Far Balloon", balloons, 4137f, 120f, 1, 0.75f); // Fits left of the basket, pit and bridge
        PlaceHillsNormalProp(level, parent, "Far Balloon", balloons, 6493f, 120f, 1, 0.75f); // Fits left of the spikes at 6500
    } // Ends the chimney decor

    static void RicePlainProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Adds rice and animals to the plain
    { // Opens the rice decorations
        RepeatTrailProp(level, parent, "rice_tuft", PixelSceneKit.PlainsEasyArtScript, 90f, 140f, 5f, 7); // Rice along the trail
        PlaceTrailAnimals(level, parent, "carabao", new[] { 700f, 2200f, 4000f }, 8f); // Grazing carabao
        PlaceTrailAnimals(level, parent, "egret", new[] { 1100f, 2600f, 3500f }, 5f); // White birds
    } // Ends the rice decorations

    static void SaltBedsProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Adds mounds, palms and birds to the salt beds
    { // Opens the salt decorations
        RepeatTrailProp(level, parent, "salt_mound", PixelSceneKit.PlainsEasyArtScript, 240f, 360f, 4f, 3); // Mounds of salt
        RepeatTrailProp(level, parent, "palm_tree", HillsArtScript, 450f, 600f, 20f, 3); // Reuses the palms from Hills Easy
        PlaceTrailAnimals(level, parent, "egret", new[] { 1300f, 3900f }, 5f); // Coastal birds
    } // Ends the salt decorations

    static void RiverPlainProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Adds corn and carabao to the river plain
    { // Opens the river decorations
        RepeatTrailProp(level, parent, "corn_stalk", PixelSceneKit.PlainsEasyArtScript, 140f, 120f, 14f, 3, 2, // Places the two corn poses along the trail
            index => 1f / (1.2f + index % 3 * 0.3f)); // Corn sways at 1.2, 1.5 or 1.8 frames per second
        PlaceTrailAnimals(level, parent, "carabao", new[] { 1000f, 4250f }, 8f); // Grazing carabao
    } // Ends the river decorations

    static void PineapplePlateauProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Adds pineapples and hawks to the Bukidnon farm (D-072)
    { // Opens the farm decorations
        RepeatTrailProp(level, parent, "pineapple_plant", PixelSceneKit.PlateausEasyArtScript, 80f, 100f, 6f, 7); // A pineapple about every 100 px
        PlateauHawks(level, parent, new[] { 900f, 2600f, 4100f }); // Three hawks high in the sky
    } // Ends the farm decorations

    static void LakePlateauProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Adds reeds and hawks to the Lake Lanao shore
    { // Opens the lake decorations
        RepeatTrailProp(level, parent, "lake_reed", PixelSceneKit.PlateausEasyArtScript, 120f, 160f, 8f, 7, 2, PlateauSway); // A swaying reed about every 160 px
        PlateauHawks(level, parent, new[] { 1300f, 3900f }); // Two hawks high in the sky
    } // Ends the lake decorations

    static void FallsEdgeProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Adds ferns, falls mist and hawks at Maria Cristina Falls
    { // Opens the falls decorations
        RepeatTrailProp(level, parent, "fern", PixelSceneKit.PlateausEasyArtScript, 100f, 140f, 6f, 7, 2, PlateauSway); // A swaying fern about every 140 px; the fit check keeps 8 px from each column
        var spray = TrailPropFrames("falls_spray", 2, PixelSceneKit.PlateausEasyArtScript); // Loads both mist poses once
        PlaceHillsNormalProp(level, parent, "Falls Spray", spray, 5100f, 12f, 3, 0.5f); // Mist at 2 frames per second, at its exact spot near the deck
        PlaceHillsNormalProp(level, parent, "Falls Spray", spray, 5180f, 12f, 3, 0.5f); // A second mist at its exact spot, past the row's goal margin
        PlateauHawks(level, parent, new[] { 1800f, 3900f }); // Two hawks high in the sky
    } // Ends the falls decorations

    static float PlateauSway(int index) => 1f / (1.2f + index % 3 * 0.3f); // Sways at 1.2, 1.5 or 1.8 frames per second, like the corn

    static void PlateauHawks(LevelData level, Transform parent, float[] targets) // Places the hawks high in the sky, swapping frames every 0.4 s
        => PlaceTrailProps(level, parent, "hawk", PixelSceneKit.PlateausEasyArtScript, targets, 150f, 2, 2, 0.4f); // Centre y 150, behind the trail at order 2

    static void TableTopProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Places swaying brush and rock hyraxes
    { // Opens the props
        RepeatTrailProp(level, parent, "fynbos", PixelSceneKit.PlateausNormalArtScript, 100f, 120f, 6f, 7, 2, PlateauSway); // Sways at 1.2 to 1.8 frames per second
        PlaceTrailAnimals(level, parent, "dassie", new[] { 1700f, 4600f, 6500f }, 4f, PixelSceneKit.PlateausNormalArtScript); // Gives each hyrax a different swap time
    } // Ends the props

    static void MesaValleyProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Places desert shrubs and ravens
    { // Opens the props
        RepeatTrailProp(level, parent, "sagebrush", PixelSceneKit.PlateausNormalArtScript, 140f, 180f, 5f, 7); // Spaces the shrubs along the ground
        PlaceTrailProps(level, parent, "raven", PixelSceneKit.PlateausNormalArtScript, new[] { 1500f, 4000f }, 150f, 2, 2, 0.4f); // Gives each raven two wing poses
    } // Ends the props

    static void CanyonRimProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Places pines and ravens
    { // Opens the props
        RepeatTrailProp(level, parent, "pinyon_pine", PixelSceneKit.PlateausNormalArtScript, 300f, 400f, 12f, 3, clearFullZones: true); // Keeps each pine out of the river currents
        PlaceTrailProps(level, parent, "raven", PixelSceneKit.PlateausNormalArtScript, new[] { 2000f, 5200f }, 150f, 2, 2, 0.4f, clearFullZones: true); // Keeps the distant ravens clear of water and pits
    } // Ends the props

    static void TepuiTopProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Places pitcher plants and mist
    { // Opens the props
        RepeatTrailProp(level, parent, "pitcher_plant_tepui", PixelSceneKit.PlateausNormalArtScript, 150f, 200f, 6f, 7); // Keeps the plants clear of the trail objects
        PlaceTrailProps(level, parent, "tepui_mist", PixelSceneKit.PlateausNormalArtScript, new[] { 1500f, 3500f, 6000f }, 14f, 3, 2, 0.5f); // Swaps mist frames twice per second
    } // Ends the props

    static void SaltFlatProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Places salt heaps and flamingos
    { // Opens the props
        RepeatTrailProp(level, parent, "salt_cone", PixelSceneKit.PlateausNormalArtScript, 200f, 300f, 4f, 3); // The fit check keeps heaps off the salt crust
        PlaceTrailAnimals(level, parent, "flamingo", new[] { 2500f, 4400f, 6200f }, 8f, PixelSceneKit.PlateausNormalArtScript); // The fit check also keeps flamingos off the salt crust
    } // Ends the props

    static void PlaceTrailAnimals(LevelData level, Transform parent, string name, float[] targets, float y, string artScript = PixelSceneKit.PlainsEasyArtScript, bool clearFullZones = false, int order = 4) // Places the two-frame animals near the authored spots
    { // Opens the animal group
        var frames = TrailPropFrames(name, 2, artScript); // Loads both poses once
        for (int i = 0; i < targets.Length; i++) // Places each animal
            FindAndPlaceTrailProp(level, parent, name, frames, targets[i], y, order, 1.5f + i * 0.5f, clearFullZones: clearFullZones); // Varies swaps from 1.5 to 2.5 seconds; the layer order defaults to 4
    } // Ends the animal group

    static ThemeArt TrailTheme(LevelTheme theme, string tile, string goalName, string goalSprite, float goalY, string artScript, string backdropScript, System.Action<LevelData, List<Hazard>, Transform, ExplorerMotor> props, float goalX = 24f, string platformSprite = null, string platformLandSound = null, string platformLandSoundScript = null) // Reads the ground, goal and backdrop for a trail
        => new ThemeArt // Gives this theme its own artwork
        { // Opens the theme
            GroundTop = tile + "_top", Soil = tile + "_soil", Ledge = "ledge_" + tile, BoulderEnding = "_" + tile, // Builds the supplied tile names
            GoalName = goalName, GoalSprite = goalSprite, GoalOffset = new Vector2(goalX, goalY), // Places the authored goal sprite
            PlatformSprite = platformSprite, // Uses the theme's platform picture
            PlatformLandSound = platformLandSound, // Uses the theme's landing sound
            PlatformLandSoundScript = platformLandSoundScript, // Names the script that makes the sound
            Props = props, // Builds this theme's decoration
            ArtScript = artScript, // Names the ground and prop generator
            Backdrop = $"Backdrop/{theme}/", BackdropScript = backdropScript, // Names the backdrop folder and generator
            PauseBackdropDrift = true, // Holds moving art when the level clock stops
        }; // Ends the theme

    static ThemeArt PlateausNormalTheme(LevelTheme theme, string tile, string goalName, string goalSprite, System.Action<LevelData, List<Hazard>, Transform, ExplorerMotor> props) // Uses the shared Plateaus Normal art scripts
        => TrailTheme(theme, tile, goalName, goalSprite, 24f, PixelSceneKit.PlateausNormalArtScript, PlateausNormalBackdropScript, props); // Places each goal at the same ground offset

    static ThemeArt TableTopArt() // Sets the cable car art and sound
    { // Opens the theme
        var art = PlateausNormalTheme(LevelTheme.TableTop, "tabletop", "Cable Station", "cable_station", TableTopProps); // Loads the Table Mountain theme
        art.PlatformSprite = "cable_car"; // Draws a car on the shared moving platform
        art.PlatformArtAbove = 24; // Puts the cabin roof at the standing top
        art.PlatformCable = "cable_line"; // Draws the cable behind the car
        art.PlatformLandSound = "sfx_cable_car.wav"; // Plays a clunk when the explorer lands
        art.PlatformLandSoundScript = PlateausNormalAudioScript; // Names the script for the clunk
        return art; // Gives the builder the finished theme
    } // Ends the theme

    static ThemeArt SaltFlatArt() // Sets the salt crust and llama art
    { // Opens the theme
        var art = PlateausNormalTheme(LevelTheme.SaltFlat, "saltflat", "Salt Hotel", "salt_hotel", SaltFlatProps); // Loads the salt flat theme
        art.BatFrames = "llama"; art.BatFrameCount = 3; art.BatArtScript = PixelSceneKit.PlateausNormalArtScript; // Draws the herd with three poses
        art.BatSound = "sfx_llama.wav"; art.BatSoundScript = PlateausNormalAudioScript; // Uses the llama hum on contact
        art.BatArtLift = 2f; art.BatArtFacesLeft = false; // Lifts the right-facing art above the rule's centre
        art.IceTop = "salt_crust_top"; art.IceTopScript = PixelSceneKit.PlateausNormalArtScript; // Draws salt crust over the shared ice rule
        return art; // Gives the builder the finished theme
    } // Ends the theme

    static ThemeArt PlainsHardTheme(LevelTheme theme, string tile, string goalName, string goalSprite, System.Action<LevelData, List<Hazard>, Transform, ExplorerMotor> props, bool hay = false, string herd = null, bool frost = false) // A Plains Hard theme with its optional hay, herd and frost art (D-071)
    { // Opens the theme
        var art = TrailTheme(theme, tile, goalName, goalSprite, 24f, PixelSceneKit.PlainsHardArtScript, PlainsHardBackdropScript, props); // Ground, goal, props and backdrop
        if (hay) // The theme draws its rollers as hay bales
        { // Opens the hay art
            art.RollerFrames = "hay"; art.RollerWarnFrames = "hay_warn"; art.RollerArtScript = PixelSceneKit.PlainsHardArtScript; // Hay frames and their script
            art.RollerSound = "sfx_hay_roll.wav"; art.RollerSoundScript = PlainsHardAudioScript; // Soft rustle and its script
        } // Ends the hay art
        if (herd != null) // The theme draws its bats as a grazing herd
        { // Opens the herd art
            art.BatFrames = herd; art.BatFrameCount = 3; art.BatArtScript = PixelSceneKit.PlainsHardArtScript; // Three walk frames and their script
            art.BatSound = "sfx_herd_hooves.wav"; art.BatSoundScript = PlainsHardAudioScript; // Soft hooves and their script
            art.BatArtLift = 2f; art.BatArtFacesLeft = true; // Feet on the ground line; the frames face left
        } // Ends the herd art
        if (frost) { art.IceTop = "frost_top"; art.IceTopScript = PixelSceneKit.PlainsHardArtScript; } // Frozen ground tile and its script
        return art; // Ready to build
    } // Ends the theme

    static void TarsierForestProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Adds vines and blinking tarsiers
    { // Opens the forest decor
        RepeatTrailProp(level, parent, "vine", PixelSceneKit.HillsHardArtScript, 140f, 260f, 12f, 3); // Hangs vines along the trail
        PlaceTrailProps(level, parent, "tarsier", PixelSceneKit.HillsHardArtScript, new[] { 900f, 4300f, 7700f }, 20f, 4, 2, 2.5f); // Places three tarsiers
    } // Ends the forest decor

    static void RainySlopeProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Adds the slope's warning signs
    { // Opens the slope decor
        PlaceTrailProps(level, parent, "warning_sign", PixelSceneKit.HillsHardArtScript, new[] { 600f, 3400f, 6600f }, 10f, 3); // Shows warning signs along the route
        PlaceTrailProps(level, parent, "cracked_ground", PixelSceneKit.HillsHardArtScript, new[] { 1200f, 5200f }, 2f, 6); // Shows cracks above the ground
        PlaceTrailProps(level, parent, "tilted_post", PixelSceneKit.HillsHardArtScript, new[] { 2200f, 7400f }, 10f, 3); // Shows posts leaning from the slope
    } // Ends the slope decor

    static void KarstRidgeProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Adds rock points and rope rails
    { // Opens the ridge decor
        RepeatTrailProp(level, parent, "karst_spike", PixelSceneKit.HillsHardArtScript, 160f, 340f, 8f, 3); // Spreads small limestone points
        PlaceTrailProps(level, parent, "rope_rail", PixelSceneKit.HillsHardArtScript, new[] { 2600f, 5900f }, 6f, 3); // Shows rope rails beside the trail
    } // Ends the ridge decor

    static void WindHillsProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Adds far turbines and moving grass
    { // Opens the windy decor
        PlaceTrailProps(level, parent, "turbine_far", PixelSceneKit.HillsHardArtScript, new[] { 1000f, 3900f, 7200f }, 40f, 1, 2, 0.5f); // Turns three distant turbines
        RepeatTrailProp(level, parent, "wind_grass", PixelSceneKit.HillsHardArtScript, 80f, 180f, 5f, 7, 2); // Bends grass along the trail
    } // Ends the windy decor

    static void DrumlinBayProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Adds stone walls and sheep
    { // Opens the bay decor
        RepeatTrailProp(level, parent, "stone_wall", PixelSceneKit.HillsHardArtScript, 300f, 600f, 5f, 3); // Spreads low walls beside the trail
        PlaceTrailProps(level, parent, "sheep", PixelSceneKit.HillsHardArtScript, new[] { 1800f, 4400f, 8100f }, 6f, 4, 2); // Places three sheep
    } // Ends the bay decor

    static void CityHillsProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Adds cypresses and broken columns
    { // Opens the city decor
        RepeatTrailProp(level, parent, "cypress", PixelSceneKit.HillsHardArtScript, 220f, 500f, 16f, 3); // Spreads tall trees along the trail
        PlaceTrailProps(level, parent, "column_broken", PixelSceneKit.HillsHardArtScript, new[] { 2900f, 6900f }, 12f, 3); // Places two pieces of old columns
    } // Ends the city decor

    static void KarstTowersProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Adds bamboo rafts and cormorants
    { // Opens the river decor
        PlaceTrailProps(level, parent, "bamboo_raft_far", PixelSceneKit.HillsHardArtScript, new[] { 1300f, 6000f }, 30f, 1); // Places two rafts in the distance
        PlaceTrailProps(level, parent, "cormorant", PixelSceneKit.HillsHardArtScript, new[] { 2300f, 5000f, 8400f }, 10f, 4, 2); // Places three birds beside the trail
    } // Ends the river decor

    // Plains Normal clears the full sand and current strips. Earlier trails keep their prop spots.
    static void RepeatTrailProp(LevelData level, Transform parent, string name, string artScript, float first, float spacing, float y, int order, int count = 1, System.Func<int, float> secondsPerFrameAt = null, bool clearFullZones = false) // Fits a row of still or moving props
    { // Opens the row
        var frames = TrailPropFrames(name, count, artScript); // Loads each picture once
        var placed = new List<float>(); // Remembers the props already placed in this row
        float end = level.Goal.X - 90f; // Leaves the same clear space at the goal as Normal
        for (float target = first; target < end; target += spacing) // Starts from each planned interval
        { // Opens the placement
            float secondsPerFrame = secondsPerFrameAt?.Invoke(placed.Count) ?? 1f; // Uses the row's frame time or the one-second default
            float x = FindAndPlaceTrailProp(level, parent, name, frames, target, y, order, secondsPerFrame, candidate => placed.All(previous => Mathf.Abs(candidate - previous) >= spacing / 2f), clearFullZones); // Keeps half the planned spacing between props
            placed.Add(x); // Keeps neighbors apart
        } // Ends the placement
    } // Ends the row

    static void PlaceTrailProps(LevelData level, Transform parent, string name, string artScript, float[] targets, float y, int order, int count = 1, float seconds = 1f, bool clearFullZones = false) // Places props at their listed landmarks
    { // Opens the group
        var frames = TrailPropFrames(name, count, artScript); // Loads each picture once
        foreach (float target in targets) FindAndPlaceTrailProp(level, parent, name, frames, target, y, order, seconds, clearFullZones: clearFullZones); // Finds the nearest clear spot to each landmark
    } // Ends the group

    static Sprite[] TrailPropFrames(string name, int count, string artScript) // Loads the still picture or its numbered frames
        => Enumerable.Range(0, count).Select(i => PixelSceneKit.Sprite(SpriteFolder, count == 1 ? $"Props/{name}" : $"Props/{name}_{i:00}", artScript)).ToArray(); // Names the prop generator in missing-file messages

    static float FindAndPlaceTrailProp(LevelData level, Transform parent, string name, Sprite[] frames, float target, float y, int order, float seconds, System.Func<float, bool> spacingFits = null, bool clearFullZones = false) // Finds and draws a safe decoration
    { // Opens the prop build
        float halfWidth = frames.Max(frame => frame.rect.width) / 2f; // Fits the widest pose
        float? x = NearestTrailPropSpot(level, target, halfWidth, halfWidth, level.Goal.X - 90f, level.Layout.Width, spacingFits, clearFullZones); // Searches the safe trail for the nearest fit
        if (!x.HasValue) throw new System.InvalidOperationException($"{level.SceneName}: {name} near x {target} has no fitting spot."); // Reports any prop that could not fit
        if (Mathf.Abs(x.Value - target) > 64f) Debug.Log($"{level.SceneName}: moved {name} from x {target} to {x.Value} ({Mathf.Abs(x.Value - target)} px)."); // Reports moves beyond the spec's limit
        PlaceHillsNormalProp(level, parent, name, frames, x.Value, y, order, seconds); // Reuses the existing decoration renderer and level clock
        return x.Value; // Gives the row the chosen location
    } // Ends the prop build

    static Sprite[] HillsNormalPropFrames(string name, int count) // Loads the prop's still picture or frames
    { // Opens the picture lookup
        if (count == 1) return new[] { HillsNormalSprite("Props/" + name) }; // Reads a single still picture
        return Enumerable.Range(0, count).Select(i => HillsNormalSprite($"Props/{name}_{i:00}")).ToArray(); // Reads every animation frame
    } // Ends the picture lookup

    static void HillsNormalGroundProps(LevelData level, Transform parent, string name, Sprite[] frames, float start, float spacing, float y, int order, float seconds = 1f) // Spreads a prop along the trail near the authored spacing
    { // Opens the recurring placement
        float halfWidth = frames[0].rect.width / 2f; // Checks the full prop width
        float last = start - spacing; // Leaves space for the first prop
        float end = level.Goal.X - 90f; // Keeps the approach to the goal clear
        for (float target = start; target < end; target += spacing) // Starts each placement around the intended interval
        { // Opens a placement
            float min = Mathf.Max(start, last + spacing / 2f); // Gives each decoration room
            float? x = NearestTrailPropSpot(level, target, halfWidth, min, end, spacing / 2f); // Finds an open spot near this interval
            if (!x.HasValue) // This stretch is too crowded to place the prop
            { // Opens the fit warning
                Debug.LogWarning($"{level.SceneName}: {name} near x {target} refused by the fit check."); // Reports the prop that could not be placed
                continue; // Tries the next interval
            } // Ends the fit warning
            PlaceHillsNormalProp(level, parent, name, frames, x.Value, y, order, seconds); // Uses the checked spot
            last = x.Value; // Leaves space after this one
        } // Ends a placement
    } // Ends recurring placement

    static float? NearestTrailPropSpot(LevelData level, float target, float halfWidth, float min, float max, float reach, System.Func<float, bool> spacingFits = null, bool clearFullZones = false) // Finds the closest usable whole pixel in this stretch
    { // Opens the search
        bool Fits(float x) => x >= min && x < max && TrailPropFits(level, x, halfWidth, clearFullZones) && (spacingFits?.Invoke(x) ?? true); // Keeps both spacing and trail clearance
        if (Fits(target)) return target; // The planned interval is already clear
        for (int step = 1; step <= reach; step++) // Looks one more pixel out on each side
        { // Opens the step
            if (Fits(target - step)) return target - step; // Takes the nearest open spot on the left
            if (Fits(target + step)) return target + step; // Takes the nearest open spot on the right
        } // Ends the step
        return null; // Finds no clear place in this stretch
    } // Ends the search

    static void PlaceHillsNormalProp(LevelData level, Transform parent, string name, Sprite[] frames, float x, float y, int order, float seconds = 1f) // Builds one safe decoration
    { // Opens the prop build
        if (!TrailPropFits(level, x, frames[0].rect.width / 2f)) // Checks the full picture before placing it
        { // Opens the fit warning
            Debug.LogWarning($"{level.SceneName}: {name} at x {x} refused by the fit check."); // Leaves the trail clear and reports the conflict
            return; // Does not place an overlapping prop
        } // Ends the fit warning
        var view = M.Renderer(name, frames[0], order, parent); // Draws the prop with its authored layer order
        view.transform.position = LevelGeometry.ToWorld(x, y); // Keeps its middle at the given spot
        if (frames.Length == 1) return; // A still prop needs no animation component
        var animation = view.gameObject.AddComponent<LevelPropAnimation>(); // Gives it an animation that pauses with the game
        animation.frames = frames; // Connects the pose pictures
        animation.secondsPerFrame = seconds; // Uses this prop's frame time
    } // Ends the prop build

    static void HillsGroundProps(LevelData level, Transform parent, string name, float start, float spacing, float centreY, int order) // Places one kind of Hills decoration along the trail
    { // Starts the placement
        var sprite = S("Props/" + name); // Loads the prop picture
        float halfWidth = sprite.rect.width / 2f; // Half the picture width, so the whole picture is checked
        for (float x = start; x < level.Goal.X - 90f; x += spacing) // Spaces the props out until the goal
        { // Tests one place
            if (!TrailPropFits(level, x, halfWidth)) continue; // Skips any place over a gap, ledge or boulder
            var prop = M.Renderer(name, sprite, order, parent); // Draws the decoration
            prop.transform.position = LevelGeometry.ToWorld(x, centreY); // Puts its middle at the given height
        } // Moves to the next place
    } // Ends the placement

    static void HillsAnimal(LevelData level, Transform parent, string name, Sprite[] frames, float x, float centreY, float seconds) // One animal that swaps its two pictures on a timer
    { // Starts the animal
        float halfWidth = frames[0].rect.width / 2f; // Half the picture width, so the whole animal is checked
        if (!TrailPropFits(level, x, halfWidth)) { Debug.LogWarning($"{name} at x {x} is refused by the fit check and is not placed"); return; } // Report the refused spot and do not move the animal
        var animal = M.Renderer(name, frames[0], 4, parent); // Draws it behind the explorer
        animal.transform.position = LevelGeometry.ToWorld(x, centreY); // Puts its middle at the given spot
        Loop(animal.gameObject, frames, 1f / seconds); // Swaps the frames every given number of seconds
    } // Ends the animal

    static bool TrailPropFits(LevelData level, float x, float halfWidth, bool clearFullZones = false) // Keeps props clear of terrain and trail objects
    { // Opens the block
        bool Overlaps(float left, float right) => x + halfWidth >= left && x - halfWidth <= right; // One overlap test for both ledges and sand
        var layout = level.Layout; // The placed objects
        return PropFits(level, x, halfWidth) // Pits, pickups, flags, boulders and the rest
            && !layout.Ledges.Any(l => Overlaps(l.X, l.X + l.Width)) // No prop under a ledge
            && !layout.SandZones.Any(s => Overlaps(s.X, s.X + (clearFullZones ? s.Width : Mathf.Min(16f, s.Width)))) // Respects the trail cover needed for soft sand
            && (!ArtFor(layout.Theme).ClearPropHerdLoops || !layout.Bats.Any(b => Overlaps(b.Center.X - b.RadiusX - Bat.Width / 2f, b.Center.X + b.RadiusX + Bat.Width / 2f))) // Keeps the full herd loop and its touch margin clear
            && !layout.Pools.Any(p => Overlaps(p.X, p.X + p.Width)) // Keeps safe water clear as well as water pits
            && !layout.MudZones.Any(m => Overlaps(m.X, m.X + m.Width)) // Leaves the whole mud stretch visible
            && !layout.Logs.Any(l => Overlaps(Mathf.Min(l.Spawn, l.End) - 8f, Mathf.Max(l.Spawn, l.End) + 8f)) // Keeps the log route and its edges clear
            && !layout.Currents.Any(c => Overlaps(c.X, c.X + (clearFullZones ? c.Width : Mathf.Min(16f, c.Width)))) // Respects the trail cover needed for the current
            && !layout.StrawPiles.Any(p => Overlaps(p.X - 8f, p.X + StrawPile.Width + 8f)) // Leaves eight pixels around each straw pile
            && !layout.Updrafts.Any(u => Overlaps(u.X - 8f, u.X + Updraft.Width + 8f)); // Leaves eight pixels around each updraft column (D-072)
    } // Ends the block

    static void GroundProps(LevelData level, Transform parent, string name, float start, float spacing) // Places one kind of ground decoration
    { // Starts the placement
        var sprite = HardSprite("Props/" + name); // Loads the theme prop
        float halfWidth = sprite.rect.width / 2f; // Keeps the whole prop out of the path
        for (float x = start; x < level.Goal.X - 90f; x += spacing) // Spaces props out until the goal
        { // Tests one place
            if (!PropFits(level, x, halfWidth)) continue; // Leaves game objects easy to see
            var prop = M.Renderer(name, sprite, 4, parent); // Draws decoration behind objects
            prop.transform.position = LevelGeometry.ToWorld(x, sprite.rect.height / 2f); // Sets its base at ground level
        } // Moves to the next place
    } // Ends the placement

    static bool PropFits(LevelData level, float x, float halfWidth) // Checks the whole prop against trail objects
    { // Starts the space check
        bool Over(float left, float right) => x + halfWidth >= left && x - halfWidth <= right; // Checks a span of trail
        var layout = level.Layout; // The placed objects
        return !level.Hazards.Any(h => Over(h.Place.X, h.Place.X + h.Width)) // Keeps pits and spikes clear
            && !level.Pickups.Any(p => Over(p.Place.X - 8f, p.Place.X + 8f)) // Leaves the full pickup visible
            && !level.Checkpoints.Any(c => Over(c.X - 12f, c.X + 12f)) // Leaves room for the flag
            && !layout.RollingBoulders.Any(b => Over(b.End - 8f, b.Spawn + 8f)) // Keeps clear of rolling boulders
            && !layout.Rockfalls.Any(r => Over(r.X - 8f, r.X + 8f)) // Keeps clear of falling rocks
            && !layout.Vents.Any(v => Over(v.X, v.X + v.Width)) // Keeps the vents clear
            && !layout.Boulders.Any(b => Over(b.X, b.X + b.Width)) // Keeps the fixed rocks visible
            && !layout.CrumbleLedges.Any(l => Over(l.X, l.X + CrumbleLedge.Width)) // Leaves room for a breaking step
            && !layout.MovingPlatforms.Any(p => Over(p.X0, p.X1 + MovingPlatform.Width)) // Leaves room for a moving crossing
            && !layout.IceZones.Any(i => Over(i.X, i.X + i.Width)); // Keeps the ice easy to see
    } // Ends the space check

    static bool OverPit(List<Hazard> pits, float x, float halfWidth) => pits.Any(p => x + halfWidth > p.Place.X && x - halfWidth < p.Place.X + p.Width); // True when a prop this wide at x would hang over a gap
}
