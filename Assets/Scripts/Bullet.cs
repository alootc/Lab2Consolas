// Bullet.cs
namespace TankGame
{
    using UnityEngine;

    [RequireComponent(typeof(Rigidbody), typeof(Collider))]
    public class Bullet : MonoBehaviour
    {
        [Header("Propiedades")]
        public int damage = 25;
        public float lifeTime = 5f;

        private void Start()
        {
            Destroy(gameObject, lifeTime);
        }

        private void OnCollisionEnter(Collision collision)
        {
            // Intentamos buscar componente Health en el objeto impactado
            Health h = collision.collider.GetComponentInParent<Health>();
            if (h != null)
            {
                h.ApplyDamage(damage);
            }

            Destroy(gameObject);
        }
    }
}
