using UnityEngine;

public class DemonBall : MonoBehaviour
{
    public float speed = 15f;
    public int damage = 1;

    private Vector3 direccion;
    private Transform player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;

        // APUNTA AL PECHO DEL PLAYER
        Vector3 objetivo = player.position + Vector3.up * 1.0f;

        direccion = (objetivo - transform.position).normalized;

        // VELOCIDAD REAL
        GetComponent<Rigidbody>().linearVelocity = direccion * speed;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth.instance.RecibirDaño(damage);
            Destroy(gameObject);
        }

        // destruye la bola al tocar cualquier cosa
        if (!other.CompareTag("Enemy") && !other.CompareTag("Knife"))
            Destroy(gameObject);
    }
}
