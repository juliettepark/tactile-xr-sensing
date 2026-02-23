using UnityEngine;
using TMPro; // Required for TextMeshPro
using UnityEngine.UI; // Required for Slider

public class SliderValueDisplay : MonoBehaviour
{
    public TextMeshProUGUI textElement; // This is the text element that will display the value
    public string prefix = "Readiness: ";
    public string suffix = "%";

    // This function will be called by the slider
    public void UpdateTextFromSlider(float value)
    {
        // For a percentage look, multiply by 100
        float displayValue = value * 100f;
        
        // "F0" removes decimals (e.g., 85 instead of 85.234)
        textElement.text = prefix + displayValue.ToString("F0") + suffix;
    }
}