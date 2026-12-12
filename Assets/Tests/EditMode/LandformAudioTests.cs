using NUnit.Framework; // Gives the [Test] and Assert tools

namespace LandGrand.Rules.Tests // Test code lives here
{
    /// <summary>Checks the music and ambience table for each landform and difficulty (D-066, D-079), only through public methods.</summary>
    public class LandformAudioTests // A group of checks
    {
        [TestCase(Episode.Mountains, Difficulty.Easy, "bgm_mountains_easy")] // Mountains Easy has its own tune
        [TestCase(Episode.Mountains, Difficulty.Normal, "bgm_mountains_normal")] // Mountains Normal has its own tune
        [TestCase(Episode.Mountains, Difficulty.Hard, "bgm_mountains_hard")] // Mountains Hard has its own tune
        [TestCase(Episode.Hills, Difficulty.Easy, "bgm_hills_easy")] // Hills Easy has its own tune
        [TestCase(Episode.Hills, Difficulty.Normal, "bgm_hills_normal")] // Hills Normal has its own tune
        [TestCase(Episode.Hills, Difficulty.Hard, "bgm_hills_hard")] // Hills Hard has its own tune
        [TestCase(Episode.Plains, Difficulty.Easy, "bgm_plains_easy")] // Plains Easy has its own tune
        [TestCase(Episode.Plains, Difficulty.Normal, "bgm_plains_normal")] // Plains Normal has its own tune
        [TestCase(Episode.Plains, Difficulty.Hard, "bgm_plains_hard")] // Plains Hard has its own tune
        [TestCase(Episode.Plateaus, Difficulty.Easy, "bgm_plateaus_easy")] // Plateaus Easy has its own tune
        [TestCase(Episode.Plateaus, Difficulty.Normal, "bgm_plateaus_normal")] // Plateaus Normal has its own tune
        [TestCase(Episode.Plateaus, Difficulty.Hard, "bgm_plateaus_hard")] // Plateaus Hard has its own tune
        public void MusicFor_PicksTheLandformAndDifficulty(Episode landform, Difficulty difficulty, string file) // Landform and difficulty choose the tune (D-079)
        {
            Assert.AreEqual(file, LandformAudio.MusicFor(landform, difficulty)); // The file name, without extension
        }

        [TestCase(Episode.Mountains, Difficulty.Easy, "amb_breeze_easy")] // Mountains Easy keeps its breeze
        [TestCase(Episode.Mountains, Difficulty.Normal, "amb_wind_normal")] // Mountains Normal keeps its wind
        [TestCase(Episode.Mountains, Difficulty.Hard, "amb_wind_hard")] // Mountains Hard keeps its near-storm wind
        [TestCase(Episode.Hills, Difficulty.Easy, "amb_stream_easy")] // Hills Easy has a stream
        [TestCase(Episode.Hills, Difficulty.Normal, "amb_stream_normal")] // Hills Normal has a stream
        [TestCase(Episode.Hills, Difficulty.Hard, "amb_rain_hard")] // Hills Hard has rain
        [TestCase(Episode.Plains, Difficulty.Easy, "amb_grass_easy")] // Uses the Plains Easy loop
        [TestCase(Episode.Plains, Difficulty.Normal, "amb_wetland_normal")] // Uses the Plains Normal loop
        [TestCase(Episode.Plains, Difficulty.Hard, "amb_dry_hard")] // Uses the Plains Hard loop
        [TestCase(Episode.Plateaus, Difficulty.Easy, "amb_highland_easy")] // Uses the Plateaus Easy loop (D-072)
        [TestCase(Episode.Plateaus, Difficulty.Normal, "amb_canyon_normal")] // Uses the Plateaus Normal loop (D-072)
        [TestCase(Episode.Plateaus, Difficulty.Hard, "amb_highwind_hard")] // Uses the Plateaus Hard loop (D-072)
        public void AmbienceFor_PicksTheLandformAndDifficulty(Episode landform, Difficulty difficulty, string file) // Landform and difficulty choose the sound
        {
            Assert.AreEqual(file, LandformAudio.AmbienceFor(landform, difficulty)); // The file name, without extension
        }

        [TestCase(Episode.Mountains, Difficulty.Easy, "make_mountains_audio.py")] // Mountains Easy breeze
        [TestCase(Episode.Mountains, Difficulty.Normal, "make_normal_audio.py")] // Mountains Normal wind
        [TestCase(Episode.Mountains, Difficulty.Hard, "make_hard_audio.py")] // Mountains Hard near-storm wind
        [TestCase(Episode.Hills, Difficulty.Easy, "make_hills_audio.py")] // Hills Easy stream, from the Hills script
        [TestCase(Episode.Hills, Difficulty.Normal, "make_hills_audio.py")] // Hills Normal stream, from the Hills script
        [TestCase(Episode.Hills, Difficulty.Hard, "make_hills_audio.py")] // Hills Hard rain, from the Hills script
        [TestCase(Episode.Plains, Difficulty.Easy, "make_plains_audio.py")] // Makes the Plains Easy loop
        [TestCase(Episode.Plains, Difficulty.Normal, "make_plains_audio.py")] // Makes the Plains Normal loop
        [TestCase(Episode.Plains, Difficulty.Hard, "make_plains_audio.py")] // Makes the Plains Hard loop
        [TestCase(Episode.Plateaus, Difficulty.Easy, "make_plateaus_audio.py")] // Makes the Plateaus Easy loop (D-072)
        [TestCase(Episode.Plateaus, Difficulty.Normal, "make_plateaus_audio.py")] // Makes the Plateaus Normal loop (D-072)
        [TestCase(Episode.Plateaus, Difficulty.Hard, "make_plateaus_audio.py")] // Makes the Plateaus Hard loop (D-072)
        public void AmbienceScriptFor_NamesTheScriptThatMakesTheFile(Episode landform, Difficulty difficulty, string script) // The script name for the ambience
        {
            Assert.AreEqual(script, LandformAudio.AmbienceScriptFor(landform, difficulty)); // The Python file name
        }

        [Test] // Unity runs this method as a Test
        public void EveryLandformDifficulty_HasAScriptForEachFile() // Each file in the table names a script
        {
            foreach (Episode landform in System.Enum.GetValues(typeof(Episode))) // Every landform
            {
                foreach (Difficulty difficulty in System.Enum.GetValues(typeof(Difficulty))) // Every difficulty
                {
                    Assert.IsTrue(LandformAudio.AmbienceScriptFor(landform, difficulty).EndsWith(".py"), landform + " " + difficulty); // Has a script
                }
            }
        }

        [Test] // Unity runs this method as a Test
        public void EveryLandformDifficulty_HasAnAmbienceAndItsOwnTune() // The table is complete for every episode
        {
            var tunes = new System.Collections.Generic.HashSet<string>(); // The tunes seen so far
            foreach (Episode landform in System.Enum.GetValues(typeof(Episode))) // Every landform
            {
                foreach (Difficulty difficulty in System.Enum.GetValues(typeof(Difficulty))) // Every difficulty
                {
                    Assert.IsTrue(LandformAudio.AmbienceFor(landform, difficulty).StartsWith("amb_"), landform + " " + difficulty); // Has a sound file
                    Assert.IsTrue(tunes.Add(LandformAudio.MusicFor(landform, difficulty)), landform + " " + difficulty); // No two sets share a tune (D-079)
                }
            }
        }
    }
}
