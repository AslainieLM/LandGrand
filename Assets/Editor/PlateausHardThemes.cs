using System; // Gives the theme's prop action type
using System.Collections.Generic; // Gives the list of pits
using System.Linq; // Takes the first three ledges
using LandGrand.Play; // Gives the explorer type for prop builders
using LandGrand.Rules; // Gives the level data and themes
using UnityEngine; // Gives the scene transforms
using K = global::PixelSceneKit; // Reuses the shared art lookup
using M = global::MainMenuBuilder; // Reuses the sprite renderer builder

public static partial class LevelBuilder // Supplies the Plateaus Hard theme art and decoration
{ // Opens the theme builders
    const string PlateausHardBackdropScript = "Tools/Art/make_plateaus_hard_backdrops.py"; // Makes the seven theme backdrops
    const string PlateausHardAudioScript = "Tools/Audio/make_plateaus_hard_audio.py"; // Makes the new herd and gust sounds

    static ThemeArt PlateausHardTheme(LevelTheme theme, string tile, string goal, string goalSprite, Action<LevelData, List<Hazard>, Transform, ExplorerMotor> props, string platformSprite = null) // Shares the Plateaus Hard art sources and goal offset
        => TrailTheme(theme, tile, goal, goalSprite, 24f, K.PlateausHardArtScript, PlateausHardBackdropScript, props, platformSprite: platformSprite); // Loads the named art with the default goal position

    static ThemeArt DeccanTrapsArt() // Uses the hot-spring looks for the shared vents
    { // Opens the hot-spring art
        var art = PlateausHardTheme(LevelTheme.DeccanTraps, "deccan", "Hill Fort Gate", "hill_fort_gate", DeccanTrapsProps); // Connects the Deccan terrain and goal
        art.VentRim = "vent_hotspring"; art.VentRimScript = K.PlateausHardArtScript; // Loads the rocky pool rim
        art.VentSteamFrames = "Props/hotspring_steam"; art.VentSteamFramesScript = K.PlateausHardArtScript; // Loads the soft steam frames
        art.VentWarnFrames = "Props/hotspring_steam_warn"; art.VentWarnFramesScript = K.PlateausHardArtScript; // Loads the warning wisps
        return art; // Gives the builder the finished theme
    } // Ends the hot-spring art

    static ThemeArt SimienHighlandsArt() // Uses geladas for the Ethiopian Highlands herd
    { // Opens the Simien art
        var art = PlateausHardTheme(LevelTheme.SimienHighlands, "simien", "Highland Village", "highland_village", SimienHighlandsProps); // Connects the highland terrain and goal
        UsePlateausHardHerd(art, "gelada", "sfx_gelada.wav", PlateausHardAudioScript); // Uses the gelada pictures and chatter
        return art; // Gives the builder the finished theme
    } // Ends the Simien art

    static ThemeArt SandstoneArchesArt() // Uses sand streaks for the gusts at Tassili n'Ajjer
    { // Opens the sandstone art
        var art = PlateausHardTheme(LevelTheme.SandstoneArches, "tassili", "Rock Art Shelter", "rock_art_shelter", SandstoneArchesProps); // Connects the arches terrain and goal
        UsePlateausHardGust(art, "Props/gust_sand"); // Shows the wind carrying sand
        return art; // Gives the builder the finished theme
    } // Ends the sandstone art

    static ThemeArt IcePlateauArt() // Uses blue ice and snow streaks in Antarctica
    { // Opens the ice plateau art
        var art = PlateausHardTheme(LevelTheme.IcePlateau, "iceplateau", "Research Station", "research_station", IcePlateauProps); // Connects the snow terrain and goal
        UsePlateausHardSnow(art); // Draws blue ice and gusts carrying snow
        return art; // Gives the builder the finished theme
    } // Ends the ice plateau art

    static ThemeArt LoessTerracesArt() // Uses the loess picture on soft ground
    { // Opens the loess art
        var art = PlateausHardTheme(LevelTheme.LoessTerraces, "loess", "Cave House", "cave_house", LoessTerracesProps); // Connects the terrace terrain and goal
        art.SandTop = "loess_soft_top"; art.SandTopScript = K.PlateausHardArtScript; // Changes the soft sand tile for the loess section
        return art; // Gives the builder the finished theme
    } // Ends the loess art

    static ThemeArt RoofOfWorldArt() // Uses snow, yaks and slabs for the finale
    { // Opens the Tibetan art
        var art = PlateausHardTheme(LevelTheme.RoofOfWorld, "tibet", "Summit Camp", "summit_camp", RoofOfWorldProps, "sandstone_slab"); // Connects the summit terrain, goal and slabs
        UsePlateausHardSnow(art); // Draws blue ice and snow streaks
        UsePlateausHardHerd(art, "yak", "sfx_herd_hooves.wav", PlainsHardAudioScript); // Shares the hoof sound with Plains Hard
        return art; // Gives the builder the finished theme
    } // Ends the Tibetan art

    static void UsePlateausHardGust(ThemeArt art, string frames) // Sets the look and sound of a Plateaus Hard gust
    { // Opens the gust art
        art.GustFrames = frames; art.GustFramesScript = K.PlateausHardArtScript; // Uses the named set of streaks
        art.GustSound = "sfx_gust_strong.wav"; art.GustSoundScript = PlateausHardAudioScript; // Uses the stronger gust sound
    } // Ends the gust art

    static void UsePlateausHardSnow(ThemeArt art) // Sets the ice and snow gust looks together
    { // Opens the snow art
        art.IceTop = "blue_ice_top"; art.IceTopScript = K.PlateausHardArtScript; // Uses the blue ice top tile
        UsePlateausHardGust(art, "Props/gust_snow"); // Uses the snow streak frames
    } // Ends the snow art

    static void UsePlateausHardHerd(ThemeArt art, string frames, string sound, string soundScript) // Sets the right-facing herd look and its sound
    { // Opens the herd art
        art.ClearPropHerdLoops = true; // Leaves space around the herd route and its touch margin
        art.BatFrames = frames; art.BatFrameCount = 3; art.BatArtScript = K.PlateausHardArtScript; // Uses three walking poses
        art.BatSound = sound; art.BatSoundScript = soundScript; // Names the contact sound and its source
        art.BatArtLift = 2f; art.BatArtFacesLeft = false; // Lines up the feet without moving the touch box
    } // Ends the herd art

    static void DeccanTrapsProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Adds dry teak and langurs
    { // Opens the Deccan props
        RepeatTrailProp(level, parent, "dry_teak", K.PlateausHardArtScript, 200f, 300f, 12f, 3); // Spaces teak trees along the trail
        PlaceTrailAnimals(level, parent, "langur", new[] { 1500f, 4300f, 6900f }, 6f, K.PlateausHardArtScript); // Places three langurs
    } // Ends the Deccan props

    static void SimienHighlandsProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Adds lobelias and lammergeiers
    { // Opens the Simien props
        RepeatTrailProp(level, parent, "giant_lobelia", K.PlateausHardArtScript, 150f, 250f, 12f, 7, clearFullZones: true); // Stands the 24-pixel flowers outside the herd loops
        PlaceTrailProps(level, parent, "lammergeier", K.PlateausHardArtScript, new[] { 2000f, 5600f }, 150f, 2, 2, 0.4f, clearFullZones: true); // Swaps the birds' wing poses above the trail
    } // Ends the Simien props

    static void SandstoneArchesProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Adds cypresses and ripples
    { // Opens the sandstone props
        PlaceTrailProps(level, parent, "saharan_cypress", K.PlateausHardArtScript, new[] { 900f, 3600f, 6100f, 8300f }, 12f, 3); // Puts cypresses near four landmarks
        RepeatTrailProp(level, parent, "sand_ripple", K.PlateausHardArtScript, 120f, 200f, 2f, 7, clearFullZones: true); // Leaves the soft sand visible
    } // Ends the sandstone props

    static void CliffDwellingsProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Adds juniper, ladders and turkeys
    { // Opens the cliff props
        RepeatTrailProp(level, parent, "juniper_mesa", K.PlateausHardArtScript, 180f, 260f, 8f, 3); // Stands the 16-pixel junipers on the ground
        var ladder = K.Sprite(SpriteFolder, "Props/cliff_ladder", K.PlateausHardArtScript); // Loads the ladder as decoration
        foreach (var ledge in level.Layout.Ledges.Take(3)) // Attaches one ladder to each of the first three ledges
        { // Opens one ladder placement
            var view = M.Renderer("cliff_ladder", ladder, 6, parent); // Draws the ladder without a climb or collision part
            view.transform.position = LevelGeometry.ToWorld(ledge.X + ledge.Width - 8f, ledge.Top - 17f); // Joins its sandstone lip to the right side of the ledge
        } // Ends the ladder placement
        PlaceTrailAnimals(level, parent, "wild_turkey", new[] { 1300f, 5000f }, 6f, K.PlateausHardArtScript); // Places two wild turkeys
    } // Ends the cliff props

    static void IcePlateauProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Adds snowdrifts and petrels
    { // Opens the ice plateau props
        RepeatTrailProp(level, parent, "snow_drift", K.PlateausHardArtScript, 160f, 280f, 3f, 7); // Keeps drifts clear of the ice
        PlaceTrailProps(level, parent, "snow_petrel", K.PlateausHardArtScript, new[] { 2600f, 6600f }, 150f, 2, 2, 0.4f); // Draws two petrels above the trail
    } // Ends the ice plateau props

    static void LoessTerracesProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Adds swaying millet and terrace steps
    { // Opens the loess props
        RepeatTrailProp(level, parent, "millet", K.PlateausHardArtScript, 100f, 140f, 7f, 7, 2, PlateauSway, clearFullZones: true); // Stands the 14-pixel plants clear of loess
        PlaceTrailProps(level, parent, "terrace_step", K.PlateausHardArtScript, new[] { 1100f, 3900f, 6400f, 8600f }, 5f, 3); // Stands each 10-pixel step on the ground
    } // Ends the loess props

    static void RoofOfWorldProps(LevelData level, List<Hazard> pits, Transform parent, ExplorerMotor explorer) // Adds alpine cushions and blue sheep
    { // Opens the summit props
        RepeatTrailProp(level, parent, "alpine_cushion", K.PlateausHardArtScript, 140f, 180f, 3f, 7, clearFullZones: true); // Leaves ice and the yak routes clear
        PlaceTrailAnimals(level, parent, "bharal", new[] { 2100f, 5800f }, 6f, K.PlateausHardArtScript, clearFullZones: true); // Keeps the blue sheep at least eight pixels from each yak loop
    } // Ends the summit props
} // Ends the theme builders
