using UnityEngine;

public class BulletDamager : MonoBehaviour
{
        public float damageValue;
        public float lifetime;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        Health health = collision.GetComponent<Health>();
        if (health != null)
        {
            health.TakeDamage(damageValue);
        }
        Destroy(gameObject);
    }
}