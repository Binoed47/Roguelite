using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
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
        if (other.isTrigger || other.GetComponent<EnemyHealth>() != null)
            return;

        PlayerHealth player = other.GetComponent<PlayerHealth>();
        if (player != null)
            player.TakeDamage(damage);

        Destroy(gameObject);
    }
}
