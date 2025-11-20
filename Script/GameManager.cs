using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Canvas Victoria")]
    public GameObject canvasVictoria;
    public TMP_Text textoFinal;
    public float tiempoEspera = 4f;

    void Awake()
    {
        instance = this; // ahora NO persiste entre escenas
    }

    public void MostrarPantallaVictoria(int scoreFinal)
    {
        if (canvasVictoria != null)
        {
            canvasVictoria.SetActive(true);

            int vidas = PlayerHealth.instance != null
                ? PlayerHealth.instance.vidas
                : 0;

            textoFinal.text =
                "Ha completado el nivel\n" +
                "Vidas: " + vidas + "\n" +
                "Puntaje: " + scoreFinal ;
                  


            StartCoroutine(CambiarNivel());
        }
        else
        {
            Debug.LogError("❌ CanvasVictoria ES NULL — No existe en esta escena.");
        }
    }

    System.Collections.IEnumerator CambiarNivel()
    {
        yield return new WaitForSeconds(tiempoEspera);

        string actual = SceneManager.GetActiveScene().name;

        if (actual == "01 Galeria de tiro")
        {
            SceneManager.LoadScene("02 Galeria de tiro");
            if (ScoreSystem.instance != null)
                ScoreSystem.instance.ReiniciarScore();
        }
        else
        {
            Debug.Log("Último nivel completado.");
        }
    }
}
