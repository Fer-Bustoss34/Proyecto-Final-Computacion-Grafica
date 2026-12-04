using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int maxHits = 5;
    private int _hits = 0;

    private void OnEnable()  { PlayerController.OnPlayerRespawn += ResetHealth; }
    private void OnDisable() { PlayerController.OnPlayerRespawn -= ResetHealth; }

    private void ResetHealth()
    {
        _hits = 0;
    }

    public void Hit()
    {
        _hits++;

        // Reutiliza tu animación de daño, según el tipo de enemigo
        if (TryGetComponent(out Enemy_1_Movement e1)) e1.TakeDamage();
        if (TryGetComponent(out Enemy_2_Movement e2)) e2.TakeDamage();

        if (_hits >= maxHits)
        {
            Destroy(gameObject);
        }
    }
}