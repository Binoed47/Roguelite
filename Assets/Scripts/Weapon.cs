using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Weapon : MonoBehaviour
{
    [Serializable]
    class Gun
    {
        public Sprite sprite;
        public Bullet bullet;
        public AudioClip sound;
        public float shotDelay;
        public int pellets = 1;
        public float spread;
        public float kick;
    }

    [SerializeField] Gun[] weapons;
    [SerializeField] SpriteRenderer gun;
    [SerializeField] Transform firePoint;

    AudioSource shots;
    Camera cam;
    SpriteRenderer body;
    int current;
    int bonusDamage;
    int singleShotBonus;
    float fireRate = 1f;
    bool canShoot = true;

    public int Unlocked { get; private set; } = 1;
    public event Action<int> WeaponChanged;

    void Awake()
    {
        shots = GetComponent<AudioSource>();
        cam = Camera.main;
        body = transform.parent.GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        Equip(0);
    }

    void OnDisable()
    {
        canShoot = true;
    }

    void Update()
    {
        Mouse mouse = Mouse.current;
        if (Time.timeScale == 0 || mouse == null)
            return;

        SwitchWeapon(mouse.scroll.ReadValue().y);
        Aim(mouse.position.ReadValue());

        Transform barrel = gun.transform;
        barrel.localPosition = Vector3.MoveTowards(barrel.localPosition, Vector3.zero, 2.5f * Time.deltaTime);
        if (canShoot && mouse.leftButton.isPressed)
            StartCoroutine(Shoot(weapons[current]));
    }

    void SwitchWeapon(float scroll)
    {
        if (scroll > 0)
            Equip((current + Unlocked - 1) % Unlocked);
        else if (scroll < 0)
            Equip((current + 1) % Unlocked);

        Keyboard keys = Keyboard.current;
        if (keys == null)
            return;

        if (keys.digit1Key.wasPressedThisFrame)
            Equip(0);
        else if (keys.digit2Key.wasPressedThisFrame)
            Equip(1);
        else if (keys.digit3Key.wasPressedThisFrame)
            Equip(2);
    }

    void Equip(int slot)
    {
        if (slot >= Unlocked)
            return;

        current = slot;
        gun.sprite = weapons[slot].sprite;
        gun.transform.localPosition = Vector3.zero;
        WeaponChanged?.Invoke(slot);
    }

    void Aim(Vector2 cursor)
    {
        Vector2 dir = cam.ScreenToWorldPoint(cursor) - transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
        body.flipX = dir.x < 0;
        gun.flipY = dir.x < 0;
        gun.sortingOrder = 2;
        if (dir.y > Mathf.Abs(dir.x))
            gun.sortingOrder = 0;
    }

    public void UnlockNext()
    {
        if (Unlocked >= weapons.Length)
            return;

        Unlocked++;
        Equip(Unlocked - 1);
    }

    public void SetLocation(int location)
    {
        singleShotBonus = location / 3;
    }

    public void IncreaseDamage()
    {
        bonusDamage++;
    }

    public void IncreaseFireRate()
    {
        fireRate += 0.25f;
    }

    IEnumerator Shoot(Gun weapon)
    {
        canShoot = false;
        if (shots.pitch >= 1f)
            shots.pitch = UnityEngine.Random.Range(0.9f, 0.975f);
        else
            shots.pitch = UnityEngine.Random.Range(1.025f, 1.1f);
        shots.PlayOneShot(weapon.sound);

        int damage = bonusDamage;
        if (weapon.pellets == 1)
            damage += singleShotBonus;

        float angle = -(weapon.pellets - 1) * weapon.spread / 2f;
        for (int i = 0; i < weapon.pellets; i++)
        {
            Quaternion rotation = firePoint.rotation * Quaternion.Euler(0, 0, angle);
            Bullet shot = Instantiate(weapon.bullet, firePoint.position, rotation);
            shot.AddDamage(damage);
            angle += weapon.spread;
        }

        gun.transform.localPosition = Vector3.left * weapon.kick;
        yield return new WaitForSeconds(weapon.shotDelay / fireRate);
        canShoot = true;
    }
}
