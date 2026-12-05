
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class IntroductionManager : MonoBehaviour
{
    [Header("Paneles de la historia")]
    public GameObject[] paneles;

    [Header("Boton de continuar")]
    public Button botonContinuar;
    public TMP_Text textoBoton;

    private int paginaActual = 0;

    void Start()
    {
        // Mostrar solamente la primera pagina
        paginaActual = 0;

        MostrarPagina();
    }

    public void Continuar()
    {
        // Pasar a la siguiente pagina
        paginaActual++;

        // Comprobar si todavia hay paginas
        if (paginaActual < paneles.Length)
        {
            MostrarPagina();
        }
        else
        {
            // Termino la introduccion
            SceneManager.LoadScene("Level1");
        }
    }

    void MostrarPagina()
    {
        // Ocultar todos los paneles
        for (int i = 0; i < paneles.Length; i++)
        {
            paneles[i].SetActive(false);
        }

        // Mostrar solamente el panel actual
        paneles[paginaActual].SetActive(true);

        // Cambiar el texto del boton en la ultima pagina
        if (paginaActual == paneles.Length - 1)
        {
            textoBoton.text = "COMENZAR MISION";
        }
        else
        {
            textoBoton.text = "CONTINUAR";
        }
    }
}
