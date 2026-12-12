using NUnit.Framework; // Gives the test checks

namespace LandGrand.Rules.Tests // Holds the rules tests
{ // Opens the namespace
    public class ScreenViewTests // Checks that the game fills each kind of screen
    { // Opens the tests
        [TestCase(1920, 1080, 480, 270)] // A 16:9 phone shows the base layout
        [TestCase(1600, 720, 600, 270)] // A 20:9 low-cost phone
        [TestCase(2400, 1080, 600, 270)] // A 20:9 phone
        [TestCase(2340, 1080, 584, 270)] // A 19.5:9 phone, rounded to an even width
        [TestCase(1024, 768, 480, 360)] // A 4:3 tablet shows more up and down
        [TestCase(1280, 800, 480, 300)] // A 16:10 tablet
        public void ViewFillsTheScreen(int screenWidth, int screenHeight, int width, int height) // Checks the shown size
        { // Opens the check
            var view = ScreenView.For(screenWidth, screenHeight); // Reads the view
            Assert.AreEqual(width, view.Width); // Shown width
            Assert.AreEqual(height, view.Height); // Shown height
            Assert.AreEqual(screenWidth, view.Width * view.Scale, view.Scale * 1.01f); // Fills across within one art pixel
            Assert.AreEqual(screenHeight, view.Height * view.Scale, view.Scale * 1.01f); // Fills down within one art pixel
        } // Ends the check

        [TestCase(-1, -50f)] // Left: 60 out, 10 back for the notch
        [TestCase(0, 0f)] // Middle: stays
        [TestCase(1, 56f)] // Right: 60 out, 4 back for the round corner
        public void ControlsReachTheSafeEdge(int side, float shift) // Checks the move to the edge
            => Assert.AreEqual(shift, ScreenView.EdgeShift(side, 60f, 10f, 4f)); // 60 extra pixels each side
    } // Ends the tests
} // Ends the namespace
