using UnityEngine;

public class DamageComponent : MonoBehaviour
{
    public float damageAmount;
    public bool instantKill;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("The Gameobjet is colliding with: " + collision.gameObject.name);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Health health = collision.GetComponent<Health>();
        if (health != null)
        {
            if (instantKill)
            {
                health.TakeDamage(health.currentHealth);
            }
            else
            {
                health.TakeDamage(damageAmount);
            }

            Destroy(gameObject);
        }
        Debug.Log("The Gameobjet is trigered with: " + collision.gameObject.name);
    }
}