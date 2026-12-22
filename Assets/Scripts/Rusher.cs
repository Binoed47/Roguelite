using System.Collections;
using UnityEngine;

public class Rusher : MonoBehaviour
{
    [SerializeField] float speed = 3.4f;
    [SerializeField] float dashSpeed = 11f;
    [SerializeField] float windup = 0.45f;
    [SerializeField] int damage = 1;
    [SerializeField] Transform warning;

    PlayerHealth player;
    PlayerMovement movement;
    EnemyHealth health;
    Rigidbody2D rb;
    Animator anim;
    SpriteRenderer body;
    bool attacking;
    bool dashing;

    void Awake()
    {
        player = FindAnyObjectByType<PlayerHealth>();
        movement = player.GetComponent<PlayerMovement>();
        health = GetComponent<EnemyHealth>();
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        body = GetComponent<SpriteRenderer>();
    }

    void FixedUpdate()
    {
        if (health.IsKnockedBack())
        {
            dashing = false;
            return;
        }

        if (!player.isActiveAndEnabled)
        {
            rb.linearVelocity = Vector2.zero;
            anim.SetBool("Running", false);
            return;
        }

        Vector2 dir = (Vector2)player.transform.position - rb.position;
        if (dashing && dir.magnitude < 0.95f)
        {
            dashing = false;
            movement.KnockBack(dir.normalized, 8f);
            player.TakeDamage(damage);
        }

        if (dashing)
            return;

        if (attacking)
        {
            rb.linearVelocity = Vector2.zero;
            anim.SetBool("Running", false);
            return;
        }

        body.flipX = dir.x < 0;
        if (dir.magnitude > 4.5f)
        {
            rb.linearVelocity = dir.normalized * speed;
            anim.SetBool("Running", true);
            return;
        }

        StartCoroutine(Rush(dir.normalized));
    }

    IEnumerator Rush(Vector2 direction)
    {
        attacking = true;
        rb.linearVelocity = Vector2.zero;
        anim.SetBool("Running", false);
        warning.right = direction;
        warning.gameObject.SetActive(true);
        yield return new WaitForSeconds(windup);
        warning.gameObject.SetActive(false);

        if (player.isActiveAndEnabled && !health.IsKnockedBack())
        {
            dashing = true;
            anim.SetBool("Running", true);
            rb.linearVelocity = direction * dashSpeed;
            yield return new WaitForSeconds(0.42f);
            dashing = false;
        }

        yield return new WaitForSeconds(0.8f);
        attacking = false;
    }
}
