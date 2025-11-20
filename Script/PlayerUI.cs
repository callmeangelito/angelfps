using UnityEngine;
using TMPro;

public class PlayerUI : MonoBehaviour
{
    public PlayerHealth player;
    public TMP_Text vidaTexto;

    void Update()
    {
        vidaTexto.text = "Vida: " + player.vidas;
    }
}
