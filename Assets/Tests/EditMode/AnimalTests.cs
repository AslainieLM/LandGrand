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
                deer.Update(Frame, -1000f); // Moves while the explorer is far away, so it does not follow (D-087)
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
            Assert.AreEqual(AnimalPose.Graze, pig.Pose); // It only eats (D-087)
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
                    Assert.IsTrue(level.Layout.Boulders.All(b => b.X >= right || b.X + b.Width <= left), $"{level.SceneName} {a.Kind} {a.X0}"); // Never walks through a boulder; uses its real width (D-087)
                } // Ends one animal
        } // Ends the test
        static AnimalRun Lizard() => new AnimalRun(new Animal(AnimalKind.Deer, AnimalMove.Walker, 100f, 300f, dangerous: true)); // A dangerous walker, wary by default (D-087)

        [Test] public void Walker_grazes_between_walks_when_the_explorer_is_far() // Graze rule (D-087)
        { // Opens the test
            var deer = new AnimalRun(new Animal(AnimalKind.Deer, AnimalMove.Walker, 100f, 400f)); // A long path
            Wait(deer, AnimalRun.WalkBeforeGraze + 0.1f); // Walks first
            Assert.AreEqual(AnimalPose.Graze, deer.Pose); // Then eats
            float x = deer.X; // Where it stopped
            Wait(deer, AnimalRun.GrazeSeconds - 0.2f); // Still eating
            Assert.AreEqual(x, deer.X); // It stands still while it eats
            Wait(deer, 0.3f); // Eating ends
            Assert.AreEqual(AnimalPose.Walk, deer.Pose); // Walks again
        } // Ends the test

        [Test] public void Walker_looks_up_once_when_the_explorer_comes_near() // Look rule (D-087)
        { // Opens the test
            var deer = Deer(); // At 160, looking left
            deer.Update(Frame, 0f); // The explorer is 160 px away
            Assert.AreEqual(AnimalPose.LookUp, deer.Pose); // It looks up
            float x = deer.X; // It stands
            Wait(deer, AnimalRun.LookSeconds - 0.1f, 0f); // Still looking
            Assert.AreEqual(x, deer.X); // Has not moved
            for (int i = 0; i < 30; i++) deer.Update(Frame, i * 0.5f); // The explorer keeps walking near
            Assert.AreEqual(AnimalPose.Walk, deer.Pose); // It goes on and does not look up again
        } // Ends the test

        [Test] public void Shy_walker_flees_from_a_landing_then_walks_back() // Flee rule (D-087)
        { // Opens the test
            var deer = new AnimalRun(new Animal(AnimalKind.Deer, AnimalMove.Walker, 100f, 400f)); // Starts at 400
            Wait(deer, 1f); // Walks left to about 370
            deer.Startle(deer.X - 70f); // The explorer lands 70 px to its left
            Assert.AreEqual(AnimalPose.Run, deer.Pose); // It flees
            Wait(deer, 1f); // Runs at 120 px/s
            Assert.AreEqual(400f, deer.X); // Reached the far end, away from the landing
            Assert.AreEqual(AnimalPose.Rest, deer.Pose); // Waits there
            Wait(deer, AnimalRun.FleeBackSeconds + 0.1f); // The wait ends
            Assert.AreEqual(AnimalPose.Walk, deer.Pose); // Walks back
            Assert.Less(deer.X, 400f); // Is on its way
        } // Ends the test

        [Test] public void A_far_landing_does_not_scare() // Walking up calmly is safe (D-087)
        { // Opens the test
            var deer = Deer(); // At 160
            deer.Startle(deer.X - AnimalRun.StartleDistance - 1f); // Just too far away
            Assert.AreNotEqual(AnimalPose.Run, deer.Pose); // It does not flee
            deer.Touch(deer.X, 12f, 12f, 26f, true); // Landed on its back
            deer.Startle(deer.X); // The same landing
            Assert.AreEqual(AnimalPose.Nap, deer.Pose); // A calmed animal sleeps and does not flee
        } // Ends the test

        [Test] public void Shy_walker_follows_a_still_explorer_but_keeps_a_gap_on_its_path() // Follow rule (D-087)
        { // Opens the test
            var deer = new AnimalRun(new Animal(AnimalKind.Deer, AnimalMove.Walker, 100f, 400f)); // Starts at 400
            Wait(deer, 10f, 250f); // The explorer stands still 150 px away
            Assert.AreEqual(250f + AnimalRun.FollowGap, deer.X, 0.5f); // Came closer and stopped at the gap
            Assert.AreEqual(AnimalPose.LookUp, deer.Pose); // Stands and looks
            var edge = new AnimalRun(new Animal(AnimalKind.Deer, AnimalMove.Walker, 300f, 400f)); // A short path
            Wait(edge, 10f, 230f); // The explorer stands left of the path, so the gap point is off the path
            Assert.AreEqual(300f, edge.X, 0.5f); // Stops at the end of its path
        } // Ends the test

        [Test] public void Wary_animals_never_follow_or_flee() // Dangerous animals stay predictable (D-087)
        { // Opens the test
            var lizard = Lizard(); // A dangerous walker
            Assert.AreEqual(AnimalReaction.Wary, lizard.Animal.Reaction); // Wary by default
            lizard.Startle(lizard.X - 10f); // A landing right beside it
            Assert.AreNotEqual(AnimalPose.Run, lizard.Pose); // It does not flee
            float before = lizard.X; // Its place
            Wait(lizard, 6f, 200f); // The explorer stands still near it
            bool sawGap = false; // Did it stop at a follow gap
            Assert.AreNotEqual(before, lizard.X); // It kept walking its path
            for (int i = 0; i < 600; i++) { lizard.Update(Frame, 200f); sawGap |= lizard.Pose == AnimalPose.LookUp && System.Math.Abs(lizard.X - 260f) < 1f; } // Ten more seconds
            Assert.IsFalse(sawGap); // It never waits at the gap
            Assert.AreEqual(AnimalReaction.Shy, Deer().Animal.Reaction); // Gentle animals are shy by default
        } // Ends the test

        [Test] public void Charger_grazes_far_and_looks_up_near_before_it_warns() // Charger reactions (D-087)
        { // Opens the test
            var pig = Pig(); // At 500, looking left
            pig.Update(Frame, 0f); // Far away
            Assert.AreEqual(AnimalPose.Graze, pig.Pose); // Eats
            pig.Update(Frame, 350f); // 150 px away, outside its notice distance
            Assert.AreEqual(AnimalPose.LookUp, pig.Pose); // Looks up
            pig.Update(Frame, 600f); // Behind it, 100 px away
            Assert.AreEqual(AnimalPose.LookUp, pig.Pose); // Looks, but cannot run that way
            pig.Update(Frame, 400f); // In front, 100 px away
            Assert.AreEqual(AnimalPose.Warn, pig.Pose); // The old warning comes next
            pig.Startle(pig.X); // A landing beside it
            Assert.AreEqual(AnimalPose.Warn, pig.Pose); // A charger never flees
        } // Ends the test
        [Test] public void Perching_bird_sits_on_its_hidden_pickup_between_dives() // Bird hint (D-087)
        { // Opens the test
            var kite = new AnimalRun(new Animal(AnimalKind.Kite, AnimalMove.Swooper, 100f, 200f, perch: new Spot(300f, 40f))); // A kite that shows a pickup at 300
            Wait(kite, AnimalRun.SwoopCycle + 0.5f, 250f); // One dive, then half of the glide down
            Assert.IsFalse(kite.Perched); // Still gliding
            Assert.IsFalse(kite.ShadowShown); // No dive warning in the perch part
            Assert.AreEqual(AnimalTouch.None, kite.Touch(kite.X, kite.Y - 5f, 12f, 26f, false)); // The glide is harmless
            Wait(kite, AnimalRun.PerchDownSeconds, 250f); // Lands
            Assert.IsTrue(kite.Perched); // Sits on the pickup
            Assert.AreEqual(AnimalPose.Perch, kite.Pose); // Wings folded
            Assert.AreEqual(300f, kite.X, 0.01f); // Over the pickup
            Assert.AreEqual(40f + AnimalRun.PerchLift, kite.Y, 0.01f); // Above it, so the pickup shows
            Assert.AreEqual(AnimalTouch.None, kite.Touch(300f, 40f, 12f, 26f, false)); // Taking the pickup is safe
            Wait(kite, AnimalRun.PerchSitSeconds + AnimalRun.PerchUpSeconds, 250f); // Sits, then flies back
            Assert.IsFalse(kite.Perched); // Back in the air
            Wait(kite, AnimalRun.ShadowAt + 0.1f, 250f); // The next dive cycle
            Assert.IsTrue(kite.ShadowShown); // Dives come back with their warning
        } // Ends the test

        [Test] public void Only_gentle_swoopers_can_perch() // Layout guard (D-087)
        { // Opens the test
            Assert.Throws<System.ArgumentException>(() => new Animal(AnimalKind.Deer, AnimalMove.Walker, 100f, 200f, perch: new Spot(300f, 0f))); // A walker cannot perch
            Assert.Throws<System.ArgumentException>(() => new Animal(AnimalKind.Kite, AnimalMove.Swooper, 100f, 200f, dangerous: true, perch: new Spot(300f, 0f))); // A dangerous bird cannot perch
        } // Ends the test

        [Test] public void Every_hidden_pickup_has_one_bird_that_shows_it() // Checks the whole catalog (D-087)
        { // Opens the test
            foreach (var level in LevelCatalog.All) // Every level
            { // Opens one level
                var hidden = level.Pickups.Where(p => p.Hidden).ToList(); // Its hidden pickups
                Assert.LessOrEqual(hidden.Count, 1, level.SceneName); // At most one per level
                var perches = level.Layout.Animals.Where(a => a.Perch.HasValue).ToList(); // Birds that perch
                Assert.AreEqual(hidden.Count, perches.Count, level.SceneName); // One bird for each hidden pickup
                foreach (var p in hidden) Assert.IsTrue(perches.Any(a => a.Perch.Value.X == p.Place.X && a.Perch.Value.Y == p.Place.Y && a.Move == AnimalMove.Swooper && !a.Dangerous), level.SceneName); // A gentle bird lands on it
            } // Ends one level
            var mayon = LevelCatalog.Find(Episode.Mountains, Difficulty.Hard, 1); // Mount Mayon
            Assert.AreEqual(6332f, mayon.Pickups.Single(p => p.Hidden).Place.X); // The tracer level hides the scoria on the 6300 ledge
        } // Ends the test
        [Test] public void Every_kind_has_a_nature_and_rare_kinds_cannot_be_landed_on() // Species table (D-087)
        { // Opens the test
            foreach (AnimalKind kind in System.Enum.GetValues(typeof(AnimalKind))) Assert.IsTrue(AnimalNature.Known(kind), kind.ToString()); // No kind is missing
            foreach (AnimalKind kind in System.Enum.GetValues(typeof(AnimalKind))) if (AnimalNature.Rare(kind)) Assert.IsFalse(AnimalNature.Move(kind) == AnimalMove.Walker || AnimalNature.Move(kind) == AnimalMove.Charger, kind.ToString()); // A rare animal flies, so it can never be landed on
            var monitor = Animal.Of(AnimalKind.Monitor, 100f, 200f); // A monitor from the table
            Assert.AreEqual(AnimalMove.Charger, monitor.Move); // It charges
            Assert.IsTrue(monitor.Dangerous); // It is dangerous
            Assert.AreEqual(AnimalReaction.Wary, monitor.Reaction); // So it never flees or follows
            Assert.AreEqual(AnimalMove.Swooper, Animal.Of(AnimalKind.PhilippineEagle, 100f, 200f).Move); // The eagle only flies over
            var goat = Animal.Of(AnimalKind.Goat, 100f, 200f); // A goat from the table (Hills)
            Assert.AreEqual(AnimalMove.Charger, goat.Move); // It charges
            Assert.IsTrue(goat.Dangerous); // It is dangerous
            Assert.IsTrue(AnimalNature.Dangerous(AnimalKind.WaterMonitor)); // The water monitor is dangerous too
            foreach (var kind in new[] { AnimalKind.GhostCrab, AnimalKind.NativeChicken, AnimalKind.Civet, AnimalKind.WaterBuffalo, AnimalKind.Sheep, AnimalKind.Cat }) Assert.AreEqual(AnimalReaction.Shy, Animal.Of(kind, 100f, 200f).Reaction, kind.ToString()); // Gentle Hills walkers flee and follow
            foreach (var kind in new[] { AnimalKind.SerpentEagle, AnimalKind.HerringGull, AnimalKind.YellowLeggedGull, AnimalKind.Cormorant }) Assert.IsFalse(AnimalNature.Dangerous(kind) || AnimalNature.Rare(kind), kind.ToString()); // Hills birds are gentle and not rare
        } // Ends the test

        [Test] public void New_kinds_have_every_pose_picture_and_a_call() // Files made by Tools/Art and Tools/Audio (D-087)
        { // Opens the test
            var files = new System.Collections.Generic.Dictionary<AnimalKind, string> { { AnimalKind.Ibex, "ibex" }, { AnimalKind.Macaque, "macaque" }, { AnimalKind.BlueMonkey, "blue_monkey" }, { AnimalKind.Monitor, "monitor" }, { AnimalKind.Nene, "nene" }, { AnimalKind.LuzonHornbill, "luzon_hornbill" }, { AnimalKind.MindanaoHornbill, "mindanao_hornbill" }, { AnimalKind.Chough, "chough" }, { AnimalKind.Raven, "raven" }, { AnimalKind.Hawk, "hawk" }, { AnimalKind.PhilippineEagle, "ph_eagle" }, { AnimalKind.GhostCrab, "ghost_crab" }, { AnimalKind.WaterMonitor, "water_monitor" }, { AnimalKind.NativeChicken, "chicken" }, { AnimalKind.Civet, "civet" }, { AnimalKind.SerpentEagle, "serpent_eagle" }, { AnimalKind.Goat, "goat" }, { AnimalKind.Sheep, "sheep" }, { AnimalKind.HerringGull, "herring_gull" }, { AnimalKind.Cat, "cat" }, { AnimalKind.YellowLeggedGull, "yl_gull" }, { AnimalKind.Cormorant, "cormorant" } }; // Batch 1 and batch 2 (Hills) file names
            var poses = new System.Collections.Generic.Dictionary<AnimalMove, string[]> { { AnimalMove.Walker, new[] { "walk", "graze", "lookup", "run", "nap" } }, { AnimalMove.Charger, new[] { "wait", "warn", "run", "graze", "lookup", "nap" } }, { AnimalMove.Swooper, new[] { "circle", "dive", "perch" } } }; // Poses each movement needs
            foreach (var pair in files) // Each new kind
            { // Opens one kind
                foreach (var pose in poses[AnimalNature.Move(pair.Key)]) Assert.IsTrue(System.IO.File.Exists($"Assets/Art/Level/Sprites/Animals/{pair.Value}_{pose}_00.png"), $"{pair.Value} {pose}"); // Its first picture of each pose
                Assert.IsTrue(System.IO.File.Exists($"Assets/Audio/sfx_{pair.Value}.wav"), pair.Value); // Its call
            } // Ends one kind
            foreach (var pose in new[] { "walk", "graze", "lookup", "nap" }) Assert.IsTrue(System.IO.File.Exists($"Assets/Art/Level/Sprites/Animals/water_buffalo_{pose}_00.png"), pose); // The water buffalo has the herd poses; it flees on its walk frames
        } // Ends the test
    } // Ends the class
} // Ends the tests
