using UnityEngine;
using UnityEngine.InputSystem; 

public class DriverInputManager : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float rotationSpeed = 90f;
    public float turretRotationSpeed = 120f;

    private Vector2 movementInput;
    private Vector2 aimingInput;
    private bool fireInput;

    // Referencias
    public Transform turret;
    public Transform cannon;

    public void OnMove(InputAction.CallbackContext context)
    {
        movementInput = context.ReadValue<Vector2>();
    }

    public void OnAim(InputAction.CallbackContext context)
    {
        aimingInput = context.ReadValue<Vector2>();
    }

    public void OnFire(InputAction.CallbackContext context)
    {
        fireInput = context.performed;
    }

    void Update()
    {
        MoveTank();

        RotateTurret();

        if (fireInput)
        {
            Fire();
        }
    }

    void MoveTank()
    {
        // Movimiento hacia adelante/atrás
        float moveAmount = movementInput.y * moveSpeed * Time.deltaTime;
        transform.Translate(0, 0, moveAmount);

        float rotationAmount = movementInput.x * rotationSpeed * Time.deltaTime;
        transform.Rotate(0, rotationAmount, 0);
    }

    void RotateTurret()
    {
        if (turret != null && aimingInput.magnitude > 0.1f)
        {
            float rotation = aimingInput.x * turretRotationSpeed * Time.deltaTime;
            turret.Rotate(0, rotation, 0);
        }
    }

    void Fire()
    {
        Debug.Log("Disparando!");
    }
}
