using NUnit.Framework; // Gives the test checks

namespace LandGrand.Rules.Tests // Holds the checks for the plain rules
{ // Opens the namespace
    public class CompletionTests // Checks the ending routes and totals (D-074)
    { // Opens the checks
        [TestCase(true, true, true, false, false, false, false)] // An earlier landform keeps its usual book routes
        [TestCase(false, false, true, false, false, false, false)] // An incomplete final landform gives no ending
        [TestCase(false, true, false, false, true, true, false)] // The first finish has a message and opens the ending once
        [TestCase(false, true, false, true, true, false, false)] // A later finish keeps the message and returns to the map
        [TestCase(false, true, true, true, true, false, true)] // Later book visits can use See Ending
        [TestCase(false, true, true, false, true, true, true)] // A complete save from before the ending also works
        public void FinalDescriptionShowsTheRightActions(bool hasNext, bool complete, bool fromBook, bool seen, bool summary, bool ending, bool button) // Checks the description choices
        { // Opens the route check
            Assert.AreEqual(summary, CompletionRoute.ShowsMessage(hasNext, complete)); // Checks the line where the next landform would be
            Assert.AreEqual(ending, CompletionRoute.OpensEnding(hasNext, complete, seen)); // Checks the destination after To the Map
            Assert.AreEqual(button, CompletionRoute.ShowsEndingButton(hasNext, complete, fromBook)); // Checks whether See Ending appears
        } // Ends the route check

        [TestCase(Episode.Plateaus, Difficulty.Hard, 7, true, false, true)] // The last result leads to the final review before the first ending
        [TestCase(Episode.Plateaus, Difficulty.Hard, 7, false, false, false)] // An incomplete save keeps Back to Map
        [TestCase(Episode.Plateaus, Difficulty.Hard, 7, true, true, false)] // A replay returns to the map after the ending was seen
        [TestCase(Episode.Plateaus, Difficulty.Hard, 6, true, false, false)] // Another Hard level keeps Back to Map
        [TestCase(Episode.Plateaus, Difficulty.Normal, 5, true, false, false)] // The last Normal level keeps Back to Map
        [TestCase(Episode.Plains, Difficulty.Hard, 7, true, false, false)] // Earlier landforms keep their current result routes
        public void OnlyTheFinalResultCanOpenTheFinalDescription(Episode episode, Difficulty difficulty, int number, bool complete, bool seen, bool expected) // Checks the approved first-clear route
        { // Opens the result check
            var level = LevelCatalog.Find(episode, difficulty, number); // Reads the actual level from the catalog
            Assert.AreEqual(expected, CompletionRoute.OpensFinalDescription(level, complete, seen)); // Chooses the final description only on the first full clear
        } // Ends the result check

        [Test] // Checks the exact labels shown by the ending screen
        public void CompletionSummaryFormatsTheDisplayedTotals() // Gives the screen six computed numbers
        { // Opens the totals check
            var progress = new PlayerProgress(); // Starts with a fresh save
            progress.RecordClear(Episode.Mountains, Difficulty.Easy, 1, 3); // Clears a trail with three stars
            progress.RecordFoundKind("granite"); // Finds one known rock
            var summary = CompletionSummary.For(progress); // Counts stars, known kinds and earned badges
            Assert.AreEqual("Stars 3/180", summary.StarsText); // Formats the earned and possible stars
            Assert.AreEqual("Rocks and minerals 1/67", summary.KindsText); // Formats the found and possible kinds
            Assert.AreEqual("Badges 3/46", summary.BadgesText); // Counts First Steps, Rock Hound and Star Explorer
        } // Ends the totals check
    } // Ends the checks
} // Ends the namespace
