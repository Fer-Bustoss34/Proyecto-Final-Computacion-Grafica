using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    [SerializeField] private float lifeTime = 5f;
    [SerializeField] private bool debugLogs = false;

    private bool _hasHit = false;

    private void Awake()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col == null)
        {
            Debug.LogWarning("EnemyBullet: la bala no tiene ningún Collider 2D.");
            return;
        }
        col.isTrigger = true;
    }

    private void OnEnable()  { PlayerController.OnPlayerRespawn += DestroySelf; }
    private void OnDisable() { PlayerController.OnPlayerRespawn -= DestroySelf; }

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void DestroySelf()
    {
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        HandleHit(other.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        HandleHit(collision.gameObject);
    }

    private void HandleHit(GameObject other)
    {
        if (_hasHit) return;


        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player == null) return;

        if (debugLogs) Debug.Log($"EnemyBullet golpeó a '{other.name}'");

        _hasHit = true;
        player.TakeDamage();
        Destroy(gameObject);
    }
}