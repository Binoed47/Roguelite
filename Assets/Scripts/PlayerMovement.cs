using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float speed = 5f;

    Rigidbody2D rb;
    Animator anim;
    InputAction move;
    Vector2 moveDir;
    float knockbackUntil;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        move = InputSystem.actions.FindAction("Player/Move");
    }

    void Update()
    {
        moveDir = move.ReadValue<Vector2>();
        anim.SetBool("Running", moveDir.sqrMagnitude > 0.01f);
    }

    void FixedUpdate()
    {
        if (Time.time < knockbackUntil)
            return;

        rb.linearVelocity = Vector2.ClampMagnitude(moveDir, 1f) * speed;
    }

    public void KnockBack(Vector2 direction, float force)
    {
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(direction * force, ForceMode2D.Impulse);
        knockbackUntil = Time.time + 0.12f;
    }
}
