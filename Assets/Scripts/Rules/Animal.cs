using System.Collections.Generic; // Gives Dictionary for the species table (D-087)
using System; // Gives Math

namespace LandGrand.Rules // Plain rules without Unity
{ // Opens the rules
    public enum AnimalKind { Deer, WildPig, Kite, Bat, Wildebeest, Cattle, Horse, Llama, Gelada, Yak, Ibex, Macaque, BlueMonkey, Monitor, Nene, LuzonHornbill, MindanaoHornbill, Chough, Raven, Hawk, PhilippineEagle, GhostCrab, WaterMonitor, NativeChicken, Civet, SerpentEagle, Goat, WaterBuffalo, Sheep, HerringGull, Cat, YellowLeggedGull, Cormorant } // Which picture and sound the animal uses; Bat to Yak are the old bats and herds, Ibex to PhilippineEagle the Mountains species, GhostCrab onward the Hills species (D-087)

    /// <summary>What each animal kind is by nature: how it moves, whether it is dangerous, and whether it is rare and only dodged (D-087).</summary>
    public static class AnimalNature // Species data, so levels and play scripts never branch on a kind (D-061)
    { // Opens the table
        static readonly Dictionary<AnimalKind, (AnimalMove move, bool dangerous, bool rare)> table = new Dictionary<AnimalKind, (AnimalMove, bool, bool)> // One row per kind
        { // Opens the rows
            { AnimalKind.Deer, (AnimalMove.Walker, false, false) }, // Gentle walker
            { AnimalKind.WildPig, (AnimalMove.Charger, true, false) }, // Dangerous charger
            { AnimalKind.Kite, (AnimalMove.Swooper, false, false) }, // Gentle diving bird
            { AnimalKind.Bat, (AnimalMove.Flitter, false, false) }, // Gentle low loop
            { AnimalKind.Wildebeest, (AnimalMove.Walker, false, false) }, // Herd walker
            { AnimalKind.Cattle, (AnimalMove.Walker, false, false) }, // Herd walker
            { AnimalKind.Horse, (AnimalMove.Walker, false, false) }, // Herd walker
            { AnimalKind.Llama, (AnimalMove.Walker, false, false) }, // Herd walker
            { AnimalKind.Gelada, (AnimalMove.Walker, false, false) }, // Herd walker
            { AnimalKind.Yak, (AnimalMove.Walker, false, false) }, // Herd walker
            { AnimalKind.Ibex, (AnimalMove.Walker, false, false) }, // Gentle walker, Matterhorn
            { AnimalKind.Macaque, (AnimalMove.Walker, false, false) }, // Gentle walker, Matutum and Hamiguitan
            { AnimalKind.BlueMonkey, (AnimalMove.Walker, false, false) }, // Gentle walker, Kilimanjaro
            { AnimalKind.Monitor, (AnimalMove.Charger, true, false) }, // Dangerous charger, Sierra Madre
            { AnimalKind.Nene, (AnimalMove.Walker, false, false) }, // Gentle walker, Mauna Kea
            { AnimalKind.LuzonHornbill, (AnimalMove.Swooper, false, false) }, // Gentle diving bird, Sierra Madre
            { AnimalKind.MindanaoHornbill, (AnimalMove.Swooper, false, false) }, // Gentle diving bird, Hamiguitan
            { AnimalKind.Chough, (AnimalMove.Swooper, false, false) }, // Gentle diving bird, Matterhorn
            { AnimalKind.Raven, (AnimalMove.Swooper, false, false) }, // Gentle diving bird, Kilimanjaro
            { AnimalKind.Hawk, (AnimalMove.Swooper, false, false) }, // Gentle diving bird, Mauna Kea
            { AnimalKind.PhilippineEagle, (AnimalMove.Swooper, false, true) }, // Rare: only dodged, Kitanglad
            { AnimalKind.GhostCrab, (AnimalMove.Walker, false, false) }, // Gentle walker, Hundred Islands
            { AnimalKind.WaterMonitor, (AnimalMove.Charger, true, false) }, // Dangerous charger, Pagsanjan
            { AnimalKind.NativeChicken, (AnimalMove.Walker, false, false) }, // Gentle walker, Banaue
            { AnimalKind.Civet, (AnimalMove.Walker, false, false) }, // Gentle walker, Corella
            { AnimalKind.SerpentEagle, (AnimalMove.Swooper, false, false) }, // Gentle diving bird, Corella
            { AnimalKind.Goat, (AnimalMove.Charger, true, false) }, // Dangerous charger, Antipolo
            { AnimalKind.WaterBuffalo, (AnimalMove.Walker, false, false) }, // Gentle herd walker, Pililla and Guilin
            { AnimalKind.Sheep, (AnimalMove.Walker, false, false) }, // Gentle walker, Clew Bay
            { AnimalKind.HerringGull, (AnimalMove.Swooper, false, false) }, // Gentle diving bird, Clew Bay
            { AnimalKind.Cat, (AnimalMove.Walker, false, false) }, // Gentle walker, Rome
            { AnimalKind.YellowLeggedGull, (AnimalMove.Swooper, false, false) }, // Gentle diving bird, Rome
            { AnimalKind.Cormorant, (AnimalMove.Swooper, false, false) }, // Gentle diving bird, Guilin
        }; // Ends the rows

        public static AnimalMove Move(AnimalKind kind) => table[kind].move; // How it moves
        public static bool Dangerous(AnimalKind kind) => table[kind].dangerous; // True when touching it sends the explorer back
        public static bool Rare(AnimalKind kind) => table[kind].rare; // True when it is only dodged, never landed on
        public static bool Known(AnimalKind kind) => table.ContainsKey(kind); // True when the kind has a row
    } // Ends the table
    public enum AnimalMove { Walker, Charger, Swooper, Flitter } // How the animal moves; Flitter is the bat's low loop (D-087)
    public enum AnimalPose { Walk, Wait, Warn, Run, Rest, Nap, Circle, Dive, Graze, LookUp, Perch } // What the animal is doing now; Graze, LookUp and Perch added for D-087
    public enum AnimalTouch { None, Calmed, Push, Trap } // What a contact does to the explorer
    public enum AnimalReaction { Shy, Wary } // Shy animals flee and follow; wary animals only look up (D-087)

    /// <summary>One animal placed in a level, between two points (D-082).</summary>
    public sealed class Animal // Layout data only; AnimalRun keeps the live state
    { // Opens the placement
        public AnimalKind Kind { get; } // The picture and sound
        public AnimalMove Move { get; } // The movement
        public float X0 { get; } // Left end of the path
        public float X1 { get; } // Right end of the path
        public bool Dangerous { get; } // True when a touch uses the trap rule instead of a push
        public float Phase { get; } // Seconds that shift a swooper's cycle
        public AnimalReaction Reaction { get; } // How it reacts to the explorer (D-087)
        public float FlyY { get; } // Middle height of a flitter's loop (D-087)
        public float RadiusY { get; } // Up-and-down size of a flitter's loop
        public float Period { get; } // Seconds for one flitter loop
        public float PushDistance { get; } // Pixels a push moves the explorer: 40 for most animals, 24 for a bat
        public Spot? Perch { get; } // A gentle bird lands here between dives, on a hidden pickup (D-087)

        public Animal(AnimalKind kind, AnimalMove move, float x0, float x1, bool dangerous = false, float phase = 0f, AnimalReaction? reaction = null, Spot? perch = null) // Places the animal; dangerous animals are wary unless the data says otherwise
        { // Opens the setup
            if (x1 <= x0) throw new ArgumentException("An animal path must go from left to right."); // Stops a wrong layout early
            Kind = kind; // Keeps the picture choice
            Move = move; // Keeps the movement
            X0 = x0; // Keeps the left end
            X1 = x1; // Keeps the right end
            Dangerous = dangerous; // Keeps the contact choice
            Phase = phase; // Keeps the time shift
            Reaction = reaction ?? (dangerous ? AnimalReaction.Wary : AnimalReaction.Shy); // Keeps the reaction
            PushDistance = AnimalRun.PushDistance; // The usual push
            if (perch.HasValue && (move != AnimalMove.Swooper || dangerous)) throw new ArgumentException("Only a gentle swooper can perch."); // Stops a wrong layout early
            Perch = perch; // Keeps the perch
        } // Ends the setup

        Animal(AnimalKind kind, float x, float y, float radiusX, float radiusY, float period, float phase) : this(kind, AnimalMove.Flitter, x - radiusX, x + radiusX, false, phase) // A gentle flitter on a small loop
        { // Opens the loop setup
            if (period <= 0f) throw new ArgumentException("A flitter needs a loop time."); // Stops a wrong layout early
            FlyY = y; // Keeps the middle height
            RadiusY = radiusY; // Keeps the up-and-down size
            Period = period; // Keeps the loop time
            PushDistance = FlitterPush; // A bat pushes less
        } // Ends the setup

        public const float FlitterPush = 24f; // A bat pushes 24 px, as before (D-087)

        /// <summary>A gentle animal that flies a small loop around (x, y), like the old bats (D-087).</summary>
        public static Animal Flitter(AnimalKind kind, float x, float y, float radiusX, float radiusY, float period, float phase) => new Animal(kind, x, y, radiusX, radiusY, period, phase); // Places the loop

        /// <summary>A gentle walker that grazes on a path 48 px each side of x, like the old herds (D-087).</summary>
        /// <summary>An animal placed by its kind's nature from the species table (D-087).</summary>
        public static Animal Of(AnimalKind kind, float x0, float x1, float phase = 0f, Spot? perch = null) => new Animal(kind, AnimalNature.Move(kind), x0, x1, AnimalNature.Dangerous(kind), phase, perch: perch); // Movement and danger come from the table

        public static Animal Herd(AnimalKind kind, float x) => new Animal(kind, AnimalMove.Walker, x - HerdReach, x + HerdReach); // Places the walk

        public const float HerdReach = 48f; // A herd walks this far each side of its middle
    } // Ends the placement

    /// <summary>The live state of one animal: where it is, what it does, and what a touch means (D-082).</summary>
    public sealed class AnimalRun // One per animal and attempt
    { // Opens the live animal
        public const float GroundWidth = 24f; // Touch box width of a walker or charger
        public const float GroundHeight = 16f; // Touch box height of a walker or charger
        public const float WingWidth = 20f; // Touch box width of a swooper
        public const float WingHeight = 10f; // Touch box height of a swooper
        public const float FlitterWidth = 16f; // Touch box width of a flitter, as the old bat (D-087)
        public const float FlitterHeight = 12f; // Touch box height of a flitter
        public const float WalkSpeed = 30f; // Pixels per second for a walker
        public const float RunSpeed = 120f; // Pixels per second for a charger
        public const float NoticeDistance = 130f; // A charger sees the explorer from here
        public const float WarnSeconds = 0.6f; // A charger paws the ground this long
        public const float RestSeconds = 1.5f; // A charger rests this long after a run
        public const float NapSeconds = 4f; // A calmed animal sleeps this long
        public const float PushDistance = 40f; // Pixels the explorer is knocked back
        public const float PushSeconds = 0.2f; // Time the knock-back lasts
        public const float PushRestSeconds = 1f; // Time before the same animal can push again
        public const float BounceSpeed = 320f; // Upward speed after landing on an animal
        public const float LandingDepth = 8f; // Feet this far below the back still count as a landing
        public const float SwoopCycle = 4f; // Seconds from one dive to the next
        public const float ShadowAt = 2.2f; // The warning shadow shows from here
        public const float DiveAt = 3f; // The dive starts here
        public const float CircleHeight = 120f; // Height of the circling flight
        public const float DiveHeight = 16f; // Lowest height of the dive
        public const float PerchDownSeconds = 1.5f; // A perching bird glides this long down to its perch (D-087)
        public const float PerchSitSeconds = 2.5f; // It sits on the hidden pickup this long
        public const float PerchUpSeconds = 1.5f; // It flies this long back up to its circle
        public const float PerchCycle = PerchDownSeconds + PerchSitSeconds + PerchUpSeconds; // The perch part that follows each dive
        public const float PerchLift = 30f; // A sitting bird's middle is this high above the pickup's bottom, so the pickup shows below it
        public const float SeeDistance = 160f; // An animal looks up when the explorer comes this near (D-087)
        public const float LookSeconds = 0.6f; // It stands and looks this long before it goes on
        public const float StartleDistance = 80f; // A landing this near makes a shy animal flee
        public const float FleeBackSeconds = 3f; // A fled animal waits this long, then walks back
        public const float StillSeconds = 2f; // A shy animal follows after the explorer stands still this long
        public const float FollowGap = 60f; // A following animal never comes nearer than this
        public const float WalkBeforeGraze = 3f; // A walker walks this long, then grazes
        public const float GrazeSeconds = 2f; // A walker grazes this long, then walks again

        public Animal Animal { get; } // The placement
        public AnimalPose Pose { get; private set; } // What it does now
        public float X { get; private set; } // Middle of the animal
        public float Y { get; private set; } // Bottom for ground animals, middle for swoopers
        public int Facing { get; private set; } // 1 looks right, -1 looks left

        float poseTime; // Seconds in this pose
        float clock; // Seconds since the start, for the swooper
        float sincePush; // Seconds since this animal last pushed
        float stillTime; // Seconds the explorer has stood still
        float lastExplorerX = float.NaN; // The explorer's place in the last step
        bool noticed; // The animal has looked up at the explorer who is near now

        public AnimalRun(Animal animal) // Starts one animal
        { // Opens the setup
            Animal = animal; // Keeps the placement
            Reset(); // Goes to the starting point
        } // Ends the setup

        public bool ShadowShown => Animal.Move == AnimalMove.Swooper && CycleTime >= ShadowAt && CycleTime < SwoopCycle; // Warns before and during the dive, never in the perch part
        public bool Flies => Animal.Move == AnimalMove.Swooper || Animal.Move == AnimalMove.Flitter; // Flying animals are drawn by their middle and cannot be landed on
        public float ShadowX => (Animal.X0 + Animal.X1) / 2f; // The dive is lowest here
        float CycleTime => (clock + Animal.Phase) % (Animal.Perch.HasValue ? SwoopCycle + PerchCycle : SwoopCycle); // Time inside the swooper's cycle; a perching bird adds the perch part
        public bool Perched => Pose == AnimalPose.Perch; // True while a bird sits on its hidden pickup (D-087)
        bool Perching => Animal.Perch.HasValue && CycleTime >= SwoopCycle; // In the perch part, a bird never touches the explorer

        public void Reset() // Goes back to the start, for a new attempt or after a checkpoint return
        { // Opens the reset
            clock = 0f; // The flight starts again
            sincePush = PushRestSeconds; // Ready to push
            stillTime = 0f; // The explorer has not stood still yet
            lastExplorerX = float.NaN; // No place seen yet
            noticed = false; // Has not looked up yet
            X = Animal.X1; // Ground animals start at the right end
            Y = 0f; // On the ground
            Facing = -1; // Looks toward the explorer, who comes from the left
            SetPose(Animal.Move == AnimalMove.Walker ? AnimalPose.Walk : AnimalPose.Wait); // Walkers move at once; chargers wait
            if (Animal.Move == AnimalMove.Swooper) Fly(); // Puts the swooper in the air
            if (Animal.Move == AnimalMove.Flitter) Loop(); // Puts the flitter on its loop
        } // Ends the reset

        public void Update(float seconds, float explorerX) // Moves the animal by one step of level time
        { // Opens the update
            clock += seconds; // Counts level time
            poseTime += seconds; // Counts this pose
            sincePush += seconds; // Counts the rest after a push
            if (Animal.Move == AnimalMove.Swooper) { Fly(); return; } // A swooper follows its cycle
            if (Animal.Move == AnimalMove.Flitter) { Loop(); return; } // A flitter follows its loop
            stillTime = Math.Abs(explorerX - lastExplorerX) < 0.01f ? stillTime + seconds : 0f; // Counts how long the explorer has stood still
            lastExplorerX = explorerX; // Remembers for the next step
            if (Pose == AnimalPose.Nap) { if (poseTime >= NapSeconds) SetPose(Animal.Move == AnimalMove.Walker ? AnimalPose.Walk : AnimalPose.Rest); return; } // Sleeps, then wakes up slowly
            if (Animal.Move == AnimalMove.Walker) Roam(seconds, explorerX); // A walker walks, grazes, looks up, follows and flees
            else Charge(seconds, explorerX); // A charger grazes, warns, runs and rests
        } // Ends the update

        public AnimalTouch Touch(float feetX, float feetY, float bodyWidth, float bodyHeight, bool falling, float previousFeetY = float.NegativeInfinity) // Checks the explorer's body; the last height keeps a fast fall on a slow phone a landing
        { // Opens the contact check
            if (Perching) return AnimalTouch.None; // A bird on its way to its perch, or sitting there, is harmless (D-087)
            bool wings = Flies; // Flying animals use a box around their middle
            bool flitter = Animal.Move == AnimalMove.Flitter; // The bat's box is a little bigger
            float width = flitter ? FlitterWidth : wings ? WingWidth : GroundWidth; // Box width
            float half = (flitter ? FlitterHeight : WingHeight) / 2f; // Half the flying box height
            float bottom = wings ? Y - half : Y; // Box bottom
            float top = wings ? Y + half : Y + GroundHeight; // Box top
            if (Math.Abs(feetX - X) >= (bodyWidth + width) / 2f || feetY >= top || feetY + bodyHeight <= bottom) return AnimalTouch.None; // No overlap
            if (!wings && falling && Math.Max(feetY, previousFeetY) >= top - LandingDepth) // Feet came down on its back
            { // Opens the calm
                SetPose(AnimalPose.Nap); // It lies down to sleep
                return AnimalTouch.Calmed; // The explorer bounces
            } // Ends the calm
            if (Pose == AnimalPose.Nap) return AnimalTouch.None; // A sleeping animal is safe
            if (Animal.Dangerous) return AnimalTouch.Trap; // Uses the checkpoint rule
            if (sincePush < PushRestSeconds) return AnimalTouch.None; // Pushed a moment ago
            sincePush = 0f; // Starts the rest
            return AnimalTouch.Push; // Knocks the explorer back
        } // Ends the contact check

        /// <summary>The explorer landed from a jump at this place. A shy walker near it runs to the far end of its path, waits, then walks back (D-087).</summary>
        public void Startle(float landX) // Called once per landing
        { // Opens the startle
            if (Animal.Move != AnimalMove.Walker || Animal.Reaction != AnimalReaction.Shy) return; // Only shy walkers flee
            if (Pose == AnimalPose.Nap || Pose == AnimalPose.Run) return; // A sleeping or running animal does not start again
            if (Math.Abs(landX - X) > StartleDistance) return; // Too far away to be scared
            Facing = landX < X ? 1 : -1; // Runs away from the landing
            SetPose(AnimalPose.Run); // Starts to flee
        } // Ends the startle

        void Roam(float seconds, float explorerX) // Runs a walker's poses (D-087)
        { // Opens the roam
            if (Pose == AnimalPose.Run) // Fleeing
            { // Opens the flight
                int before = Facing; // Direction of the flight
                Walk(RunSpeed * seconds); // Runs; Walk turns at the end
                if (Facing != before) SetPose(AnimalPose.Rest); // Reached the far end
                return; // Done
            } // Ends the flight
            if (Pose == AnimalPose.Rest) { if (poseTime >= FleeBackSeconds) SetPose(AnimalPose.Walk); return; } // Waits, then walks back
            bool near = Math.Abs(explorerX - X) <= SeeDistance; // The explorer is close enough to see
            if (!near) noticed = false; // Looks up again next time the explorer comes
            else if (!noticed) // The explorer just came near
            { // Opens the look
                noticed = true; // Looks only once each time
                Facing = explorerX < X ? -1 : 1; // Turns toward the explorer
                SetPose(AnimalPose.LookUp); // Stands and looks
                return; // Done
            } // Ends the look
            if (near && Animal.Reaction == AnimalReaction.Shy && stillTime >= StillSeconds) { Follow(seconds, explorerX); return; } // Comes closer to a quiet explorer
            switch (Pose) // What it does now
            { // Opens the poses
                case AnimalPose.LookUp: // Looking at the explorer
                    if (poseTime >= LookSeconds) SetPose(AnimalPose.Walk); // Goes on walking
                    break; // Done
                case AnimalPose.Graze: // Eating
                    if (poseTime >= GrazeSeconds) SetPose(AnimalPose.Walk); // Walks again
                    break; // Done
                default: // Walking
                    if (Pose != AnimalPose.Walk) SetPose(AnimalPose.Walk); // Any other pose becomes a walk
                    Walk(WalkSpeed * seconds); // Moves
                    if (poseTime >= WalkBeforeGraze) SetPose(AnimalPose.Graze); // Stops to eat
                    break; // Done
            } // Ends the poses
        } // Ends the roam

        void Follow(float seconds, float explorerX) // Walks toward a quiet explorer but keeps a gap, only on its own path
        { // Opens the follow
            float gap = explorerX - X; // Distance and side
            Facing = gap < 0f ? -1 : 1; // Looks at the explorer
            float room = Math.Abs(gap) - FollowGap; // How far it may still come
            if (room <= 0f) { if (Pose != AnimalPose.LookUp) SetPose(AnimalPose.LookUp); return; } // Close enough: stands and looks
            if (Pose != AnimalPose.Walk) SetPose(AnimalPose.Walk); // Walks toward the explorer
            X = Math.Min(Animal.X1, Math.Max(Animal.X0, X + Facing * Math.Min(room, WalkSpeed * seconds))); // Steps closer, never off its path
        } // Ends the follow

        void Walk(float step) // Moves along the path and turns at the ends
        { // Opens the walk
            X += Facing * step; // Moves
            if (X <= Animal.X0) { X = Animal.X0; Facing = 1; } // Turns at the left end
            else if (X >= Animal.X1) { X = Animal.X1; Facing = -1; } // Turns at the right end
        } // Ends the walk

        void Charge(float seconds, float explorerX) // Runs the charger's four poses
        { // Opens the charge
            switch (Pose) // What it does now
            { // Opens the poses
                case AnimalPose.Wait: // Looks for the explorer
                case AnimalPose.Graze: // Eats while the explorer is far (D-087)
                case AnimalPose.LookUp: // Looks at the explorer who is near (D-087)
                    bool ahead = (explorerX - X) * Facing > 0f; // Only looks where it can run
                    if (ahead && Math.Abs(explorerX - X) <= NoticeDistance) { SetPose(AnimalPose.Warn); break; } // Saw the explorer
                    var waiting = Math.Abs(explorerX - X) <= SeeDistance ? AnimalPose.LookUp : AnimalPose.Graze; // Looks up when near, eats when far
                    if (Pose != waiting) SetPose(waiting); // Changes only when needed
                    break; // Done
                case AnimalPose.Warn: // Paws the ground
                    if (poseTime >= WarnSeconds) SetPose(AnimalPose.Run); // Starts the run
                    break; // Done
                case AnimalPose.Run: // Runs to the other end
                    int before = Facing; // Direction of this run
                    Walk(RunSpeed * seconds); // Moves; Walk turns at the end
                    if (Facing != before) SetPose(AnimalPose.Rest); // Reached the end
                    break; // Done
                default: // Rests
                    if (poseTime >= RestSeconds) SetPose(AnimalPose.Wait); // Ready again
                    break; // Done
            } // Ends the poses
        } // Ends the charge

        void Fly() // Places the swooper from its cycle time
        { // Opens the flight
            float t = CycleTime; // Time in this cycle
            if (t >= SwoopCycle) { PerchFlight(t - SwoopCycle); return; } // The perch part (D-087)
            float middle = (Animal.X0 + Animal.X1) / 2f; // Middle of the dive
            float half = (Animal.X1 - Animal.X0) / 2f; // Half of the dive length
            if (t < DiveAt) // Circling high
            { // Opens the circle
                double angle = Math.PI * 2d * t / DiveAt; // One full circle before each dive
                X = middle + half * (float)Math.Cos(angle); // Starts and ends at the right end
                Y = CircleHeight + 10f * (float)Math.Sin(angle); // A flat oval
                Facing = Math.Sin(angle) > 0d ? -1 : 1; // Looks along the circle
                if (Pose != AnimalPose.Circle) SetPose(AnimalPose.Circle); // Spread wings
                return; // Done
            } // Ends the circle
            float part = (t - DiveAt) / (SwoopCycle - DiveAt); // 0 at the start of the dive, 1 at its end
            X = part < 1f ? Animal.X1 - 2f * half * part : Animal.X0; // Flies from right to left
            Y = CircleHeight - (CircleHeight - DiveHeight) * (float)Math.Sin(Math.PI * part); // Down, then up again
            Facing = -1; // Looks left
            if (Pose != AnimalPose.Dive) SetPose(AnimalPose.Dive); // Folded wings
        } // Ends the flight

        void PerchFlight(float t) // Glides down to the perch, sits, then flies back up to the circle (D-087)
        { // Opens the perch flight
            var perch = Animal.Perch.Value; // The hidden pickup's place
            float sitX = perch.X, sitY = perch.Y + PerchLift; // Where the bird sits
            if (t < PerchDownSeconds) // Gliding down from the end of the dive
            { // Opens the glide
                float part = t / PerchDownSeconds; // 0 at the start, 1 at the perch
                X = Animal.X0 + (sitX - Animal.X0) * part; // Moves along
                Y = CircleHeight + (sitY - CircleHeight) * part; // Comes down
                Facing = sitX < Animal.X0 ? -1 : 1; // Looks where it flies
                if (Pose != AnimalPose.Circle) SetPose(AnimalPose.Circle); // Flaps
                return; // Done
            } // Ends the glide
            if (t < PerchDownSeconds + PerchSitSeconds) // Sitting on the pickup
            { // Opens the sit
                X = sitX; // On the pickup
                Y = sitY; // Above it
                if (Pose != AnimalPose.Perch) SetPose(AnimalPose.Perch); // Folds its wings
                return; // Done
            } // Ends the sit
            float back = (t - PerchDownSeconds - PerchSitSeconds) / PerchUpSeconds; // 0 on the perch, 1 back at the circle
            X = sitX + (Animal.X1 - sitX) * back; // Flies back to where the circle starts
            Y = sitY + (CircleHeight - sitY) * back; // Climbs
            Facing = Animal.X1 < sitX ? -1 : 1; // Looks where it flies
            if (Pose != AnimalPose.Circle) SetPose(AnimalPose.Circle); // Flaps
        } // Ends the perch flight

        void Loop() // Places the flitter on its loop from the level time, as the old bat rule did (D-087)
        { // Opens the loop
            double angle = 2d * Math.PI * ((clock + Animal.Phase) % Animal.Period) / Animal.Period; // Time turned into an angle
            float middle = (Animal.X0 + Animal.X1) / 2f; // Middle of the loop
            float radiusX = (Animal.X1 - Animal.X0) / 2f; // Sideways size
            X = middle + radiusX * (float)Math.Cos(angle); // Sideways place
            Y = Animal.FlyY + Animal.RadiusY * (float)Math.Sin(angle); // Height
            Facing = Math.Sin(angle) > 0d ? -1 : 1; // Looks the way it flies
            if (Pose != AnimalPose.Circle) SetPose(AnimalPose.Circle); // Flaps its wings
        } // Ends the loop

        void SetPose(AnimalPose pose) // Changes the pose and starts its time
        { // Opens the change
            Pose = pose; // The new pose
            poseTime = 0f; // Counts from zero
        } // Ends the change
    } // Ends the live animal
} // Ends the rules
