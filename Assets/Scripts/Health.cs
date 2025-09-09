using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

public class Health : MonoBehaviour
{
    private Slider slider;
    private Image fillrect;
    private TMPro.TextMeshProUGUI healthText;
    private float percent;
    private void Awake()
    {
        healthText = GetComponentInChildren<TMPro.TextMeshProUGUI>();
        slider = GetComponentInChildren<Slider>();
        fillrect = slider.fillRect.GetComponent<Image>();
    }
    private void Update()
    {
        if (healthText != null && slider != null)
        {
            healthText.text = $"HP: {slider.value}/{slider.maxValue}";
        }
        percent = slider.value / slider.maxValue;
        if (percent >= 0.6f)
        {
            fillrect.color = Color.green;   // 60% - 100%
        }
        else if (percent >= 0.3f)
        {
            fillrect.color = Color.yellow;  // 30% - 60%
        }
        else
        {
            fillrect.color = Color.red;     // 0% - 30%
        }

    }
    public void SetHealth(float health)
    {
        slider.value = health;
    }
    public void SetMaxHealth(float health)
    {
        slider.maxValue = health;
        slider.value = health;
    }
}
