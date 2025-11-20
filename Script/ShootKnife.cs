using UnityEngine;

public class ShootKnife : MonoBehaviour
{
    public GameObject cuchillaPrefab;
    public float force = 40f;
    public Transform shootPoint;

    // 🔊 SONIDO DE DISPARO
    public AudioSource audioSource;
    public AudioClip shootSound;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            // 🔫 Crear cuchilla
            GameObject knife = Instantiate(cuchillaPrefab, shootPoint.position, shootPoint.rotation);
            Rigidbody rb = knife.GetComponent<Rigidbody>();

            rb.useGravity = false;
            rb.isKinematic = false;
            rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

            rb.linearVelocity = shootPoint.forward * force;

            // 💥 Reproducir sonido
            if (audioSource != null && shootSound != null)
                audioSource.PlayOneShot(shootSound);

            Destroy(knife, 4f);
        }
    }
}
