using LandGrand.Rules; // Gives the completion totals and landform choice
using TMPro; // Gives the three ending labels

namespace LandGrand // Holds the shared screens
{ // Opens the namespace
    public sealed class CompletionScreenController : PixelScreen // Shows the end of the four-landform trip
    { // Opens the ending screen
        public const string SceneName = "CompletionScreen"; // Shared scene name for both opening routes
        public TMP_Text stars, kinds, badges; // Earned and possible totals

        protected override void Awake() // Fills the totals when the ending opens
        { // Opens the screen setup
            base.Awake(); // Connects Back and the shared sounds
            var summary = CompletionSummary.For(GameProgress.Current); // Counts saved stars, kinds and badges
            stars.text = summary.StarsText; // Shows the star total
            kinds.text = summary.KindsText; // Shows the collection total
            badges.text = summary.BadgesText; // Shows the badge total
            GameSettings.MarkCompletionSeen(); // Remembers that this device opened the ending
        } // Ends the screen setup

        protected override void Back() // Handles the button and Android Back
        { // Opens the return route
            GameSession.Episode = Episode.Plateaus; // Keeps the final landform picked
            Leave("LandformMap"); // Goes back to the map
        } // Ends the return route
    } // Ends the ending screen
} // Ends the namespace
