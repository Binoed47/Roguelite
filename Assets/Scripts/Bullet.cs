using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] ParticleSystem impact;
    [SerializeField] float speed = 15f;
    [SerializeField] float lifetime = 2f;
    [SerializeField] int damage = 1;
    [SerializeField] float knockback = 5f;

    public void AddDamage(int amount)
    {
        damage += amount;
    }

    void Start()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = transform.right * speed;
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.isTrigger || other.CompareTag("Player"))
            return;

        if (other.TryGetComponent(out EnemyHealth enemy))
            enemy.TakeDamage(damage, transform.right, knockback);

        Instantiate(impact, transform.position, transform.rotation);
        Destroy(gameObject);
    }
}
