using UnityEngine;

public class PunchHitbox : MonoBehaviour
{
    public int damage = 50;

    void Awake()
    {
        if (damage <= 0)
        {
            Debug.LogWarning(name + ": damage must be positive. Setting it to 50.");
            damage = 50;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.isTrigger)
        {
            return;
        }

        Health health = other.GetComponent<Health>();
        if (health == null)
        {
            return;
        }

        health.TakeDamage(damage);
    }
}
