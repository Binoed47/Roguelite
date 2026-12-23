using System;
using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] int maxHp = 6;
    [SerializeField] int maxShield = 4;
    [SerializeField] float regenDelay = 3f;
    [SerializeField] float regenInterval = 0.5f;

    [SerializeField] int hp;
    [SerializeField] int shield;
    Animator anim;
    Coroutine regen;
    PlayerMovement movement;
    float nextHit;
    Transform cam;
    Vector3 cameraHome;

    public event Action<int, int, int, int> StatsChanged;
    public event Action Died;

    void Awake()
    {
        cam = Camera.main.transform;
        cameraHome = cam.localPosition;
        anim = GetComponent<Animator>();
        movement = GetComponent<PlayerMovement>();
    }

    public void Rest()
    {
        StopAllCoroutines();
        ResetCamera();
        regen = null;
        nextHit = 0;
        hp = maxHp;
        shield = maxShield;
        gameObject.SetActive(true);
        movement.ResetPosition();
        SendStats();
    }

    public void FasterRegen()
    {
        regenDelay *= 0.8f;
    }

    public void TakeDamage(int damage)
    {
        TakeDamage(damage, Vector2.zero);
    }

    public void TakeDamage(int damage, Vector2 push)
    {
        if (damage <= 0 || hp <= 0 || Time.time < nextHit)
            return;

        nextHit = Time.time + 0.35f;
        if (push != Vector2.zero)
            movement.KnockBack(push);

        if (regen != null)
            StopCoroutine(regen);

        int absorbed = Mathf.Min(shield, damage);
        shield -= absorbed;
        damage -= absorbed;
        hp = Mathf.Max(0, hp - damage);
        SendStats();

        if (hp == 0)
        {
            Died?.Invoke();

            gameObject.SetActive(false);
            return;
        }

        anim.SetTrigger("Hit");
        StartCoroutine(ShakeCamera());
        regen = StartCoroutine(RegenShield());
    }

    IEnumerator ShakeCamera()
    {
        float duration = 0.14f;
        float left = duration;
        while (left > 0 && Time.timeScale > 0)
        {
            Vector2 offset = UnityEngine.Random.insideUnitCircle * (0.09f * left / duration);
            cam.localPosition = cameraHome + (Vector3)offset;
            left -= Time.deltaTime;
            yield return null;
        }
        ResetCamera();
    }

    void ResetCamera()
    {
        if (cam != null)
            cam.localPosition = cameraHome;
    }

    void OnDisable()
    {
        ResetCamera();
    }

    IEnumerator RegenShield()
    {
        yield return new WaitForSeconds(regenDelay);

        while (shield < maxShield)
        {
            shield++;
            SendStats();
            yield return new WaitForSeconds(regenInterval);
        }

        regen = null;
    }

    void SendStats()
    {
        StatsChanged?.Invoke(hp, maxHp, shield, maxShield);
    }
}
