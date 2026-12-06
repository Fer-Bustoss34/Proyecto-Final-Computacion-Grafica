using UnityEngine;
using UnityEngine.SceneManagement;

public class Manejo_menu : MonoBehaviour
{
    public void Jugar()
    {
        SceneManager.LoadScene("Introduccion");
        ScoreManager.ResetAll();   // NUEVO
        SceneManager.LoadScene("Introduccion");
    }

    public void Salir()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }

    public void VolverAlMenu()
{
    ScoreManager.ResetAll();
    SceneManager.LoadScene("Menu_principal");
}
}