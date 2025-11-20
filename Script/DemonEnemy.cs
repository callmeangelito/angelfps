using UnityEngine;

public class DemonEnemy : MonoBehaviour
{
    public Transform player;
    public float speed = 3f;
    public float stopDistance = 8f;

    [Header("Ataque")]
    public GameObject bolaPrefab;
    public Transform mano;
    public float fireRate = 1.5f;
    private float fireTimer = 0;

    [Header("Vida")]
    public int vida = 3;

    [Header("Impacto Visual")]
    public GameObject efectoImpacto;   // <<< NUEVO

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        Vector3 lookPos = player.position - transform.position;
        lookPos.y = 0;
        transform.rotation = Quaternion.LookRotation(lookPos);

        if (distance > stopDistance)
        {
            transform.position += transform.forward * speed * Time.deltaTime;
        }
        else
        {
            fireTimer += Time.deltaTime;
            if (fireTimer >= fireRate)
            {
                Disparar();
                fireTimer = 0;
            }
        }
    }

    void Disparar()
    {
        Instantiate(bolaPrefab, mano.position, mano.rotation);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Knife"))
        {
            vida--;
            Destroy(other.gameObject);

            // EFECTO DE IMPACTO
            if (efectoImpacto != null)
            {
                Instantiate(efectoImpacto, transform.position + Vector3.up * 1f, Quaternion.identity);
            }

            if (vida <= 0)
            {
                Matar();
            }
        }
    }

    void Matar()
    {
        Destroy(gameObject);
    }
}
