using System.Collections;
using UnityEngine;

public class RangedEnemy : MonoBehaviour
{
    [SerializeField] EnemyBullet bullet;
    [SerializeField] GameObject charge;
    [SerializeField] float speed = 1.65f;
    [SerializeField] float shotDelay = 1.65f;

    PlayerHealth player;
    EnemyHealth health;
    Rigidbody2D rb;
    Animator anim;
    SpriteRenderer body;
    float nextShot;

    void Awake()
    {
        player = FindAnyObjectByType<PlayerHealth>();
        health = GetComponent<EnemyHealth>();
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        body = GetComponent<SpriteRenderer>();
        nextShot = Time.time + 0.75f;
    }

    void FixedUpdate()
    {
        if (health.IsKnockedBack())
            return;

        Vector2 dir = (Vector2)player.transform.position - rb.position;
        float distance = dir.magnitude;
        Vector2 move = Vector2.zero;
        if (player.isActiveAndEnabled && !charge.activeSelf)
        {
            body.flipX = dir.x < 0;
            if (distance > 5.5f)
                move = dir.normalized;
            else if (distance < 3f)
                move = -dir.normalized;

            if (distance < 7f && Time.time >= nextShot)
            {
                move = Vector2.zero;
                StartCoroutine(Shoot(dir.normalized));
            }
        }

        rb.linearVelocity = move * speed;
        anim.SetBool("Running", move != Vector2.zero);
    }

    IEnumerator Shoot(Vector2 direction)
    {
        charge.SetActive(true);
        yield return new WaitForSeconds(0.42f);
        charge.SetActive(false);
        nextShot = Time.time + shotDelay;

        if (player.isActiveAndEnabled && !health.IsKnockedBack())
        {
            EnemyBullet shot = Instantiate(bullet, transform.position, Quaternion.identity);
            shot.transform.right = direction;
        }
    }
}
