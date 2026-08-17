using UnityEngine;
using UnityEngine.UI;
public class Health : MonoBehaviour
{
    public float currentHealth;
    public float maxHealth;
    //int - whole number values (positive, negative)
    // float - fractional number values
    //bool - can store values of true or false
    //char- can store a single character 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Image healthBar;
    public GameManager gameManager;

    public AudioClip damageSoundEffect;

    void Start()
    {

        if (healthBar != null)
        {
            healthBar.fillAmount = currentHealth / maxHealth;
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    public float GetHealth()
    {
        return currentHealth;
    }

    public void SetHealth(float healthAmount)
    {
        currentHealth = healthAmount;
    }

    public void Heal(float amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateFillAmount();
    }
    public void TakeDamage(float amount)
    {
        if (damageSoundEffect != null)
        {
            AudioSource.PlayClipAtPoint(damageSoundEffect, transform.position);
        }
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateFillAmount();

        if (currentHealth <= 0)
        {
            Death deathComponent = GetComponent<Death>();
            gameManager.ActivateGameOverScreen();

            if (deathComponent != null)
            {
                deathComponent.Die();
            }
        }
    }
    public void UpdateFillAmount()
    {
        if (healthBar != null)
        {
            healthBar.fillAmount = currentHealth / maxHealth;
        }
    }
}