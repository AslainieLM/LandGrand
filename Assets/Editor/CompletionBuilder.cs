using System.IO; // Checks the supplied ending picture
using LandGrand; // Gives the ending screen controller
using LandGrand.Rules; // Gives the computed preview totals
using TMPro; // Gives the pixel text
using UnityEditor; // Adds the menu command
using UnityEditor.SceneManagement; // Creates and saves the scene
using UnityEngine; // Gives positions and sprite art
using UnityEngine.UI; // Gives the map button pieces
using K = global::PixelSceneKit; // Reuses the shared pixel screen setup
using M = global::MainMenuBuilder; // Reuses the menu art and labels

public static class CompletionBuilder // Builds the final screen from the supplied art
{ // Opens the completion builder
    const string ScenePath = "Assets/Scenes/" + CompletionScreenController.SceneName + ".unity"; // Where the builder saves the scene
    const string CompletionSprites = "Assets/Art/Completion/Sprites/"; // The plateau in the foreground
    const string StartSprites = "Assets/Art/StartScreen/Sprites/"; // The eight landscape layers and explorer
    const string LevelSprites = "Assets/Art/Level/Sprites/"; // The existing Back to Map button art

    [MenuItem("LandGrand/Build Completion Scene")] // Adds the build command to LandGrand's menu
    public static void Build() // Builds the ending scene and registers it
    { // Opens the builder
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return; // Keeps any open scene work
        if (!File.Exists(CompletionSprites + "completion_plateau.png")) throw new FileNotFoundException("Missing completion_plateau.png. Run python " + K.PlateausHardArtScript); // Names the art script
        M.ConfigurePixelSprites(CompletionSprites, _ => false); // Imports the plateau as crisp 32-PPU pixel art
        var font = M.EnsureFont(); // Loads Micro 5 at its pixel size
        if (font == null) return; // Lets the shared font helper report a missing font
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); // Makes an empty scene
        var camera = K.Camera(); // Uses the shared 480 by 270 camera
        BuildLandscape(); // Draws the background, plateau and explorer
        K.Events(); // Enables UI taps
        var root = K.Canvas("Completion UI", camera, out var group); // Draws UI at the camera's pixel scale
        var controller = new GameObject("Completion Screen").AddComponent<CompletionScreenController>(); // Shows the saved totals and routes Back
        BuildMessage(root, font, controller); // Adds all six text lines
        controller.backButton = BuildBackToMap(root); // Reuses the game's one Back to Map button
        K.Wire(controller, root, font, K.MenuMusic(), group); // Connects the menu music and shared screen parts
        K.FixFonts(); // Applies the 22-pixel font before saving
        EditorSceneManager.SaveScene(scene, ScenePath); // Saves the scene through the builder
        K.AddSceneAfter(ScenePath, LandformDescriptionBuilder.ScenePath); // Registers the ending after the description
        Debug.Log("Completion Screen built: " + ScenePath); // Names the generated scene
    } // Ends the builder

    static void BuildLandscape() // Draws the four landforms and the foreground ledge
    { // Opens the landscape build
        var background = new GameObject("Start-up Landscape").transform; // Groups the eight reused layers
        for (int i = 0; i < 8; i++) // Draws from sky to ground
        { // Opens one layer
            var layer = StartSprite("Background/L" + i); // Loads the authored start screen layer
            M.Renderer("L" + i, layer, i * 10, background).transform.position = M.Px(240f, 135f); // Centres the two-screen-wide art
        } // Ends one layer
        background.gameObject.AddComponent<ScreenCover>(); // Covers taller tablets too
        var plateau = K.Sprite(CompletionSprites, "completion_plateau", K.PlateausHardArtScript); // Reads the ending foreground
        M.Renderer("Completion Plateau", plateau, 80, background).transform.position = M.Px(240f, 225f); // Anchors the 90-pixel plateau at the bottom
        var explorer = StartSprite("Explorer/explorer_00"); // Reuses the explorer facing the landforms
        M.Renderer("Explorer", explorer, 90, background).transform.position = M.Px(96f, 169f); // Sets the feet on the plateau's grass at y 184
    } // Ends the landscape build

    static Sprite StartSprite(string name) // Loads an existing start-up picture
        => AssetDatabase.LoadAssetAtPath<Sprite>(StartSprites + name + ".png") // Reuses the imported art
            ?? throw new FileNotFoundException("Missing start-up sprite " + name + ". Restore the supplied start-up PNG."); // Names the missing source picture

    static void BuildMessage(Transform root, TMP_FontAsset font, CompletionScreenController controller) // Places the greeting, totals and thanks
    { // Opens the message build
        var center = new Vector2(240f, 84f); // Keeps the panel above the explorer and plateau
        var panel = M.Panel("Ending Message", root, center, new Vector2(432f, 136f)); // Gives the text a clear paper background
        panel.GetComponent<Image>().raycastTarget = false; // Lets taps pass through the message
        var preview = CompletionSummary.For(new PlayerProgress()); // Shows computed totals in the saved scene preview
        TMP_Text Line(string name, string text, float y) => M.Label(name, panel, font, text, new Vector2(240f, y), center, new Vector2(408f, 22f), K.Ink, TextAlignmentOptions.Midline); // Places one centred line in Micro 5
        Line("Title", "Land Grand Explorer!", 31f); // Congratulates the pupil
        Line("All Four Landforms", "You explored mountains, hills, plains and plateaus!", 53f); // Names the landforms visited
        controller.stars = Line("Stars", preview.StarsText, 76f); // Shows the saved best stars
        controller.kinds = Line("Rocks and Minerals", preview.KindsText, 96f); // Shows the collection total
        controller.badges = Line("Badges", preview.BadgesText, 116f); // Shows the badge total
        Line("Thank You", "Thank you for playing Land Grand!", 138f); // Closes the message
    } // Ends the message build

    static Button BuildBackToMap(Transform root) // Makes the one visible action on the ending
    { // Opens the button build
        const string script = "Tools/Art/make_level_art.py"; // Makes the existing map button pictures
        var image = M.Picture("Back to Map", root, K.Sprite(LevelSprites, "btn_map", script), new Vector2(240f, 237f), K.CanvasCenter); // Uses the existing labeled button
        image.raycastTarget = true; // Receives taps
        var button = image.gameObject.AddComponent<Button>(); // Connects to the common Back action
        button.transition = Selectable.Transition.SpriteSwap; // Shows a pressed picture on touch
        button.targetGraphic = image; // Changes the button picture on touch
        button.spriteState = new SpriteState { pressedSprite = K.Sprite(LevelSprites, "btn_map_pressed", script) }; // Uses the existing pressed art
        button.navigation = new Navigation { mode = Navigation.Mode.None }; // Keeps focus on the single button
        return button; // Gives the controller the Back button
    } // Ends the button build
} // Ends the completion builder
