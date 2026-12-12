using System; // Gives Action and Exception
using System.Collections.Generic; // Gives List
using System.Diagnostics; // Gives Stopwatch
using UnityEditor; // Gives MenuItem and the progress bar
using UnityEditor.SceneManagement; // Gives the save question for open scenes
using UnityEngine; // Gives Application and the Console
using Debug = UnityEngine.Debug; // Uses Unity's Debug, not the one in System.Diagnostics

/// <summary>
/// Runs every LandGrand scene builder, one after another, from one command: LandGrand > Build Everything.
/// A builder that reports an error does not stop the others; the result names each one that failed.
/// </summary>
public static class EverythingBuilder
{
    const string Title = "Build Everything"; // Heading of the progress bar and the result window

    static readonly (string name, Action build)[] Builders = // Every builder, in the order the player meets the screens
    {
        ("Start Screen", StartScreenBuilder.Build), // The first screen
        ("Main Menu", MainMenuBuilder.Build), // The base camp menu
        ("Landform Map", LandformMapBuilder.Build), // The four landforms
        ("Selection", SelectionBuilder.Build), // The difficulty cards and the level trail
        ("Lesson", LessonBuilder.Build), // The lesson before a level
        ("Levels", LevelBuilder.BuildAll), // All 60 levels; this one takes the longest
        ("Landform Description", LandformDescriptionBuilder.Build), // The review after a landform
        ("Profile", ProfileBuilder.Build), // The collection and the badges
        ("Completion", CompletionBuilder.Build), // The ending
    };

    [MenuItem("LandGrand/Build Everything", false, 0)] // Puts the command at the top of the LandGrand menu
    public static void Build() // Builds every scene
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return; // Asks once about the open scene; Cancel stops everything
        var failed = new List<string>(); // Builders that reported a problem
        var time = Stopwatch.StartNew(); // Measures the whole run
        try // The progress bar must always close
        {
            for (int i = 0; i < Builders.Length; i++) // Each builder in turn
            {
                EditorUtility.DisplayProgressBar(Title, $"{Builders[i].name} ({i + 1} of {Builders.Length})", (float)i / Builders.Length); // Shows which one is running
                if (!Run(Builders[i].build)) failed.Add(Builders[i].name); // Remembers a failure and carries on
            }
        }
        finally // Runs even after an unexpected stop
        {
            EditorUtility.ClearProgressBar(); // Closes the progress bar
        }

        string result = failed.Count == 0 // Chooses the message
            ? $"All {Builders.Length} builders finished in {time.Elapsed.TotalSeconds:0} seconds." // Everything worked
            : $"These builders failed: {string.Join(", ", failed)}. Read the red messages in the Console."; // Names the problems
        if (failed.Count == 0) Debug.Log($"{Title}: {result}"); // A normal message
        else Debug.LogError($"{Title}: {result}"); // A red message
        if (!Application.isBatchMode) EditorUtility.DisplayDialog(Title, result, "OK"); // Tells the user it is over
        else if (failed.Count > 0) throw new InvalidOperationException(result); // Makes a command-line run fail too
    }

    static bool Run(Action build) // Runs one builder; false when it reported an error
    {
        bool ok = true; // No error seen yet
        void Watch(string message, string stack, LogType type) // Sees every Console message during the build
        {
            if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) ok = false; // Builders report missing art as an error and then stop
        }
        Application.logMessageReceived += Watch; // Start watching
        try { build(); } // Build the scenes
        catch (Exception problem) { Debug.LogException(problem); ok = false; } // Show the problem and let the next builder run
        finally { Application.logMessageReceived -= Watch; } // Stop watching
        return ok; // The result
    }
}
