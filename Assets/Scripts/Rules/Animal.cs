using System; // Gives Math

namespace LandGrand.Rules // Plain rules without Unity
{ // Opens the rules
    public enum AnimalKind { Deer, WildPig, Kite } // Which picture and sound the animal uses
    public enum AnimalMove { Walker, Charger, Swooper } // How the animal moves
    public enum AnimalPose { Walk, Wait, Warn, Run, Rest, Nap, Circle, Dive } // What the animal is doing now
    public enum AnimalTouch { None, Calmed, Push, Trap } // What a contact does to the explorer

    /// <summary>One animal placed in a level, between two points (D-082).</summary>
    public sealed class Animal // Layout data only; AnimalRun keeps the live state
    { // Opens the placement
        public AnimalKind Kind { get; } // The picture and sound
        public AnimalMove Move { get; } // The movement
        public float X0 { get; } // Left end of the path
        public float X1 { get; } // Right end of the path
        public bool Dangerous { get; } // True when a touch uses the trap rule instead of a push
        public float Phase { get; } // Seconds that shift a swooper's cycle

        public Animal(AnimalKind kind, AnimalMove move, float x0, float x1, bool dangerous = false, float phase = 0f) // Places the animal
        { // Opens the setup
            if (x1 <= x0) throw new ArgumentException("An animal path must go from left to right."); // Stops a wrong layout early
            Kind = kind; // Keeps the picture choice
            Move = move; // Keeps the movement
            X0 = x0; // Keeps the left end
            X1 = x1; // Keeps the right end
            Dangerous = dangerous; // Keeps the contact choice
            Phase = phase; // Keeps the time shift
        } // Ends the setup
    } // Ends the placement

    /// <summary>The live state of one animal: where it is, what it does, and what a touch means (D-082).</summary>
    public sealed class AnimalRun // One per animal and attempt
    { // Opens the live animal
        public const float GroundWidth = 24f; // Touch box width of a walker or charger
        public const float GroundHeight = 16f; // Touch box height of a walker or charger
        public const float WingWidth = 20f; // Touch box width of a swooper
        public const float WingHeight = 10f; // Touch box height of a swooper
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

        public Animal Animal { get; } // The placement
        public AnimalPose Pose { get; private set; } // What it does now
        public float X { get; private set; } // Middle of the animal
        public float Y { get; private set; } // Bottom for ground animals, middle for swoopers
        public int Facing { get; private set; } // 1 looks right, -1 looks left

        float poseTime; // Seconds in this pose
        float clock; // Seconds since the start, for the swooper
        float sincePush; // Seconds since this animal last pushed

        public AnimalRun(Animal animal) // Starts one animal
        { // Opens the setup
            Animal = animal; // Keeps the placement
            Reset(); // Goes to the starting point
        } // Ends the setup

        public bool ShadowShown => Animal.Move == AnimalMove.Swooper && CycleTime >= ShadowAt; // Warns before and during the dive
        public float ShadowX => (Animal.X0 + Animal.X1) / 2f; // The dive is lowest here
        float CycleTime => (clock + Animal.Phase) % SwoopCycle; // Time inside the swooper's cycle

        public void Reset() // Goes back to the start, for a new attempt or after a checkpoint return
        { // Opens the reset
            clock = 0f; // The flight starts again
            sincePush = PushRestSeconds; // Ready to push
            X = Animal.X1; // Ground animals start at the right end
            Y = 0f; // On the ground
            Facing = -1; // Looks toward the explorer, who comes from the left
            SetPose(Animal.Move == AnimalMove.Walker ? AnimalPose.Walk : AnimalPose.Wait); // Walkers move at once; chargers wait
            if (Animal.Move == AnimalMove.Swooper) Fly(); // Puts the swooper in the air
        } // Ends the reset

        public void Update(float seconds, float explorerX) // Moves the animal by one step of level time
        { // Opens the update
            clock += seconds; // Counts level time
            poseTime += seconds; // Counts this pose
            sincePush += seconds; // Counts the rest after a push
            if (Animal.Move == AnimalMove.Swooper) { Fly(); return; } // A swooper follows its cycle
            if (Pose == AnimalPose.Nap) { if (poseTime >= NapSeconds) SetPose(Animal.Move == AnimalMove.Walker ? AnimalPose.Walk : AnimalPose.Rest); return; } // Sleeps, then wakes up slowly
            if (Animal.Move == AnimalMove.Walker) Walk(WalkSpeed * seconds); // A walker never stops
            else Charge(seconds, explorerX); // A charger waits, warns, runs and rests
        } // Ends the update

        public AnimalTouch Touch(float feetX, float feetY, float bodyWidth, float bodyHeight, bool falling, float previousFeetY = float.NegativeInfinity) // Checks the explorer's body; the last height keeps a fast fall on a slow phone a landing
        { // Opens the contact check
            bool wings = Animal.Move == AnimalMove.Swooper; // Wings use the smaller box
            float width = wings ? WingWidth : GroundWidth; // Box width
            float bottom = wings ? Y - WingHeight / 2f : Y; // Box bottom
            float top = wings ? Y + WingHeight / 2f : Y + GroundHeight; // Box top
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
                    bool ahead = (explorerX - X) * Facing > 0f; // Only looks where it can run
                    if (ahead && Math.Abs(explorerX - X) <= NoticeDistance) SetPose(AnimalPose.Warn); // Saw the explorer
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

        void SetPose(AnimalPose pose) // Changes the pose and starts its time
        { // Opens the change
            Pose = pose; // The new pose
            poseTime = 0f; // Counts from zero
        } // Ends the change
    } // Ends the live animal
} // Ends the rules
