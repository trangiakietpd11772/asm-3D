using UnityEngine;
using UnityEngine.SceneManagement;

public class TankHealth : MonoBehaviour
{
    public int maxHealth = 5;
    private int currentHealth;

    [Header("UI")]
    public GameObject deathScreen; // kéo Panel DeathScreenPanel vào

    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
        if (deathScreen != null)
            deathScreen.SetActive(false);
    }


    public void TakeDamage(int amount)
    {
        if (isDead) return;

        currentHealth -= amount;
        Debug.Log("Tank Health: " + currentHealth);

        if (currentHealth <= 0)
            Die();
    }

    [Header("Audio")]
    public AudioSource deathSFX; // kéo audio clip vào đây

    void Die()
    {
        if (isDead) return;
        isDead = true;

        // bật màn hình chết
        if (deathScreen != null)
            deathScreen.SetActive(true);

        // chơi sound effect
        if (deathSFX != null)
            deathSFX.Play();

        // dừng game
        Time.timeScale = 0f;
    }

}
