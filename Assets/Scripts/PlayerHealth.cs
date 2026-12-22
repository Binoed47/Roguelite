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

    public delegate void StatsHandler(int hp, int maxHp, int shield, int maxShield);
    public event StatsHandler StatsChanged;
    public event Action Died;

    void Awake()
    {
        anim = GetComponent<Animator>();
        hp = maxHp;
        shield = maxShield;
    }

    void Start()
    {
        SendStats();
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0 || hp <= 0)
            return;

        if (regen != null)
            StopCoroutine(regen);

        int absorbed = Mathf.Min(shield, damage);
        shield -= absorbed;
        damage -= absorbed;
        hp = Mathf.Max(0, hp - damage);
        SendStats();

        if (hp == 0)
        {
            if (Died != null)
                Died();

            gameObject.SetActive(false);
            return;
        }

        anim.SetTrigger("Hit");
        regen = StartCoroutine(RegenShield());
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
        if (StatsChanged != null)
            StatsChanged(hp, maxHp, shield, maxShield);
    }

    [ContextMenu("Take 3 Damage")]
    void TestDamage()
    {
        if (Application.isPlaying)
            TakeDamage(3);
    }
}
