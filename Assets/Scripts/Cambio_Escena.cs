using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class cambioescena : MonoBehaviour
{
    public int SceneIndex;
    public string SceneName;
    // Start is called before the first frame update
    // Esta funcion hace el cambio de escena a la escena Semaforo

    public void InMenu()
    {
        SceneManager.LoadScene("Semaforo");
    }
    
    // Esta funcion hace que valla a 
    public void BackEscene()
    {
        SceneManager.LoadScene("Menu");
    }

    public void Reiniciar()
    {
        SceneManager.LoadScene("Semaforo");
    }
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
  
   /* public void CambiarDeEscenaPorNombre()
    {
        SceneManager.LoadScene("Semaforo");
    }*/
}
