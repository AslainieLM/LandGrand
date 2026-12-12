using LandGrand.Rules; // Gives the edge rule
using UnityEngine; // Gives the screen and UI position

namespace LandGrand // Holds the shared screens
{ // Opens the namespace
    /// <summary>Moves a group of UI parts from the 480x270 layout to the real edges of the phone, clear of the notch.</summary>
    public class EdgeDock : MonoBehaviour // Put on a holder in the middle of the canvas
    { // Opens the dock
        public int sideX; // -1 left, 0 middle, 1 right
        public int sideY; // -1 bottom, 0 middle, 1 top

        void OnEnable() => Apply(); // Places it before it is first seen

        void LateUpdate() => Apply(); // Follows folding or turning the phone

        void Apply() // Places the group
        { // Opens the placing
            float scale = ScreenFit.View.Scale; // Phone pixels for each art pixel
            var safe = Screen.safeArea; // The part with no notch or round corner
            float x = ScreenView.EdgeShift(sideX, (Screen.width / scale - ScreenView.BaseWidth) / 2f, safe.xMin / scale, (Screen.width - safe.xMax) / scale); // Sideways move
            float y = ScreenView.EdgeShift(sideY, (Screen.height / scale - ScreenView.BaseHeight) / 2f, safe.yMin / scale, (Screen.height - safe.yMax) / scale); // Up or down move
            ((RectTransform)transform).anchoredPosition = new Vector2(Mathf.Round(x), Mathf.Round(y)); // Whole art pixels
        } // Ends the placing
    } // Ends the dock
} // Ends the namespace
