using UnityEngine;
using UnityEngine.UI; // Required for UI elements

public class ProgressBarController : MonoBehaviour
{
    public Image fillImage; // Drag your 'Fill' image here in the Inspector
    private float currentFill = 0f;

    void Start()
    {
        // Start with an empty bar
        UpdateVisuals();
    }

    public void AddProgress(float amount)
    {
        currentFill += amount;
        
        // Clamp ensures the bar doesn't go above 1.0 (100%)
        currentFill = Mathf.Clamp01(currentFill);
        
        UpdateVisuals();
    }

    void UpdateVisuals()
    {
        fillImage.fillAmount = currentFill;
    }
}
