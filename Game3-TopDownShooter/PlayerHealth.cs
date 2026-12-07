using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;
    public float currentHealth;
    public float regenerationRate = 5f;
    public bool canRegenerate = true;

    [Header("UI")]
    public Slider healthBar;
    public Text healthText;
    public GameObject deathPanel;

    [Header("Effects")]
    public GameObject hitEffect;
    public float invincibilityTime = 1f;

    private bool isDead = false;
    private bool isInvincible = false;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
    }

    void Update()
    {
        if (canRegenerate && currentHealth < maxHealth && !isDead)
        {
            currentHealth += regenerationRate * Time.deltaTime;
            currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
            UpdateHealthUI();
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDead || isInvincible) return;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (hitEffect != null)
            Instantiate(hitEffect, transform.position, Quaternion.identity);

        UpdateHealthUI();
        Debug.Log("Oyuncu hasar aldı! Kalan can: " + currentHealth);

        StartCoroutine(InvincibilityFrames());

        if (currentHealth <= 0)
            Die();
    }

    public void Heal(float amount)
    {
        if (isDead) return;
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthUI();
        Debug.Log("İyileştirildi! Mevcut can: " + currentHealth);
    }

    void UpdateHealthUI()
    {
        if (healthBar != null)
            healthBar.value = currentHealth / maxHealth;
        if (healthText != null)
            healthText.text = Mathf.CeilToInt(currentHealth) + " / " + maxHealth;
    }

    IEnumerator InvincibilityFrames()
    {
        isInvincible = true;
        yield return new WaitForSeconds(invincibilityTime);
        isInvincible = false;
    }

    void Die()
    {
        isDead = true;
        if (deathPanel != null)
            deathPanel.SetActive(true);
        Debug.Log("Oyuncu öldü!");
        gameObject.SetActive(false);
    }
}
