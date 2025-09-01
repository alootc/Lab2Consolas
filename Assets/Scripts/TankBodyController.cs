// TankBodyController.cs
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class TankBodyController : MonoBehaviour
{
    [Header("Input (Player 1 - Cuerpo)")]
    public PlayerInput playerInput;           // Este PlayerInput debe usar el Action Map "Body"
    [Tooltip("Nombre de la acción Vector2 para mover (y=adelante/atrás, x=giro).")]
    public string moveActionName = "Move";

    [Header("Movimiento")]
    public float moveSpeed = 6f;              // m/s
    public float turnSpeed = 90f;             // grados/seg

    private Rigidbody rb;
    private InputAction moveAction;
    private Vector2 move; // x = giro, y = adelante/atrás

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (playerInput == null) playerInput = GetComponent<PlayerInput>();
    }

    private void OnEnable()
    {
        if (playerInput != null)
        {
            moveAction = playerInput.actions[moveActionName];
            if (moveAction != null) moveAction.Enable();
        }
    }

    private void OnDisable()
    {
        if (moveAction != null) moveAction.Disable();
    }

    private void Update()
    {
        move = moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
    }

    private void FixedUpdate()
    {
        // Traslación
        Vector3 forward = transform.forward * (move.y * moveSpeed);
        Vector3 newPos = rb.position + forward * Time.fixedDeltaTime;
        rb.MovePosition(newPos);

        // Rotación del cuerpo (yaw)
        float yaw = move.x * turnSpeed * Time.fixedDeltaTime;
        Quaternion delta = Quaternion.Euler(0f, yaw, 0f);
        rb.MoveRotation(rb.rotation * delta);
    }
}
