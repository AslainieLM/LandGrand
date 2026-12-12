using UnityEngine; // Gives access to MonoBehaviour
using UnityEngine.Rendering.Universal; // Gives access to the Pixel Perfect Camera
using UnityEngine.UI; // Gives access to CanvasScaler

namespace LandGrand
{
    /// <summary>
    /// Scales the UI by the same zoom as ScreenFit gives the game art, so both fill the phone.
    /// Then one UI pixel is always exactly one art pixel. On some phones the zoom is not a whole number.
    /// </summary>
    [RequireComponent(typeof(CanvasScaler))] // This script needs a CanvasScaler on the same object
    public class PixelPerfectUiScale : MonoBehaviour
    {
        public PixelPerfectCamera pixelCamera; // The camera whose zoom the UI follows

        CanvasScaler scaler; // Sets the size of the whole UI

        void Awake() // Runs once when the object is created
        {
            scaler = GetComponent<CanvasScaler>(); // Find the scaler
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize; // The size is set by this script, not by the screen size
            Apply(); // Set the size before the first frame is drawn
        }

        void LateUpdate() // Runs every frame, after the camera has worked out its zoom
        {
            Apply(); // Follow the zoom if the screen size changed
        }

        void Apply() // Gives the UI the same zoom as the camera
        {
            float zoom = ScreenFit.View.Scale; // The same zoom the camera uses to fill the phone
            if (!Mathf.Approximately(scaler.scaleFactor, zoom)) scaler.scaleFactor = zoom; // Only change it when it is different
        }
    }
}
