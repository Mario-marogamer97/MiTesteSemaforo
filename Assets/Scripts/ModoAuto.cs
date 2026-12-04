using UnityEngine;
using System.Collections;

public class ModoAuto : MonoBehaviour
{
    // Bloque de variables
    public GameObject[] bloquesColores;

    public GameObject[] fondosAuto;
    private bool flag; // Es un booleano que es como un buzon americano con banderita
    private Coroutine miCorrutina;

    // Corrutina
    private IEnumerator FuncionAutomatico()
    {
        CambiarVerde();
        // Esperar
        yield return new WaitForSeconds(2.5f);
        CambiarAmarillo();
        // Esperar
        yield return new WaitForSeconds(2.5f);
        CambiarRojo();
        // Esperar
        yield return new WaitForSeconds(2.5f);
        flag = false;
        IniciarAutomatico();

    }
    // Para poder usar la corrutina con un objeto de fuera como un boton hay que hacer una funcion que inicie la corrutina
    public void IniciarAutomatico()
    {
        // Si mi bandera esta bajada levantamos la bandera para que solo se pueda llamar una vez
        if(flag == false)
        {
            flag = true;
            // Llama a la corrutina
            miCorrutina = StartCoroutine(FuncionAutomatico());
        }
        
    }

    public void DetenerCorrutinas()
    {
        // Detiene todas las corrutinas que estén activas en la escena
        StopAllCoroutines();
    }

    public void DetenerUnaCorrutina()
    {
        if(miCorrutina != null)
        {
            // Detiene la corrutina que le  he especificado, en este caso miCorrutina
            StopCoroutine(miCorrutina);
            // Buena practica
            miCorrutina = null;
            flag = false;
        }
        
    }




    public void CambiarRojo()
    {
        // Cojo el indice 1 del array que sé que es el rojo y lo enciendo
        // Cojo los indices 0 y 2 que son el bloque amarillo y bloque verde y los apago
        bloquesColores[0].SetActive(false);
        bloquesColores[1].SetActive(true);
        bloquesColores[2].SetActive(false);

        // Cambia al fondo de forma automatica
        fondosAuto[0].SetActive(false);
        fondosAuto[1].SetActive(false);
        fondosAuto[2].SetActive(true);
        fondosAuto[3].SetActive(false);
    }
    
    public void CambiarVerde()
    {
        // Cojo el indice 2 del array que sé que es el verde y lo enciendo
        // Cojo los indices 0 y 1 que son el bloque amarillo y bloque rojo y los apago
        bloquesColores[0].SetActive(false);
        bloquesColores[1].SetActive(false);
        bloquesColores[2].SetActive(true);

        // Cambia al fondo de forma automatica
        fondosAuto[0].SetActive(true);
        fondosAuto[1].SetActive(false);
        fondosAuto[2].SetActive(false);
        fondosAuto[3].SetActive(false);
    }

    public void CambiarAmarillo()
    {
        // Cojo el indice 0 del array que sé que es el amarillo y lo enciendo
        // Cojo los indices 1 y 2 que son el bloque rojo y bloque verde y los apago
        bloquesColores[0].SetActive(true);
        bloquesColores[1].SetActive(false);
        bloquesColores[2].SetActive(false);

        // Cambia al fondo de forma automatica
        fondosAuto[0].SetActive(false);
        fondosAuto[1].SetActive(true);
        fondosAuto[2].SetActive(false);
        fondosAuto[3].SetActive(false);
    }

    

}
