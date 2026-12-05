using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int maxHits = 5;
    private int _hits = 0;

    public void Hit()
    {
        _hits++;

        // Reutiliza la animación de daño, según el tipo de enemigo
        if (TryGetComponent(out Enemy_1_Movement e1)) e1.TakeDamage();
        if (TryGetComponent(out Enemy_2_Movement e2)) e2.TakeDamage();
        if (TryGetComponent(out Enemy_3_Movement e3)) e3.TakeDamage();

        if (_hits >= maxHits)
        {
            gameObject.SetActive(false);   // se desactiva en vez de destruirse
        }
    }

    // Lo llama el PlayerController al reaparecer
    public void ResetEnemy()
    {
        _hits = 0;
        gameObject.SetActive(true);
    }
}