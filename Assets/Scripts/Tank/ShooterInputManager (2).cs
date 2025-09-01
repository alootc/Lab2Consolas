using UnityEngine;
using UnityEngine.InputSystem; 

public class ShooterInputManager : MonoBehaviour
{
    public float rotationSpeed = 120f;
    public float maxPitch = 30f;
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float shootCooldown = 0.5f;
    public float bulletForce = 10f;

    private Rigidbody rb;
    private float pitch = 0f;
    private float yaw = 0f;
    private float lastShootTime = 0f;
    private Vector2 aimInput;

    public Transform driver;
    public Vector3 offset = new Vector3(0f, 1f, 0f);

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    public void OnAim(InputAction.CallbackContext context)
    {
        aimInput = context.ReadValue<Vector2>();
    }

    public void OnShoot(InputAction.CallbackContext context)
    {
        if (context.performed && Time.time >= lastShootTime + shootCooldown)
        {
            Shoot();
        }
    }

    void FixedUpdate()
    {
        if (driver == null) return;
     
        transform.position = driver.position + offset;
       
        yaw += aimInput.x * rotationSpeed * Time.fixedDeltaTime;
        pitch += aimInput.y * rotationSpeed * Time.fixedDeltaTime;
        pitch = Mathf.Clamp(pitch, -maxPitch, maxPitch);

        Quaternion targetRotation = Quaternion.Euler(pitch, yaw, 0f);
        rb.MoveRotation(targetRotation);
    }

    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null) return;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        Rigidbody bulletRb = bullet.GetComponent<Rigidbody>();

        if (bulletRb != null)
        {
            bulletRb.AddForce(firePoint.forward * bulletForce, ForceMode.Impulse);
        }
        lastShootTime = Time.time;
    }
}
