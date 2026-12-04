using UnityEngine;

public class Abrir_Paneles : MonoBehaviour
{
    // Bloque de variables

    public bool estaEncendido = false; // Un = significa asignación
    public GameObject panelOpciones;

         
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Me aseguro de que las variables inician en el  estado en el que deberían
        estaEncendido = false;
        panelOpciones.SetActive(false);
        
    }
    public void AbrirPanel()
    {
        if(estaEncendido == false) // == Significa comparacion
        {
            estaEncendido = true;
          
            Debug.Log("Esta encendido el panel");

            // Encendemos panel
            panelOpciones.SetActive(true);
        }
        else
        {
            estaEncendido = false;
            Debug.Log("Esta apagado el panel");
            // Apagamos panel
            panelOpciones.SetActive(false);
        }
    }

    
}
