using LandGrand.Rules; // Gives the base height
using UnityEngine; // Gives the transform

namespace LandGrand // Holds the shared screens
{ // Opens the namespace
    /// <summary>Grows a 270-pixel-tall background on tablets, so it covers the taller screen.</summary>
    public class ScreenCover : MonoBehaviour // Put on the background's parent
    { // Opens the cover
        void Awake() => Apply(); // Sizes it before the first frame

        void Update() => Apply(); // Follows folding or turning the phone

        void Apply() // Sizes the background
        { // Opens the change
            float size = ScreenFit.View.Height / (float)ScreenView.BaseHeight; // 1 on phones, up to about 1.33 on tablets
            transform.localScale = new Vector3(size, size, 1f); // Grows both ways evenly
        } // Ends the change
    } // Ends the cover
} // Ends the namespace
