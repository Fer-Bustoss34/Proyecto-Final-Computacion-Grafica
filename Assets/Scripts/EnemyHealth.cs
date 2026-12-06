using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int maxHits = 5;
    [SerializeField] private int points = 100;   // NUEVO: puntos que da al morir
    private int _hits = 0;

    public void Hit()
    {
        _hits++;

        if (TryGetComponent(out Enemy_1_Movement e1)) e1.TakeDamage();
        if (TryGetComponent(out Enemy_2_Movement e2)) e2.TakeDamage();
        if (TryGetComponent(out Enemy_3_Movement e3)) e3.TakeDamage();

        if (_hits >= maxHits)
        {
            // NUEVO: sumar puntos
            if (ScoreManager.Instance != null)
                ScoreManager.Instance.AddPoints(points);

            gameObject.SetActive(false);
        }
    }

    public void ResetEnemy()
    {
        _hits = 0;
        gameObject.SetActive(true);
    }
}