using UnityEngine;

public class MeleeEnemy : MonoBehaviour
{
    [SerializeField] float speed = 2f;
    [SerializeField] int damage = 1;
    [SerializeField] float attackRange = 1f;
    [SerializeField] float attackDelay = 1f;
    [SerializeField] float knockback = 7f;

    Rigidbody2D rb;
    Animator anim;
    PlayerHealth player;
    PlayerMovement movement;
    EnemyHealth health;
    float nextAttack;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<EnemyHealth>();
        anim = GetComponent<Animator>();
        player = FindAnyObjectByType<PlayerHealth>();
        movement = player.GetComponent<PlayerMovement>();
    }

    void FixedUpdate()
    {
        if (health.IsKnockedBack())
            return;

        if (!player.isActiveAndEnabled || Time.time < nextAttack)
        {
            anim.SetBool("Running", false);
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 dir = (Vector2)player.transform.position - rb.position;
        if (dir.magnitude > attackRange)
        {
            anim.SetBool("Running", true);
            rb.linearVelocity = dir.normalized * speed;
            return;
        }

        anim.SetBool("Running", false);
        rb.linearVelocity = Vector2.zero;
        nextAttack = Time.time + attackDelay;
        movement.KnockBack(dir.normalized, knockback);
        player.TakeDamage(damage);
    }
}
