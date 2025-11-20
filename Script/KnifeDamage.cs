using UnityEngine;

public class KnifeDamage : MonoBehaviour
{
    public int daño = 1;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            Enemy enemigo = other.GetComponent<Enemy>();
            if (enemigo != null)
            {
                enemigo.RecibirDaño(daño);
                Debug.Log("Impacto cuchilla! Vida del enemigo: " + enemigo.vida);
            }

            Destroy(gameObject);
        }
    }
}
