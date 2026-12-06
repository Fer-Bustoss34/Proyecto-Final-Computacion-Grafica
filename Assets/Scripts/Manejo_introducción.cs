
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

        paginaActual = 0;

        MostrarPagina();
    }

    public void Continuar()
    {

        paginaActual++;


        if (paginaActual < paneles.Length)
        {
            MostrarPagina();
        }
        else
        {

            SceneManager.LoadScene("Level1");
        }
    }

    void MostrarPagina()
    {
   
        for (int i = 0; i < paneles.Length; i++)
        {
            paneles[i].SetActive(false);
        }

  
        paneles[paginaActual].SetActive(true);

  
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
