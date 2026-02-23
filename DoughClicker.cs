// using UnityEngine;

// public class DoughClicker : MonoBehaviour
// {
//     // We link the progress bar script here so the dough can "talk" to it
//     public ProgressBarController progressBar; 
//     public float fillAmountPerClick = 0.1f; // 10 clicks to fill it up

//     void OnMouseDown()
//     {
//         // This runs whenever you click the dough in the simulator
//         if (progressBar != null)
//         {
//             progressBar.AddProgress(fillAmountPerClick);
//             Debug.Log("Dough Poked!");
//         }
//     }

//     void Update()
// {
//     // If you press Space, it simulates the click logic
//     if (Input.GetKeyDown(KeyCode.Space))
//     {
//         OnMouseDown(); 
//     }
// }
// }

// using UnityEngine;

// public class DoughClicker : MonoBehaviour
// {
//     public ProgressBarController progressBar; 
//     public float fillAmountPerClick = 0.1f;

//     // This is the function the VR Controller will call
//     public void OnDoughPoked()
//     {
//         if (progressBar != null)
//         {
//             progressBar.AddProgress(fillAmountPerClick);
//             Debug.Log("Dough Poked by VR Controller!");
//         }
//     }
// }


using UnityEngine;
using UnityEngine.InputSystem; // Required for Keyboard.current

public class DoughClicker : MonoBehaviour
{
    public ProgressBarController progressBar; 
    public float fillAmountPerClick = 0.1f; 

    void Update()
    {
        // Check if the keyboard is connected/available
        var keyboard = Keyboard.current;
        if (keyboard == null) return; 

        // Fill up when Up Arrow is pressed
        if (keyboard.upArrowKey.wasPressedThisFrame)
        {
            AddDoughProgress(fillAmountPerClick);
        }

        // Decrease when Down Arrow is pressed
        if (keyboard.downArrowKey.wasPressedThisFrame)
        {
            AddDoughProgress(-fillAmountPerClick); // Negative value to go down
        }
    }

    // Standard VR interaction or Mouse Down still works through this function
    public void OnDoughPoked()
    {
        AddDoughProgress(fillAmountPerClick);
    }

    // Logic for standardizing the update
    private void AddDoughProgress(float amount)
    {
        if (progressBar != null)
        {
            progressBar.AddProgress(amount);
            Debug.Log($"Dough Progress Adjusted by: {amount}");
        }
        else
        {
            Debug.LogWarning("ProgressBar reference is missing on the DoughClicker script!");
        }
    }

    // Keep this for simple mouse testing if the Simulator allows it
    void OnMouseDown()
    {
        OnDoughPoked();
    }
}