using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class ScoreSystem : MonoBehaviour
{
    public static ScoreSystem instance;

    public int scoreActual = 0;
    public TMP_Text textoScore;
    public int scoreObjetivo = 40;

    private bool nivelCompletado = false;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            SceneManager.sceneLoaded += OnSceneLoaded; // 🔥 Detecta cambio de escena
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // 🔥 Corre AUTOMÁTICAMENTE cada vez que cargas un nivel
    void OnSceneLoaded(Scene escena, LoadSceneMode modo)
    {
        // Reiniciar score SOLO en niveles de juego
        scoreActual = 0;
        nivelCompletado = false;

        // Buscar el ScoreText del Canvas de la escena actual
        GameObject t = GameObject.Find("ScoreText");

        if (t != null)
        {
            textoScore = t.GetComponent<TMP_Text>();
            textoScore.text = "Puntos: 0";
        }
        else
        {
            Debug.LogWarning("⚠ ScoreText NO encontrado en escena: " + escena.name);
        }
    }

    public void AddScore(int puntos)
    {
        if (nivelCompletado) return;

        scoreActual += puntos;

        if (textoScore != null)
            textoScore.text = "Puntos: " + scoreActual;

        if (scoreActual >= scoreObjetivo)
        {
            nivelCompletado = true;

            Debug.Log("Puntaje llegó al objetivo → Activando CanvasVictoria...");

            if (GameManager.instance != null)
                GameManager.instance.MostrarPantallaVictoria(scoreActual);
        }
    }

    public void ReiniciarScore()
    {
        nivelCompletado = false;
        scoreActual = 0;

        if (textoScore != null)
            textoScore.text = "Puntos: 0";
    }
}
