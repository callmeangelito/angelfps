using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealth instance;

    public int vidas = 3;

    private void Awake()
    {
        instance = this;
    }

    public void RecibirDaño(int dmg)
    {
        vidas -= dmg;
        Debug.Log("Vidas del jugador: " + vidas);

        if (vidas <= 0)
        {
            vidas = 0;
            GameOver();
        }
    }

    void GameOver()
    {
        Debug.Log("GAME OVER");

        Time.timeScale = 0f;

        // Activar Game Over desde el manager central
        if (GameOverManager.instance != null)
        {
            GameOverManager.instance.MostrarGameOver();
        }
        else
        {
            Debug.LogError("❌ GameOverManager.instance es NULL — No existe en la escena.");
        }
    }
}
