using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Weapon : MonoBehaviour
{
    [SerializeField] Transform firePoint;
    [SerializeField] Bullet bulletPrefab;
    [SerializeField] float shotDelay = 0.2f;

    Camera cam;
    SpriteRenderer gun;
    SpriteRenderer body;
    bool canShoot = true;

    void Awake()
    {
        cam = Camera.main;
        gun = GetComponent<SpriteRenderer>();
        body = transform.parent.GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null)
            return;

        Vector2 cursor = cam.ScreenToWorldPoint(mouse.position.ReadValue());
        Vector2 aim = cursor - (Vector2)transform.position;
        float angle = Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
        body.flipX = aim.x < 0;
        gun.flipY = aim.x < 0;
        gun.sortingOrder = 2;
        if (aim.y > Mathf.Abs(aim.x))
            gun.sortingOrder = 0;

        if (canShoot && mouse.leftButton.isPressed)
            StartCoroutine(Shoot());
    }

    IEnumerator Shoot()
    {
        canShoot = false;
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        yield return new WaitForSeconds(shotDelay);
        canShoot = true;
    }
}
