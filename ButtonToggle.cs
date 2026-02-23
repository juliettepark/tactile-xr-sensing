using UnityEngine;
using TMPro;

public class ButtonToggle : MonoBehaviour
{
    public TextMeshPro buttonText;
    public HandPoseStreamer poseStreamer;
    private bool isRunning = false;

    public void ToggleState()
    {
        isRunning = !isRunning; 

        // 1. Tell the Streamer to Start/Stop sending data
        if (poseStreamer != null)
        {
            poseStreamer.ToggleStreaming();
        }

        // 2. Update the VR UI Visuals
        if (isRunning)
        {
            buttonText.text = "Stop";
            buttonText.color = Color.red;
            // Debug.Log("Recording & Streaming Started");
        }
        else
        {
            buttonText.text = "Start";
            buttonText.color = Color.green;
            // Debug.Log("Recording & Streaming Stopped");
        }
    }
}