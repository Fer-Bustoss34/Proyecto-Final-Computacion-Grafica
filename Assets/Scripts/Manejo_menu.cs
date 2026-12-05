using UnityEngine;
using UnityEngine.SceneManagement;

public class Manejo_menu : MonoBehaviour
{
    public void Jugar()
    {
        SceneManager.LoadScene("Introduccion");
    }

    public void Salir()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }
}