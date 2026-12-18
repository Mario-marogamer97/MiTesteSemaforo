using UnityEngine;
using System.Collections;

public class ApagadoForzoso : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    // Vamos ha añadir un boton de apagado en el juego
    public void CerrarJuego()
    {
        Debug.Log("Saliendo del juego"); // Un mensaje dpara verificar que el programa se cierra
        Application.Quit(); // Este codigo cierra el programa
    }
}
