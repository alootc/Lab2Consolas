using UnityEngine;

public class Bullet : MonoBehaviour
{
    public int damage = 10;
    public float lifetime = 3f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void OnCollisionEnter(Collision collision)
    {
        // No destruir balas al chocar con el jugador que disparó
        if (collision.gameObject.CompareTag("Player") &&
            gameObject.CompareTag("PlayerBullet"))
        {
            return;
        }

        if (collision.gameObject.CompareTag("Enemy") ||
            collision.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }

}
