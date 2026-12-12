using System.Linq; // Gives list and count helpers
using NUnit.Framework; // Gives the test checks

namespace LandGrand.Rules.Tests // Holds the checks for the plain rules
{ // Opens the namespace
    public class PlateausHardLevelsTests // Checks the seven authored trails (D-074)
    { // Opens the checks
        static LevelData Hard(int number) => LevelCatalog.Find(Episode.Plateaus, Difficulty.Hard, number); // Reads one Plateaus Hard trail

        [TestCase(1, "Deccan Plateau", "Lava Plateaus", "lesson_deccan", 7004f, 96f, "basalt zeolite calcite olivine")] // Secret above the crumbling steps
        [TestCase(2, "Ethiopian Highlands", "Life Up High", "lesson_ethiopia", 6204f, 84f, "basalt ignimbrite tuff opal")] // Secret on the cliff ledge
        [TestCase(3, "Tassili n'Ajjer", "Rock Shaped by Water and Wind", "lesson_tassili", 7004f, 84f, "sandstone granite quartz clay")] // Secret above the arches
        [TestCase(4, "Mesa Verde", "Cliff Homes", "lesson_mesa_verde", 4568f, 144f, "sandstone shale coal")] // Secret in the second alcove
        [TestCase(5, "Antarctic Plateau", "An Ice Plateau", "lesson_antarctic", 6204f, 84f, "granite meteorite gneiss coal")] // Secret meteorite on the ice plateau
        [TestCase(6, "Loess Plateau", "Soil and Terraces", "lesson_loess", 6564f, 96f, "loess quartz feldspar mica calcite")] // Secret above the terrace steps
        [TestCase(7, "Tibetan Plateau", "Roof of the World", "lesson_tibet", 6564f, 96f, "halite granite chromite serpentinite")] // Secret above the crumbling steps
        public void TrailUsesTheHardSizeAndDraftContent(int number, string banner, string title, string picture, float secretX, float secretY, string kinds) // Checks the authored trail
        { // Opens the trail check
            var level = Hard(number); // Loads this level by episode and number
            Assert.IsNotNull(level); // Every Hard level has data
            Assert.AreEqual("PlateausHard" + number, level.SceneName); // Makes the expected scene name
            Assert.AreEqual(9600f, level.Layout.Width); // Keeps the Hard width
            Assert.AreEqual(new Spot(40f, 0f), level.Start); // Starts near the left edge
            Assert.AreEqual(new Spot(9440f, 0f), level.Goal); // Ends at the shared Hard goal
            CollectionAssert.AreEqual(new[] { new Spot(2400f, 0f), new Spot(4800f, 0f), new Spot(7200f, 0f) }, level.Checkpoints); // Keeps the three flags
            Assert.AreEqual(240, level.TimeLimitSeconds); // Gives four minutes
            Assert.AreEqual(banner, level.BannerName); // Uses the place name on the banner
            Assert.AreEqual(title, level.Lesson.Title); // Uses the draft lesson title
            Assert.AreEqual(picture, level.Lesson.Picture); // Uses the planned lesson picture
            Assert.AreEqual(4, level.Lesson.Sentences.Count); // Shows four lesson lines
            Assert.IsTrue(level.Lesson.Sentences.All(line => line.Length <= 44)); // Keeps the lines short
            Assert.AreEqual(3, level.Review.Count); // Shows three review lines
            Assert.IsTrue(level.Lesson.IsDraft && level.HasDraftContent); // Keeps the teacher review note
            Assert.AreEqual(9, level.Pickups.Count); // Gives nine finds
            CollectionAssert.AreEqual(kinds.Split(' '), level.Kinds.Select(kind => kind.Id)); // Gives each lesson its planned kinds
            Assert.IsTrue(level.Kinds.All(kind => kind.IsDraft && kind.BelongsTo(Episode.Plateaus))); // Every find has a draft Plateaus card
            Assert.That(secretY, Is.GreaterThanOrEqualTo(72f)); // The marked secret is on a high ledge
            Assert.AreEqual(1, level.Pickups.Count(p => p.Place.Equals(new Spot(secretX, secretY)))); // Places one find at the marked secret spot
            Assert.IsTrue(level.Layout.Ledges.Any(l => l.Top == secretY && l.X <= secretX && secretX <= l.X + l.Width)); // Gives the secret a landing ledge
        } // Ends the trail check

        [Test] // Plays through the progress rules in order
        public void PlateausHardTrailLeadsToTheFinaleAndItsBadges() // Checks what the real catalog makes reachable
        { // Opens the progress check
            var progress = new PlayerProgress(); // Starts with no levels cleared
            foreach (var level in LevelCatalog.All) // Follows the catalog in play order
            { // Opens the clear
                Assert.IsTrue(progress.IsLevelAvailable(level.Episode, level.Difficulty, level.Number), level.SceneName); // Each clear opens the next trail
                progress.RecordClear(level.Episode, level.Difficulty, level.Number, 3); // Records a perfect visit
                if (level.Episode != Episode.Plateaus || level.Difficulty != Difficulty.Hard) continue; // Checks Next for the final seven trails
                var next = progress.NextPlayableAfter(level.Episode, level.Difficulty, level.Number); // Asks where the Result Screen points
                Assert.AreEqual(level.Number < 7 ? NextStep.NextLevel : NextStep.None, next.Step, level.SceneName); // The last trail has no Next Episode
                if (level.Number < 7) Assert.AreEqual(level.Number + 1, next.Level); // Continues one trail at a time
            } // Ends the clear
            Assert.IsTrue(progress.IsGameComplete); // All four landforms are clear
            foreach (var id in new[] { "mesa_ranger", "world_plateaus", "steady_plateaus", "plateau_master", "land_grand_champion" }) // Reads the five existing Hard badges
                Assert.IsTrue(AchievementCatalog.Find(id).IsEarned(progress), id); // A perfect playthrough can earn each badge
        } // Ends the progress check
    } // Ends the checks
} // Ends the namespace
