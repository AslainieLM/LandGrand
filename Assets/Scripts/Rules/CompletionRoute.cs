namespace LandGrand.Rules // Holds the plain rules
{ // Opens the namespace
    public static class CompletionRoute // Chooses which ending actions are ready
    { // Opens the routes
        public static bool ShowsMessage(bool hasNext, bool complete) => !hasNext && complete; // Only the completed final landform uses this line
        public static bool ShowsEndingButton(bool hasNext, bool complete, bool fromBook) => fromBook && ShowsMessage(hasNext, complete); // Lets the book reopen the ending
        public static bool OpensEnding(bool hasNext, bool complete, bool seen) => !seen && ShowsMessage(hasNext, complete); // Sends the first finish through the ending
        public static bool OpensFinalDescription(LevelData level, bool complete, bool seen) // Checks the last result before the first ending
            => level.Difficulty == Difficulty.Hard && level.Number == PlayerProgress.LevelCount(level.Difficulty) // Only the last trail of the final difficulty
            && OpensEnding(PlayerProgress.NextEpisodeFor(level.Episode).HasValue, complete, seen); // Requires the last landform and an unseen ending
    } // Ends the routes
} // Ends the namespace
