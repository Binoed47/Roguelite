using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float speed = 5f;

    Rigidbody2D rb;
    InputAction move;
    Vector2 moveDir;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        move = InputSystem.actions.FindAction("Player/Move");
    }

    void Update()
    {
        moveDir = move.ReadValue<Vector2>();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = Vector2.ClampMagnitude(moveDir, 1f) * speed;
    }
}
