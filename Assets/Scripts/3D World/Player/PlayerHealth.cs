using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] Image healthBar;
    [SerializeField] TextMeshProUGUI healthText;
    public float maxHealth = 100f;
    public float currentHealth = 100f;
    public float displayedHealth;
    public float lerpSpeed = 10f;
    public float redBarValue = 16f;

    public bool isShielded;

    public bool hit;

    void Start()
    {
        displayedHealth = currentHealth;
    }
    void Update()
    {
        // |||| Hit system placeholder ||||
        if (hit)
        {
            TakeDamage(2f);
            hit = false;
        }
        // |||||||||||||||||||||||| 
        displayedHealth = Mathf.Lerp(displayedHealth, currentHealth, Time.deltaTime * lerpSpeed);
        healthBar.fillAmount = displayedHealth / maxHealth;
        healthText.text = Mathf.CeilToInt(currentHealth).ToString();

        if (currentHealth <= redBarValue) { healthText.color = Color.red;}
    }
    void TakeDamage(float damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
    }
}
