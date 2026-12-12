using System.Linq; // Gives Select and Distinct
using LandGrand.Play; // Gives access to AnimalHerd
using LandGrand.Rules; // Reads the animal placements
using UnityEngine; // Uses sprites and positions
using K = PixelSceneKit; // Short name for the shared scene helpers
using M = global::MainMenuBuilder; // Short name for the shared drawing helpers

public static partial class LevelBuilder // The animal part of the level builder (D-082)
{ // Opens the builder
    const string AnimalArtScript = "Tools/Art/make_animals_art.py --install"; // Draws the animal pictures
    const string AnimalAudioScript = "Tools/Audio/make_animals_audio.py"; // Makes the animal calls
    static readonly (AnimalKind kind, AnimalPose pose, string file, int count, float seconds)[] AnimalPictures = // Every pose and its picture files
    { // Opens the list
        (AnimalKind.Deer, AnimalPose.Walk, "deer_walk", 3, 0.18f), // Walks
        (AnimalKind.Deer, AnimalPose.Nap, "deer_nap", 2, 0.5f), // Sleeps
        (AnimalKind.WildPig, AnimalPose.Wait, "pig_wait", 1, 1f), // Stands
        (AnimalKind.WildPig, AnimalPose.Rest, "pig_wait", 1, 1f), // Rests after a run
        (AnimalKind.WildPig, AnimalPose.Warn, "pig_warn", 2, 0.1f), // Paws the ground
        (AnimalKind.WildPig, AnimalPose.Run, "pig_run", 2, 0.1f), // Runs
        (AnimalKind.WildPig, AnimalPose.Nap, "pig_nap", 2, 0.5f), // Sleeps
        (AnimalKind.Kite, AnimalPose.Circle, "kite_circle", 3, 0.15f), // Circles
        (AnimalKind.Kite, AnimalPose.Dive, "kite_dive", 1, 1f), // Dives
    }; // Ends the list
    static readonly (AnimalKind kind, string file)[] AnimalCalls = { (AnimalKind.Deer, "sfx_deer.wav"), (AnimalKind.WildPig, "sfx_wild_pig.wav"), (AnimalKind.Kite, "sfx_kite.wav") }; // The call of each kind

    static Sprite AnimalSprite(string name) => K.Sprite(SpriteFolder + "Animals/", name, AnimalArtScript); // Loads one animal picture

    static void BuildAnimals(LevelLayout layout, LevelGeometry geometry, LevelController controller) // Adds the animals when the layout has some
    { // Opens the part builder
        if (layout.Animals.Count == 0) return; // Most trails have none
        var herd = controller.gameObject.AddComponent<AnimalHerd>(); // One part keeps them all
        var kinds = layout.Animals.Select(a => a.Kind).Distinct().ToArray(); // Only the kinds in this level
        herd.pictures = AnimalPictures.Where(p => kinds.Contains(p.kind)).Select(p => new AnimalHerd.PosePictures { kind = p.kind, pose = p.pose, frameSeconds = p.seconds, frames = Enumerable.Range(0, p.count).Select(i => AnimalSprite($"{p.file}_{i:00}")).ToArray() }).ToArray(); // Loads their poses
        herd.voices = AnimalCalls.Where(c => kinds.Contains(c.kind)).Select(c => new AnimalHerd.Voice { kind = c.kind, call = ThemeSound(c.file, AnimalAudioScript) }).ToArray(); // Loads their calls
        herd.bounceSound = ThemeSound("sfx_straw_bounce.wav", "Tools/Audio/make_plains_audio.py"); // Shares the soft straw bounce
        herd.views = layout.Animals.Select(a => BuildAnimal(a, geometry.transform)).ToArray(); // Draws each animal
        herd.shadows = layout.Animals.Select(a => a.Move == AnimalMove.Swooper ? BuildDiveShadow(a, geometry.transform) : null).ToArray(); // Only flying animals have a dive shadow
    } // Ends the part builder

    static SpriteRenderer BuildAnimal(Animal animal, Transform parent) // Draws one animal at its starting place
    { // Opens the animal
        var start = new AnimalRun(animal); // The rule gives the first pose and place
        var picture = AnimalPictures.First(p => p.kind == animal.Kind && p.pose == start.Pose); // Its first picture
        var art = M.Renderer("Animal " + animal.Kind, AnimalSprite(picture.file + "_00"), 19, parent); // Just behind the explorer
        float lift = animal.Move == AnimalMove.Swooper ? 0f : art.sprite.rect.height / 2f; // Ground animals stand on their feet
        art.transform.position = LevelGeometry.ToWorld(Mathf.Round(start.X), Mathf.Round(start.Y) + lift); // On a whole pixel
        art.flipX = start.Facing > 0; // The pictures face left
        return art; // The herd moves it
    } // Ends the animal

    static SpriteRenderer BuildDiveShadow(Animal animal, Transform parent) // Draws the hidden shadow that warns of a dive
    { // Opens the shadow
        var art = M.Renderer("Dive Shadow", AnimalSprite("kite_shadow_00"), 8, parent); // Over the ground, behind the explorer
        art.transform.position = LevelGeometry.ToWorld(Mathf.Round(new AnimalRun(animal).ShadowX), 0f); // Under the lowest point of the dive
        art.color = new Color(1f, 1f, 1f, 0.55f); // See-through
        art.enabled = false; // Hidden until the warning
        return art; // The herd shows it
    } // Ends the shadow
} // Ends the builder
