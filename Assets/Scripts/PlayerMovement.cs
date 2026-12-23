using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float speed = 5f;
    [SerializeField] float dashSpeed = 16f;
    [SerializeField] float dashDuration = 0.14f;
    [SerializeField] float dashCooldown = 1f;

    Rigidbody2D rb;
    Animator anim;
    InputAction move;
    Vector2 moveDir;
    float knockbackUntil;
    Vector2 dashDirection;
    float dashUntil;
    float nextDash;
    SpriteRenderer body;
    readonly SpriteRenderer[] trail = new SpriteRenderer[3];

    public float DashCharge
    {
        get
        {
            if (Time.time >= nextDash)
                return 1f;

            return 1f - (nextDash - Time.time) / dashCooldown;
        }
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        move = InputSystem.actions.FindAction("Player/Move");
        body = GetComponent<SpriteRenderer>();
        for (int i = 0; i < trail.Length; i++)
        {
            SpriteRenderer echo = new GameObject("Dash Echo").AddComponent<SpriteRenderer>();
            echo.transform.SetParent(transform.parent);
            echo.transform.localScale = transform.localScale;
            echo.sharedMaterial = body.sharedMaterial;
            echo.sortingLayerID = body.sortingLayerID;
            echo.sortingOrder = body.sortingOrder - 1;
            echo.enabled = false;
            trail[i] = echo;
        }
    }

    public void IncreaseSpeed()
    {
        speed += 0.5f;
    }

    void Update()
    {
        moveDir = move.ReadValue<Vector2>();
        bool moving = moveDir.sqrMagnitude > 0.01f;
        anim.SetBool("Running", moving || Time.time < dashUntil);

        if (!moving || Time.timeScale == 0 || Time.time < nextDash || Time.time < knockbackUntil)
            return;

        if (Keyboard.current?.spaceKey.wasPressedThisFrame != true)
            return;

        dashDirection = moveDir.normalized;
        dashUntil = Time.time + dashDuration;
        nextDash = Time.time + dashCooldown;
        StartCoroutine(DashTrail());
    }

    IEnumerator DashTrail()
    {
        foreach (SpriteRenderer echo in trail)
        {
            if (Time.time >= dashUntil)
                break;

            echo.transform.SetPositionAndRotation(transform.position, transform.rotation);
            echo.sprite = body.sprite;
            echo.flipX = body.flipX;
            StartCoroutine(Fade(echo));
            yield return new WaitForSeconds(dashDuration / trail.Length);
        }
    }

    IEnumerator Fade(SpriteRenderer echo)
    {
        echo.enabled = true;
        for (float t = 0; t < 0.16f; t += Time.deltaTime)
        {
            echo.color = new Color(1f, 0.8f, 0.45f, 0.55f * (1f - t / 0.16f));
            yield return null;
        }
        echo.enabled = false;
    }

    void OnDisable()
    {
        ClearTrail();
    }

    void ClearTrail()
    {
        StopAllCoroutines();
        foreach (SpriteRenderer echo in trail)
            if (echo)
                echo.enabled = false;
    }

    void FixedUpdate()
    {
        if (Time.time < knockbackUntil)
            return;

        if (Time.time < dashUntil)
            rb.linearVelocity = dashDirection * dashSpeed;
        else
            rb.linearVelocity = Vector2.ClampMagnitude(moveDir, 1f) * speed;
    }

    public void ResetPosition()
    {
        ClearTrail();
        knockbackUntil = 0;
        dashUntil = 0;
        nextDash = 0;
        rb.position = Vector2.zero;
        rb.linearVelocity = Vector2.zero;
    }

    public void KnockBack(Vector2 push)
    {
        dashUntil = 0;
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(push, ForceMode2D.Impulse);
        knockbackUntil = Time.time + 0.12f;
    }
}
