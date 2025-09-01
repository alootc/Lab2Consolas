// TankTurretController.cs
using UnityEngine;
using UnityEngine.InputSystem;

public class TankTurretController : MonoBehaviour
{
    [Header("Referencias")]
    public Transform turret;              // Asigna el objeto de la torreta
    public Transform muzzle;              // Punto de salida de la bala
    public GameObject bulletPrefab;       // Prefab de Bullet
    public float bulletSpeed = 25f;
    public float fireCooldown = 0.25f;

    [Header("Input (Player 2 - Torreta)")]
    public PlayerInput playerInput;       // PlayerInput distinto al del cuerpo, usa Action Map "Turret"
    public string aimActionName = "Aim";  // Vector2 (x rota izquierda/derecha)
    public string fireActionName = "Fire";// Button

    [Header("Rotaci�n")]
    public float turretTurnSpeed = 120f;  // grados/seg

    private InputAction aimAction;
    private InputAction fireAction;
    private float cooldownTimer;

    private void Awake()
    {
        if (playerInput == null) playerInput = GetComponent<PlayerInput>();
        if (turret == null) turret = transform;
    }

    private void OnEnable()
    {
        if (playerInput != null)
        {
            aimAction = playerInput.actions[aimActionName];
            fireAction = playerInput.actions[fireActionName];
            if (aimAction != null) aimAction.Enable();
            if (fireAction != null) fireAction.Enable();
        }
    }

    private void OnDisable()
    {
        if (aimAction != null) aimAction.Disable();
        if (fireAction != null) fireAction.Disable();
    }

    private void Update()
    {
        cooldownTimer -= Time.deltaTime;

        // Rotaci�n de torreta: usamos axis X del Aim (stick horizontal derecho, por ejemplo)
        Vector2 aim = aimAction != null ? aimAction.ReadValue<Vector2>() : Vector2.zero;
        float yaw = aim.x * turretTurnSpeed * Time.deltaTime;
        turret.Rotate(0f, yaw, 0f, Space.Self);

        // Disparo
        if (fireAction != null && fireAction.WasPressedThisFrame())
        {
            TryFire();
        }
    }

    private void TryFire()
    {
        if (cooldownTimer > 0f) return;
        if (bulletPrefab == null || muzzle == null) return;

        GameObject go = Instantiate(bulletPrefab, muzzle.position, muzzle.rotation);
        Rigidbody brb = go.GetComponent<Rigidbody>();
        if (brb != null)
        {
            brb.linearVelocity = muzzle.forward * bulletSpeed;
        }

        cooldownTimer = fireCooldown;
    }
}
