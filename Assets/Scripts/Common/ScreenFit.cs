using LandGrand.Rules; // Gives the screen size rule
using UnityEngine; // Gives the screen and camera parts
using UnityEngine.Rendering.Universal; // Gives the Pixel Perfect Camera

namespace LandGrand // Holds the shared screens
{ // Opens the namespace
    /// <summary>Makes the pixel camera fill the whole phone, so no dark border shows around the art.</summary>
    [DefaultExecutionOrder(-200)] // Runs before anything that needs the view size
    [RequireComponent(typeof(PixelPerfectCamera))] // Sits beside the pixel camera
    public class ScreenFit : MonoBehaviour // Fits the camera to the phone
    { // Opens the fit
        PixelPerfectCamera pixelCamera; // The camera it changes

        public static ScreenView View => ScreenView.For(Screen.width, Screen.height); // The view on this phone now

        void Awake() // Runs before the first frame
        { // Opens the setup
            pixelCamera = GetComponent<PixelPerfectCamera>(); // Finds the camera
            pixelCamera.cropFrame = PixelPerfectCamera.CropFrame.StretchFill; // Zooms by parts too, not only whole numbers
            Apply(); // Fits the first frame
        } // Ends the setup

        void Update() => Apply(); // Follows folding or turning the phone

        void Apply() // Gives the camera the phone's own shape
        { // Opens the change
            var view = View; // Reads the phone size once
            pixelCamera.refResolutionX = view.Width; // Shows more to the sides on long phones
            pixelCamera.refResolutionY = view.Height; // Shows more up and down on tablets
        } // Ends the change
    } // Ends the fit
} // Ends the namespace
