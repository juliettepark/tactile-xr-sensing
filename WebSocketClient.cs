using UnityEngine;
using UnityEngine.UI; // Required for Slider
using NativeWebSocket;
using TMPro; // Uncomment this if using TextMeshPro

public class WebSocketClient : MonoBehaviour {
    WebSocket websocket;
    [Header("UI Elements")]
    public TextMeshProUGUI displayField;
    public Slider doughSlider;
    private string latestMessage = "Waiting for data...";
    private float targetValue = 0f;

    async void Start() {
        // ESP32's IP address
        // Script is set to port 80

        // The Standard IP Address
        // websocket = new WebSocket("ws://10.2.119.66:80/ws"); ws://10.2.119.110:80/ws

        // UW MPSK
        // websocket = new WebSocket("ws://10.19.47.55:80/ws");

        // UW MPSK with glove
        websocket = new WebSocket("ws://10.18.58.199:8765");

        // University of Washington IP Address
        // websocket = new WebSocket("ws://10.18.229.101:80/ws");

        // websocket.OnOpen += () => Debug.Log("Unity Connected to ESP32!");
        // websocket.OnMessage += (bytes) => {
        //     // Convert bytes to string (the data from ESP32)
        //     var message = System.Text.Encoding.UTF8.GetString(bytes);
        //     Debug.Log("ESP32 says: " + message);
        // };

        // await websocket.Connect();

        // here

        websocket.OnOpen += () => {
            Debug.Log("Unity Connected to ESP32!");
            latestMessage = "Connected!";
        };

        websocket.OnMessage += (bytes) =>
        {
            // Convert bytes to string and store it
            var message = System.Text.Encoding.UTF8.GetString(bytes);
            Debug.Log("ESP32 says: " + message);
            latestMessage = message;

            // Parse the data into a float
            if (float.TryParse(message, out float result))
            {
                targetValue = result;
                Debug.Log("Parsed value: " + result);
            }
        };

        websocket.OnError += (e) => {
            latestMessage = "Error: " + e;
        };

        await websocket.Connect();
    }

    // --- Method so that other scripts can send data ---
    public async void Send(string message) {
        if (websocket != null && websocket.State == WebSocketState.Open) {
            await websocket.SendText(message);
        }
    }

    void Update() {
        // IMPORTANT: NativeWebSocket needs this to process messages on the main thread
        #if !UNITY_WEBGL || UNITY_EDITOR
            websocket.DispatchMessageQueue();
        #endif

        // Update slider value
        if (doughSlider != null)
        {
            doughSlider.value = targetValue;
        }

        // Update the UI text every frame with the latest message
        if (displayField != null)
        {
            displayField.text = "Glove Data: " + latestMessage;
        }
    }

    private async void OnApplicationQuit() {
        await websocket.Close();
    }
}