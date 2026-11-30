
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDController : MonoBehaviour
{
    [Header("References")]
    public PlayerHealth playerHealth;
    public ChickenTransformation chickenTransformation;

    [Header("Health UI")]
    public Slider healthBar;
    public TMP_Text healthText;

    [Header("Chicken UI")]
    public Slider chickenDurationBar;
    public TMP_Text chickenText;

    void Update()
    {
        UpdateHealthBar();
        UpdateChickenBar();
    }

    void UpdateHealthBar()
    {
        if (playerHealth == null)
            return;

        float currentHP = playerHealth.GetCurrentHealth();
        float maxHP = playerHealth.GetMaxHealth();

        healthBar.value = maxHP > 0 ? currentHP / maxHP : 0f;

        if (healthText != null)
        {
            healthText.text = "HP: " + currentHP + " / " + maxHP;
        }
    }

    void UpdateChickenBar()
    {
        if (chickenTransformation == null)
            return;

        chickenDurationBar.value =
            chickenTransformation.GetDurationProgress();

        if (chickenText != null)
        {
            if (chickenTransformation.IsChicken())
            {
                chickenText.text =
                    "CHICKEN MODE: " +
                    chickenTransformation.GetRemainingDuration().ToString("F1") + "s";
            }
            else
            {
                chickenText.text = "CHICKEN MODE";
            }
        }
    }
}

