using UnityEngine;

public class Health : MonoBehaviour
{
    public int maxHealth = 100;

    private int minHealth = 0;
    private int health;
    private bool isDead;

    void Awake()
    {
        if (maxHealth <= minHealth)
        {
            Debug.LogWarning(name + ": maxHealth must be greater than 0. Setting it to 100.");
            maxHealth = 100;
        }

        health = maxHealth;
        isDead = false;
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
        {
            return;
        }

        if (damage <= 0)
        {
            Debug.LogWarning(name + ": damage must be positive. Got " + damage);
            return;
        }

        health = Mathf.Max(health - damage, minHealth);
        Debug.Log(name + " health: " + health);

        if (health == minHealth)
        {
            isDead = true;
        }
    }

    public int GetHealth()
    {
        return health;
    }

    public bool IsDead()
    {
        return isDead;
    }
}