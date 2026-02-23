using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class DoughStateManager : MonoBehaviour
{
    private const float PerfectThreshold = 0.75f;
    private const float OverworkedThreshold = 1.0f;

    // Colors
    // private Color underworkedColor = new Color(196, 189, 99);
    // private Color perfectColor = new Color(101, 148, 107);
    // private Color overworkedColor = new Color(128, 39, 43);

    // Change 'Color' to 'Color32' and add the 4th value (Alpha) at the end (255 = solid)
    private Color32 underworkedColor = new Color32(83, 47, 59, 255);
    private Color32 perfectColor = new Color32(101, 148, 107, 255);
    private Color32 overworkedColor = new Color32(255, 255, 255, 255);

    [Header("UI Receivers")]
    public TextMeshProUGUI statusText;      // 'status_text' here
    public TextMeshProUGUI descriptionText; // 'action recommendation' here
    public Image doughIcon;                 // 'dough_icon' here
    public TextMeshProUGUI percentageText;  // 'readiness_text' here

    [Header("Dough State Data")]
    public string[] statusNames = { "Underworked", "Perfect!", "Overworked" };
    public string[] descriptions = { 
        "Your gluten network is underdeveloped which may lead to brittle pasta that tears easily. \n \n Continue kneading with all your might!", 
        "Dough is just right! Smooth and elastic - you're ready to roll!", 
        "You have developed too much gluten which may lead to tough, chewy pasta. \n \n Let's try again!" };
    public Sprite[] icons; // 3 states of dough sprites here. Must be same order as statusNames and descriptions

    public void OnSliderChanged(float value)
    {
        // 1. Update the percentage text
        percentageText.text = "Readiness: " + (value * 100f).ToString("F0") + "%";

        // 2. Determine index (0, 1, or 2) based on thirds
        int index = 0;
        if (value >= PerfectThreshold && value < OverworkedThreshold) index = 1;
        else if (value >= OverworkedThreshold) index = 2;

        // 3. Apply the changes to swap the dough stats card
        statusText.text = statusNames[index];
        descriptionText.text = descriptions[index];
        doughIcon.sprite = icons[index];
        
        // Change status color
        if (index == 1) statusText.color = perfectColor;
        else if (index == 2) statusText.color = overworkedColor;
        else statusText.color = underworkedColor;
    }
}