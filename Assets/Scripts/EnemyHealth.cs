using System.Collections;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] int hp = 7;
    [SerializeField] Material flashMaterial;
    [SerializeField] ParticleSystem deathBurst;
    [SerializeField] BloodSpot blood;

    SpriteRenderer body;
    Material normalMaterial;
    Rigidbody2D rb;
    Animator anim;
    float knockbackUntil;

    public event System.Action Died;

    void Awake()
    {
        body = GetComponent<SpriteRenderer>();
        normalMaterial = body.sharedMaterial;
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    public void AddHealth(int amount)
    {
        hp += amount;
    }

    public bool IsKnockedBack()
    {
        return Time.time < knockbackUntil;
    }

    public void TakeDamage(int damage, Vector2 direction, float force)
    {
        if (hp <= 0)
            return;

        hp -= damage;
        if (hp <= 0)
        {
            Died?.Invoke();
            Instantiate(blood, transform.position, Quaternion.identity);
            Instantiate(deathBurst, transform.position, Quaternion.identity);
            Destroy(gameObject);
            return;
        }

        StopAllCoroutines();
        StartCoroutine(Flash());
        anim.SetTrigger("Hit");
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(direction * force, ForceMode2D.Impulse);
        knockbackUntil = Time.time + 0.12f;
    }

    IEnumerator Flash()
    {
        body.sharedMaterial = flashMaterial;
        yield return new WaitForSeconds(0.065f);
        body.sharedMaterial = normalMaterial;
    }
}
