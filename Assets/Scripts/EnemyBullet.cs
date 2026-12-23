using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    [SerializeField] ParticleSystem impact;
    [SerializeField] float speed = 3.6f;
    [SerializeField] int damage = 1;

    void Start()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = transform.right * speed;
        Destroy(gameObject, 5f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.isTrigger || other.TryGetComponent<EnemyHealth>(out _))
            return;

        if (other.TryGetComponent(out PlayerHealth player))
            player.TakeDamage(damage);

        Instantiate(impact, transform.position, transform.rotation);
        Destroy(gameObject);
    }
}
