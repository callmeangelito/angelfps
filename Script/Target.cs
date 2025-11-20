using UnityEngine;

public class Target : MonoBehaviour
{
    public int puntos = 10;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Knife"))
        {
            // Sumar puntos
            ScoreSystem.instance.AddScore(puntos);

            // Destruir proyectil y diana
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
    }
}
