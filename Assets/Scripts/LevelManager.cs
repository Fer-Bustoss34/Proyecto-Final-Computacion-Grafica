using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LevelManager : MonoBehaviour
{
    [Header("Escena que se carga al terminar")]
    public string siguienteEscena;

    [Header("Segundos de espera antes de cambiar")]
    public float retraso = 2f;

    private EnemyHealth[] enemigos;
    private bool terminado = false;

    void Start()
    {
        enemigos = FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None);
    }

    void Update()
    {
        if (terminado || enemigos.Length == 0) return;

        // Si queda algun enemigo vivo, seguimos jugando
        foreach (EnemyHealth e in enemigos)
        {
            if (e != null && e.gameObject.activeInHierarchy)
                return;
        }

        // Ya no queda ninguno
        terminado = true;
        StartCoroutine(CargarSiguiente());
    }

    IEnumerator CargarSiguiente()
    {
        yield return new WaitForSeconds(retraso);
        SceneManager.LoadScene(siguienteEscena);
    }
}