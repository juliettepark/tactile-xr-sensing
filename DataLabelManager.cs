using UnityEngine;
using UnityEngine.XR;
using TMPro;

public class DataLabelManager : MonoBehaviour
{
    public TextMeshProUGUI debugText; // Optional: To see the label in VR
    private string[] modes = { "soft", "medium", "hard" };
    private int currentIndex = 0;
    
    private bool joystickInUse = false; // Prevents rapid cycling

    void Update()
    {
        // Get the Left Controller
        var leftHand = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        if (leftHand.TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 joystick))
        {
            // Flick Up (y > 0.7) or Down (y < -0.7)
            if (Mathf.Abs(joystick.y) > 0.7f && !joystickInUse)
            {
                int direction = joystick.y > 0 ? 1 : -1;
                currentIndex = (currentIndex + direction + modes.Length) % modes.Length;
                
                joystickInUse = true; // Lock the joystick until it returns to center
                UpdateVisuals();
            }
            // Reset when joystick returns to center
            else if (Mathf.Abs(joystick.y) < 0.2f)
            {
                joystickInUse = false;
            }
        }
    }

    void UpdateVisuals()
    {
        if (debugText != null) debugText.text = "Recording: " + modes[currentIndex].ToUpper();
        Debug.Log("Switched to mode: " + modes[currentIndex]);
    }

    public string GetCurrentLabel() => modes[currentIndex];
}