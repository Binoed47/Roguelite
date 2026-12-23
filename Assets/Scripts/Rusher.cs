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
    EnemyHealth health;
    Rigidbody2D rb;
    Animator anim;
    SpriteRenderer body;
    bool attacking;
    float restUntil;

    void Awake()
    {
        player = FindAnyObjectByType<PlayerHealth>();
        health = GetComponent<EnemyHealth>();
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        body = GetComponent<SpriteRenderer>();
    }

    void FixedUpdate()
    {
        if (attacking || health.IsKnockedBack())
            return;

        if (Time.time < restUntil)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 dir = (Vector2)player.transform.position - rb.position;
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

        float end = Time.time + 0.42f;
        anim.SetBool("Running", true);
        while (Time.time < end && !health.IsKnockedBack())
        {
            Vector2 dir = (Vector2)player.transform.position - rb.position;
            if (dir.magnitude < 0.95f)
            {
                player.TakeDamage(damage, dir.normalized * 8f);
                break;
            }

            rb.linearVelocity = direction * dashSpeed;
            yield return new WaitForFixedUpdate();
        }

        anim.SetBool("Running", false);
        restUntil = Time.time + 0.8f;
        attacking = false;
    }
}
