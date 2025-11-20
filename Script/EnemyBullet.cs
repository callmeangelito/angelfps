using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public int daño = 1; // Cada bola quita 1 vida

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            PlayerHealth ph = collision.collider.GetComponent<PlayerHealth>();
            if (ph != null)
            {
                ph.RecibirDaño(daño);
            }
        }

        Destroy(gameObject);
    }
}
