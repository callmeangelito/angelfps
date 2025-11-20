using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Stats")]
    public int vida = 2;
    public float velocidad = 1.2f;
    public float rangoAtaque = 6f;
    public float tiempoEntreDisparos = 1.5f;

    [Header("Ataque")]
    public GameObject bolaPrefab;
    public Transform puntoDisparo;

    [Header("Impacto Visual")]
    public GameObject efectoImpacto;

    // 🔊 SONIDO DE IMPACTO
    public AudioSource audioSource;
    public AudioClip impactSound;

    private Transform objetivo;
    private Rigidbody rb;
    private bool muerto = false;
    private float tiempoDisparo;

    void Start()
    {
        objetivo = Camera.main.transform;

        rb = GetComponent<Rigidbody>();

        // Mientras esté vivo, no usar física
        rb.useGravity = false;
        rb.isKinematic = true;

        tiempoDisparo = 0;
    }

    void Update()
    {
        if (muerto) return;

        // Movimiento hacia el jugador
        Vector3 dir = objetivo.position - transform.position;
        dir.y = 0;
        transform.position += dir.normalized * velocidad * Time.deltaTime;
        transform.LookAt(objetivo);

        // Distancia al jugador
        float distancia = Vector3.Distance(transform.position, objetivo.position);

        // Si está dentro del rango → disparar
        if (distancia <= rangoAtaque)
        {
            tiempoDisparo -= Time.deltaTime;

            if (tiempoDisparo <= 0)
            {
                DispararBola();
                tiempoDisparo = tiempoEntreDisparos;
            }
        }
    }

    void DispararBola()
    {
        if (bolaPrefab == null || puntoDisparo == null) return;

        GameObject bola = Instantiate(bolaPrefab, puntoDisparo.position, Quaternion.identity);
        Rigidbody rbBola = bola.GetComponent<Rigidbody>();

        Vector3 dir = (objetivo.position - puntoDisparo.position).normalized;
        rbBola.linearVelocity = dir * 10f;

        Destroy(bola, 5f);
    }

    public void RecibirDaño(int dmg)
    {
        if (muerto) return;

        vida -= dmg;
        Debug.Log("Vida enemigo = " + vida);

        // 💥 SONIDO DE IMPACTO
        if (audioSource != null && impactSound != null)
            audioSource.PlayOneShot(impactSound);

        // 💥 EFECTO VISUAL
        if (efectoImpacto != null)
            Instantiate(efectoImpacto, transform.position + Vector3.up * 1f, Quaternion.identity);

        if (vida <= 0)
            Morir();
    }

    void Morir()
    {
        muerto = true;

        // Activar física para que caiga
        rb.isKinematic = false;
        rb.useGravity = true;

        Debug.Log("ENEMIGO MUERTO");

        // Detener movimiento/ataque
        enabled = false;

        Destroy(gameObject, 4f);
    }
}
