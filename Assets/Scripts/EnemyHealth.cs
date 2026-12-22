using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] int hp = 3;

    Rigidbody2D rb;
    Animator anim;
    float knockbackUntil;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    public bool IsKnockedBack()
    {
        return Time.time < knockbackUntil;
    }

    public void TakeDamage(int damage, Vector2 direction, float force)
    {
        hp -= damage;
        if (hp <= 0)
        {
            Destroy(gameObject);
            return;
        }

        anim.SetTrigger("Hit");
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(direction * force, ForceMode2D.Impulse);
        knockbackUntil = Time.time + 0.12f;
    }
}
