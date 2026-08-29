using UnityEngine;

public class HealthBarUI : MonoBehaviour
{
    public float Health, MaxHealth, Width, Height;

    public RectTransform healthBar;

    
    public void SetMaxHealth(float maxHealth)
    {
        MaxHealth = maxHealth;
        Health = MaxHealth;
    }

    public void SetHealth(float health)
    {
        Health = health;
        float newWidth = (Health / MaxHealth) * Width;

        healthBar.sizeDelta = new Vector2(newWidth, Height);
    }



}
