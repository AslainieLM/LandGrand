using System; // Gives rounding and the smaller of two numbers

namespace LandGrand.Rules // Holds the plain rules
{ // Opens the namespace
    public readonly struct ScreenView // How much of the game a phone or tablet shows, in art pixels
    { // Opens the view
        public const int BaseWidth = 480; // Every screen is laid out on this width
        public const int BaseHeight = 270; // Every screen is laid out on this height

        public float Scale { get; } // Phone pixels for each art pixel
        public int Width { get; } // Art pixels across the whole phone
        public int Height { get; } // Art pixels down the whole phone

        ScreenView(float scale, int width, int height) // Stores the three numbers
        { // Opens the setup
            Scale = scale; // Keeps the zoom
            Width = width; // Keeps the width
            Height = height; // Keeps the height
        } // Ends the setup

        public static ScreenView For(int screenWidth, int screenHeight) // Finds the zoom that fills the phone and still shows the whole layout
        { // Opens the view setup
            float scale = Math.Max(0.01f, Math.Min(screenWidth / (float)BaseWidth, screenHeight / (float)BaseHeight)); // The side that fits first sets the zoom
            return new ScreenView(scale, Even(screenWidth / scale, BaseWidth), Even(screenHeight / scale, BaseHeight)); // The other side shows extra art
        } // Ends the view setup

        public static float EdgeShift(int side, float extra, float lowInset, float highInset) // How far a control moves from the base layout to the safe edge of the phone
        { // Opens the shift
            if (side < 0) return -extra + lowInset; // Left or bottom edge, kept clear of the notch
            if (side > 0) return extra - highInset; // Right or top edge, kept clear of the notch
            return 0f; // The middle stays
        } // Ends the shift

        static int Even(float pixels, int least) => Math.Max(least, (int)Math.Round(pixels / 2f) * 2); // An even size keeps sprites on whole pixels
    } // Ends the view
} // Ends the namespace
