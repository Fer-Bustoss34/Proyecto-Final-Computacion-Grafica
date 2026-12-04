using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float lifeTime = 3f;

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyHealth health = other.GetComponentInParent<EnemyHealth>();
            if (health != null) health.Hit();
            Destroy(gameObject);
        }
        else if (other.CompareTag("Platform"))
        {
            Destroy(gameObject); 
        }
    }
}
