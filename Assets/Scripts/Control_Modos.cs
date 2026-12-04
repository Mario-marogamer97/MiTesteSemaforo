using UnityEngine;

public class Control_Modos : MonoBehaviour
{
    // Bloque de variables

    public bool esAuto = false; 
    public bool esManual = false;


    

    public GameObject[] botonesLuz; // Un Array para guardar todas las luces
    public GameObject[] fondosModos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Me aseguro de que las variables inician en el  estado en el que deberían
        esAuto = false;
        esManual = false;
        botonesLuz[0].SetActive(false);
        botonesLuz[1].SetActive(false);
        botonesLuz[2].SetActive(false);
        botonesLuz[3].SetActive(false);

        fondosModos[0].SetActive(true);
        fondosModos[1].SetActive(false);
        fondosModos[2].SetActive(false);

    }
    public void MostrarBotonAuto()
    {
        if (esAuto == false) // == Significa comparacion
        {
            esAuto = true;

            Debug.Log("Esta encendido el auto");

            fondosModos[0].SetActive(false);
            fondosModos[1].SetActive(true);
            fondosModos[2].SetActive(false);
            // Encendemos el boton Auto

            botonesLuz[0].SetActive(false);
            botonesLuz[1].SetActive(false);
            botonesLuz[2].SetActive(false);
            botonesLuz[3].SetActive(true);
        }
        else
        {
            esAuto = false;
            Debug.Log("Esta apagado el auto");
            // Apagamos el boton Auto

            botonesLuz[0].SetActive(false);
            botonesLuz[1].SetActive(false);
            botonesLuz[2].SetActive(false);
            botonesLuz[3].SetActive(false);
        }
    }

    public void MostrarBotonManual()
    {
        if(esManual == false) // == Significa comparacion
        {
            esManual = true;

            Debug.Log("Esta encendido el Manual");

            fondosModos[0].SetActive(false);
            fondosModos[1].SetActive(false);
            fondosModos[2].SetActive(true);

            // Encendemos los botones Manuales


            botonesLuz[0].SetActive(false);
            botonesLuz[1].SetActive(true);
            botonesLuz[2].SetActive(false);
            botonesLuz[3].SetActive(false);

        }
        else
        {
            esManual = false;
            Debug.Log("Esta apagado el Manual");
            // Apagamos los botones Manuales

            botonesLuz[0].SetActive(false);
            botonesLuz[1].SetActive(false);
            botonesLuz[2].SetActive(false);
            botonesLuz[3].SetActive(false);

        }
    }

    public void ComprobarModos(int modo)
    {
        if(modo == 1)
        {
            esAuto = false;
            esManual = true;
            MostrarBotonAuto();
        } else if(modo == 2)
        {
            esAuto = true;
            esManual = false;
            MostrarBotonManual();
        }
    }

}
