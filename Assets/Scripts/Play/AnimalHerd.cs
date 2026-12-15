using System; // Gives Serializable
using System.Linq; // Gives All and FirstOrDefault
using LandGrand.Rules; // Reads the animal rules
using UnityEngine; // Uses sprites, sounds and colours

namespace LandGrand.Play // Level play scripts live here
{ // Opens the play code
    /// <summary>Moves and draws a level's animals, and gives their pushes, traps and bounces to the explorer (D-082).</summary>
    public sealed class AnimalHerd : MonoBehaviour // One optional part keeps every animal in the level
    { // Opens the herd
        [Serializable] public sealed class PosePictures // The frames of one animal kind in one pose
        { // Opens the picture set
            public AnimalKind kind; // Which animal
            public AnimalPose pose; // Which pose
            public Sprite[] frames; // The pictures, shown in a loop
            public float frameSeconds = 0.15f; // Time for each picture
        } // Ends the picture set

        [Serializable] public sealed class Voice // The call of one animal kind
        { // Opens the voice
            public AnimalKind kind; // Which animal
            public AudioClip call; // Its sound
        } // Ends the voice

        public SpriteRenderer[] views; // One picture per animal, in layout order
        public SpriteRenderer[] shadows; // One dive shadow per animal; ground animals have none
        public PickupSpot[] perchSpots; // The hidden pickup each bird lands on; empty for the other animals (D-087)
        public PosePictures[] pictures; // Every pose of every animal in this level
        public Voice[] voices; // One call per animal kind in this level
        public AudioClip bounceSound; // Played when the explorer lands on an animal

        const float HearingPixels = 260f; // A warning call is heard from this near
        const float CallVolume = 0.8f; // Keeps the calls under the trap sound
        const float BlinkSeconds = 0.05f; // Blinks the explorer during a push

        LevelController level; // Gives the explorer and the sound player
        AnimalRun[] runs; // The live rule of each animal
        float lastNow; // Level time at the last frame
        float lastFeetY; // Feet height at the last frame, to see a fall
        bool trapped; // A dangerous animal touched the explorer
        bool wasRespawning; // The explorer was being sent back last frame
        bool wasGrounded = true; // The explorer stood on the ground last frame, to hear a landing (D-087)
        bool flashing; // True while this part owns the explorer's colour
        Color bodyColor; // The explorer's colour before the blink

        internal bool IsBuilt => views != null && shadows != null && views.Length == shadows.Length && perchSpots != null && perchSpots.Length == views.Length && views.All(v => v != null) && pictures != null && pictures.All(p => p.frames != null && p.frames.Length > 0 && p.frames.All(f => f != null)) && voices != null && voices.All(v => v.call != null) && bounceSound != null; // False for an old or broken scene

        void Start() // Starts the animals once the attempt is ready
        { // Opens the setup
            var owner = GetComponent<LevelController>(); // Finds this level's controller
            if (owner == null || owner.Run == null) return; // The controller handles an old scene
            var animals = owner.Run.Level.Layout.Animals; // The placed animals
            if (!IsBuilt || views.Length != animals.Count) // Checks the scene against the layout
            { // Opens the missing-part message
                Debug.LogError("The animals are missing their pictures or sounds. Run LandGrand > Build Levels."); // Gives the repair command
                return; // Waits for a rebuilt scene
            } // Ends the missing-part check
            level = owner; // Saves this attempt
            runs = animals.Select(a => new AnimalRun(a)).ToArray(); // One live rule per animal
            lastFeetY = level.explorer.Position.y; // No fall yet
        } // Ends the setup

        internal bool TakeTrap() // Tells the hazard part once that a dangerous animal touched the explorer
        { // Opens the answer
            bool answer = trapped; // Keeps the news
            trapped = false; // Counts it once
            return answer; // Gives the news
        } // Ends the answer

        void LateUpdate() // Moves the animals and checks contact after the explorer moved
        { // Opens the frame
            if (level == null || level.Run.IsPaused || level.Run.Outcome != RunOutcome.Playing) return; // Everything waits with the game
            var explorer = level.explorer; // The explorer
            var feet = explorer.Position; // The middle of the feet
            bool respawning = level.hazards.Respawning; // The explorer is being sent back
            if (wasRespawning && !respawning) foreach (var run in runs) run.Reset(); // Every animal starts again after a return
            wasRespawning = respawning; // Remembers for the next frame
            float seconds = LevelClock.Now - lastNow; // Level time since the last frame
            lastNow = LevelClock.Now; // Remembers for the next frame
            bool falling = feet.y < lastFeetY; // The feet came down in this frame
            for (int i = 0; i < runs.Length; i++) // Each animal
            { // Opens one animal
                var poseBefore = runs[i].Pose; // To hear the start of a warning
                bool shadowBefore = runs[i].ShadowShown; // To hear the start of a dive warning
                runs[i].Update(seconds, feet.x); // Moves it
                bool warns = (runs[i].Pose == AnimalPose.Warn && poseBefore != AnimalPose.Warn) || (runs[i].ShadowShown && !shadowBefore); // A warning began now
                if (warns && Mathf.Abs(runs[i].X - feet.x) < HearingPixels) Call(runs[i]); // Calls only when near
                if (!respawning && !explorer.Frozen) Meet(runs[i], explorer, feet, falling); // Checks contact while playing
                Draw(i); // Shows it
                if (perchSpots[i] != null) perchSpots[i].Revealed = runs[i].Perched; // The bird on a hidden pickup shows it (D-087)
            } // Ends one animal
            lastFeetY = explorer.Position.y; // Remembers for the next frame
            if (explorer.Grounded && !wasGrounded && !respawning) foreach (var run in runs) run.Startle(explorer.Position.x); // A landing scares shy animals near it (D-087)
            wasGrounded = explorer.Grounded; // Remembers for the next frame
            Blink(explorer); // Shows or ends the push blink
        } // Ends the frame

        void Meet(AnimalRun run, ExplorerMotor explorer, Vector2 feet, bool falling) // Gives one contact to the explorer
        { // Opens the contact
            switch (run.Touch(feet.x, feet.y, explorer.size.x, explorer.size.y, falling, lastFeetY)) // Asks the rule
            { // Opens the answers
                case AnimalTouch.Calmed: // Landed on its back
                    explorer.Launch(AnimalRun.BounceSpeed); // Bounces up with a double jump ready
                    level.PlaySfx(bounceSound, CallVolume); // Plays the bounce
                    break; // Done
                case AnimalTouch.Push: // Bumped into a gentle animal
                    explorer.Push(feet.x < run.X ? -1 : 1, run.Animal.PushDistance / AnimalRun.PushSeconds, AnimalRun.PushSeconds); // Knocks the explorer away from it; a bat pushes less (D-087)
                    if (!flashing) bodyColor = explorer.body.color; // Saves the colour to restore
                    flashing = true; // Starts the blink
                    Call(run); // Plays its call
                    break; // Done
                case AnimalTouch.Trap: // Touched a dangerous animal
                    trapped = true; // The hazard part sends the explorer back
                    break; // Done
            } // Ends the answers
        } // Ends the contact

        void Call(AnimalRun run) // Plays the call of this animal
        { // Opens the call
            var voice = voices.FirstOrDefault(v => v.kind == run.Animal.Kind); // Finds its sound
            if (voice != null) level.PlaySfx(voice.call, CallVolume); // Plays it
        } // Ends the call

        void Draw(int i) // Shows one animal on whole pixels
        { // Opens the drawing
            var run = runs[i]; // The live rule
            var set = PicturesFor(run.Animal.Kind, run.Pose); // Its frames
            var view = views[i]; // Its picture
            if (set != null) view.sprite = set.frames[(int)(LevelClock.Now / set.frameSeconds) % set.frames.Length]; // Picks the frame
            float lift = run.Flies ? 0f : view.sprite.rect.height / 2f; // Ground animals stand on their feet; flying ones are drawn by their middle
            view.transform.position = LevelGeometry.ToWorld(Mathf.Round(run.X), Mathf.Round(run.Y) + lift); // Draws it on whole pixels
            view.flipX = run.Facing > 0; // The pictures face left
            if (shadows[i] != null) shadows[i].enabled = run.ShadowShown; // Warns of the dive
        } // Ends the drawing

        PosePictures PicturesFor(AnimalKind kind, AnimalPose pose) // Finds the frames of one pose
        { // Opens the search
            foreach (var set in pictures) if (set.kind == kind && set.pose == pose) return set; // A simple search makes no garbage
            return null; // Keeps the old picture
        } // Ends the search

        void Blink(ExplorerMotor explorer) // Blinks the explorer during a push
        { // Opens the blink
            if (!flashing) return; // No push from an animal
            bool active = explorer.BatPushActive; // The push still moves the explorer
            var color = bodyColor; // Keeps the explorer's own colour
            if (active && Mathf.FloorToInt(LevelClock.Now / BlinkSeconds) % 2 == 0) color.a *= 0.4f; // Dims every second blink
            explorer.body.color = color; // Shows it, or restores the colour at the end
            flashing = active; // Ends with the push
        } // Ends the blink
    } // Ends the herd
} // Ends the play code
