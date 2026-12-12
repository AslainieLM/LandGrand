using System.Linq; // Gives All, Select and Append
using LandGrand.Rules; // The rules under test
using NUnit.Framework; // Gives Test and Assert

namespace LandGrand.Tests // Rule tests
{ // Opens the tests
    public class AnimalTests // Checks walkers, chargers and swoopers (D-082)
    { // Opens the class
        const float Frame = 1f / 60f; // One game frame
        static AnimalRun Deer() => new AnimalRun(new Animal(AnimalKind.Deer, AnimalMove.Walker, 100f, 160f)); // A gentle walker
        static AnimalRun Pig() => new AnimalRun(new Animal(AnimalKind.WildPig, AnimalMove.Charger, 300f, 500f, dangerous: true)); // A dangerous charger
        static AnimalRun Kite() => new AnimalRun(new Animal(AnimalKind.Kite, AnimalMove.Swooper, 100f, 200f)); // A gentle swooper
        static void Wait(AnimalRun run, float seconds, float explorerX = -1000f) { for (float t = 0f; t < seconds; t += Frame) run.Update(Frame, explorerX); } // Lets time pass
        static AnimalTouch TouchAt(AnimalRun run, float x, float y, bool falling) => run.Touch(x, y, 12f, 26f, falling); // Uses the explorer's body size

        [Test] public void Walker_stays_on_its_path_and_turns_at_both_ends() // Path rule
        { // Opens the test
            var deer = Deer(); // Starts at the right end
            bool left = false, right = false; // Directions seen
            for (int i = 0; i < 600; i++) // Ten seconds
            { // Opens one frame
                deer.Update(Frame, 0f); // Moves
                Assert.That(deer.X, Is.InRange(100f, 160f)); // Never leaves the path
                left |= deer.Facing < 0; // Looked left
                right |= deer.Facing > 0; // Looked right
            } // Ends one frame
            Assert.IsTrue(left && right); // Turned at the ends
        } // Ends the test

        [Test] public void Landing_on_the_back_starts_a_nap_that_is_safe_and_ends() // Calm rule
        { // Opens the test
            var deer = Deer(); // A walker
            Assert.AreEqual(AnimalTouch.Calmed, TouchAt(deer, deer.X, 12f, true)); // Feet come down on its back
            Assert.AreEqual(AnimalPose.Nap, deer.Pose); // It sleeps
            Assert.AreEqual(AnimalTouch.None, TouchAt(deer, deer.X, 0f, false)); // Walking through is safe
            Wait(deer, AnimalRun.NapSeconds - 0.1f); // Almost over
            Assert.AreEqual(AnimalPose.Nap, deer.Pose); // Still sleeping
            Wait(deer, 0.2f); // The nap ends
            Assert.AreEqual(AnimalPose.Walk, deer.Pose); // Walks again
        } // Ends the test

        [Test] public void Gentle_touch_pushes_once_then_rests() // Push rule
        { // Opens the test
            var deer = Deer(); // A gentle walker
            Assert.AreEqual(AnimalTouch.Push, TouchAt(deer, deer.X - 10f, 0f, false)); // Walked into it
            Assert.AreEqual(AnimalTouch.None, TouchAt(deer, deer.X - 10f, 0f, false)); // No second push at once
            Wait(deer, 1.1f); // The rest ends
            Assert.AreEqual(AnimalTouch.Push, TouchAt(deer, deer.X - 10f, 0f, false)); // Can push again
        } // Ends the test

        [Test] public void Charger_warns_before_it_runs_then_rests() // Charge order
        { // Opens the test
            var pig = Pig(); // Starts at 500, looking left
            Wait(pig, 2f, 200f); // The explorer is too far away
            Assert.AreEqual(AnimalPose.Wait, pig.Pose); // Nothing happens
            pig.Update(Frame, 400f); // The explorer comes near
            Assert.AreEqual(AnimalPose.Warn, pig.Pose); // Warning first
            Wait(pig, 0.5f, 400f); // Before the warning ends
            Assert.AreEqual(500f, pig.X); // It has not moved
            Wait(pig, 0.2f, 400f); // The warning ends
            Assert.AreEqual(AnimalPose.Run, pig.Pose); // Now it runs
            Wait(pig, 1.8f, 400f); // 200 px at 120 px/s
            Assert.AreEqual(300f, pig.X); // Stops at the end of the path
            Assert.AreEqual(AnimalPose.Rest, pig.Pose); // And rests
        } // Ends the test

        [Test] public void Dangerous_touch_is_a_trap_unless_the_animal_sleeps() // Trap rule
        { // Opens the test
            var pig = Pig(); // A dangerous charger
            Assert.AreEqual(AnimalTouch.Trap, TouchAt(pig, pig.X, 0f, false)); // Back to the checkpoint
            Assert.AreEqual(AnimalTouch.Calmed, TouchAt(pig, pig.X, 12f, true)); // Landing on it is safe
            Assert.AreEqual(AnimalTouch.None, TouchAt(pig, pig.X, 0f, false)); // A sleeping pig is safe
        } // Ends the test

        [Test] public void Swooper_shows_its_shadow_before_it_can_touch_the_explorer() // Fair warning
        { // Opens the test
            var kite = Kite(); // Starts high
            float warned = 0f; // Seconds of shadow before the first low flight
            for (int i = 0; i < 480; i++) // Two cycles
            { // Opens one frame
                kite.Update(Frame, 150f); // Flies
                bool low = kite.Y - AnimalRun.WingHeight / 2f < 26f; // Low enough for a standing explorer
                if (low) Assert.That(warned, Is.GreaterThan(0.8f)); // The shadow came first
                warned = kite.ShadowShown ? warned + Frame : 0f; // Counts the shadow
            } // Ends one frame
        } // Ends the test

        [Test] public void Swooper_cannot_be_landed_on() // No nap for birds
        { // Opens the test
            var kite = Kite(); // A gentle swooper
            Wait(kite, 3.5f); // Lowest point of the dive
            Assert.AreEqual(AnimalTouch.Push, TouchAt(kite, kite.X, kite.Y + 2f, true)); // Landing only pushes
        } // Ends the test

        [Test] public void Reset_returns_to_the_start() // After a checkpoint return
        { // Opens the test
            var pig = Pig(); // A charger
            Wait(pig, 2f, 400f); // Some of a run
            pig.Reset(); // Back to the start
            Assert.AreEqual(500f, pig.X); // Right end
            Assert.AreEqual(AnimalPose.Wait, pig.Pose); // Waiting
            Assert.AreEqual(-1, pig.Facing); // Looking left
        } // Ends the test

        [Test] public void Path_must_go_from_left_to_right() // Layout guard
        { // Opens the test
            Assert.Throws<System.ArgumentException>(() => new Animal(AnimalKind.Deer, AnimalMove.Walker, 200f, 100f)); // Wrong order
        } // Ends the test

        [Test] public void Fast_fall_past_the_back_still_calms() // A slow phone can skip the landing height
        { // Opens the test
            var deer = Deer(); // On the ground
            Assert.AreEqual(AnimalTouch.Calmed, deer.Touch(deer.X, 2f, 12f, 26f, true, 17f)); // The last frame was above the back
        } // Ends the test

        [Test] public void Trial_levels_have_their_animals() // Pins the two checked layouts (D-082)
        { // Opens the test
            var pulag = LevelCatalog.Find(Episode.Mountains, Difficulty.Normal, 1); // Mount Pulag
            var mayon = LevelCatalog.Find(Episode.Mountains, Difficulty.Hard, 1); // Mount Mayon
            CollectionAssert.AreEqual(new[] { (540f, 650f), (5400f, 5510f), (6370f, 6580f) }, pulag.Layout.Animals.Select(a => (a.X0, a.X1))); // Three deer
            Assert.IsTrue(pulag.Layout.Animals.All(a => a.Kind == AnimalKind.Deer && !a.Dangerous)); // Normal animals are gentle
            CollectionAssert.AreEqual(new[] { (AnimalKind.WildPig, 470f, 650f), (AnimalKind.WildPig, 4295f, 4455f), (AnimalKind.Kite, 5560f, 5700f), (AnimalKind.Kite, 8180f, 8320f), (AnimalKind.WildPig, 9050f, 9180f) }, mayon.Layout.Animals.Select(a => (a.Kind, a.X0, a.X1))); // Three pigs and two kites
            Assert.IsTrue(mayon.Layout.Animals.All(a => a.Dangerous == (a.Kind == AnimalKind.WildPig))); // Only the pigs are dangerous
        } // Ends the test

        [Test] public void Animals_keep_away_from_flags_and_solid_objects() // Checks every level that has animals
        { // Opens the test
            foreach (var level in LevelCatalog.All) // Every level
                foreach (var a in level.Layout.Animals) // Every animal in it
                { // Opens one animal
                    float left = a.X0 - AnimalRun.GroundWidth / 2f, right = a.X1 + AnimalRun.GroundWidth / 2f; // The whole path
                    foreach (var safe in level.Checkpoints.Append(level.Start).Append(level.Goal)) Assert.IsTrue(safe.X < left - 90f || safe.X > right + 90f, $"{level.SceneName} {a.Kind} {a.X0}"); // Safe places stay calm
                    if (a.Move == AnimalMove.Swooper) continue; // Flying animals may cross the trail objects
                    Assert.IsTrue(level.Hazards.All(h => h.Place.X >= right || h.Place.X + h.Width <= left), $"{level.SceneName} {a.Kind} {a.X0}"); // Never walks into a pit or spikes
                    Assert.IsTrue(level.Layout.Boulders.All(b => b.X >= right || b.X + 48f <= left), $"{level.SceneName} {a.Kind} {a.X0}"); // Never walks through a boulder
                } // Ends one animal
        } // Ends the test
    } // Ends the class
} // Ends the tests
