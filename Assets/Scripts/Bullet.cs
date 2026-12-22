using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] float speed = 15f;

    void Start()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = transform.right * speed;
        Destroy(gameObject, 2f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            Destroy(gameObject);
    }
}
