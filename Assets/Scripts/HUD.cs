using UnityEngine;

public class HUD : MonoBehaviour
{
    public TMPro.TextMeshProUGUI name;
    public Health health;
    public void SetHUD(Unit unit)
    {
        name.text = unit.unitName;
        health.SetMaxHealth(unit.maxHealth);
    }
    public void UpDateHealth(Unit unit)
    {
        health.SetHealth(unit.currentHealth);
    }
}
