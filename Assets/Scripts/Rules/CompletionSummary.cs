using System; // Gives the list of landforms
using System.Linq; // Adds the stars for all landforms

namespace LandGrand.Rules // Keeps the ending totals in the plain rules
{ // Opens the namespace
    public readonly struct CompletionSummary // Holds the earned and possible totals
    { // Opens the ending totals
        public int Stars { get; } // Stars earned across all landforms
        public int MaxStars { get; } // Stars available across all landforms
        public int KindsFound { get; } // Known kinds found at least once
        public int TotalKinds { get; } // Number of kinds in the catalog
        public int BadgesEarned { get; } // Badges earned from saved progress
        public int TotalBadges { get; } // Number of badges in the catalog

        public string StarsText => $"Stars {Stars}/{MaxStars}"; // Shows earned and possible stars
        public string KindsText => $"Rocks and minerals {KindsFound}/{TotalKinds}"; // Shows found and possible kinds
        public string BadgesText => $"Badges {BadgesEarned}/{TotalBadges}"; // Shows earned and possible badges

        CompletionSummary(int stars, int maxStars, int kindsFound, int totalKinds, int badgesEarned, int totalBadges) // Stores the six numbers shown on the ending screen
        { // Opens the totals setup
            Stars = stars; // Keeps the earned stars
            MaxStars = maxStars; // Keeps the possible stars
            KindsFound = kindsFound; // Keeps the found kinds
            TotalKinds = totalKinds; // Keeps the possible kinds
            BadgesEarned = badgesEarned; // Keeps the earned badges
            TotalBadges = totalBadges; // Keeps the possible badges
        } // Ends the totals setup

        public static CompletionSummary For(PlayerProgress progress) // Counts the ending totals from saved progress
        { // Opens the count
            var episodes = (Episode[])Enum.GetValues(typeof(Episode)); // Reads each defined landform
            return new CompletionSummary(episodes.Sum(progress.EpisodeStars), episodes.Sum(PlayerProgress.MaxStarsFor), // Adds the best and possible stars for each landform
                Collection.FoundCount(progress), Collection.TotalCount, // Counts each known kind once
                AchievementCatalog.EarnedCount(progress), AchievementCatalog.All.Count); // Counts badges using the current rules
        } // Ends the count
    } // Ends the ending totals
} // Ends the namespace
