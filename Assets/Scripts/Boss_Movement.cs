using UnityEngine;

public class Boss_Movement : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float speed = 2f;           
    [SerializeField] private float patrolDistance = 4f;   
    [SerializeField] private float moveInterval = 3f;     

    [Header("Disparo")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;         
    [SerializeField] private float shootInterval = 2.5f;  
    [SerializeField] private float bulletSpeed = 6f;
    [SerializeField] private float bulletScale = 2f;      
    [SerializeField] private float shootRange = 12f;      

    [Header("Orientación")]
    [SerializeField] private bool spriteFacesRight = true; 

    private Transform _player;
    private SpriteRenderer _sr;
    private Vector3 _startPos;
    private Vector3 _firePointBaseLocalPos;
    private float _leftX;
    private float _rightX;
    private bool _goingRight = true;
    private bool _isMoving = false;
    private float _moveTimer;
    private float _shootTimer;

    private void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
        _startPos = transform.position;
        _leftX = _startPos.x - patrolDistance;
        _rightX = _startPos.x + patrolDistance;

        if (firePoint != null) _firePointBaseLocalPos = firePoint.localPosition;

        GameObject p = GameObject.FindWithTag("Player");
        if (p != null) _player = p.transform;

        _moveTimer = moveInterval;
        _shootTimer = shootInterval;
    }

    private void OnEnable()  { PlayerController.OnPlayerRespawn += ResetBoss; }
    private void OnDisable() { PlayerController.OnPlayerRespawn -= ResetBoss; }

    private void ResetBoss()
    {
        transform.position = _startPos;
        _goingRight = true;
        _isMoving = false;
        _moveTimer = moveInterval;
        _shootTimer = shootInterval;
    }

    private void Update()
    {
        HandleMovement();
        HandleShooting();
        FacePlayer();
    }

    private void HandleMovement()
    {
        if (!_isMoving)
        {
            _moveTimer -= Time.deltaTime;
            if (_moveTimer <= 0f) _isMoving = true;
            return;
        }

        float targetX = _goingRight ? _rightX : _leftX;
        float newX = Mathf.MoveTowards(transform.position.x, targetX, speed * Time.deltaTime);
        transform.position = new Vector3(newX, transform.position.y, transform.position.z);

        if (Mathf.Abs(newX - targetX) < 0.01f)
        {
            _isMoving = false;
            _goingRight = !_goingRight;
            _moveTimer = moveInterval;
        }
    }

    private void HandleShooting()
    {
        if (_player == null || bulletPrefab == null || firePoint == null) return;

        _shootTimer -= Time.deltaTime;
        if (_shootTimer > 0f) return;

        float distance = Vector2.Distance(transform.position, _player.position);
        if (shootRange > 0f && distance > shootRange) return; 

        Shoot();
        _shootTimer = shootInterval;
    }

    private void Shoot()
    {
        Vector2 direction = ((Vector2)_player.position - (Vector2)firePoint.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.Euler(0f, 0f, angle));
        bullet.transform.localScale *= bulletScale;

        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = direction * bulletSpeed;
        }
    }

    private void FacePlayer()
    {
        if (_player == null || _sr == null) return;

        bool playerIsLeft = _player.position.x < transform.position.x;
        _sr.flipX = spriteFacesRight ? playerIsLeft : !playerIsLeft;


        if (firePoint != null)
        {
            float x = playerIsLeft ? -Mathf.Abs(_firePointBaseLocalPos.x) : Mathf.Abs(_firePointBaseLocalPos.x);
            firePoint.localPosition = new Vector3(x, _firePointBaseLocalPos.y, _firePointBaseLocalPos.z);
        }
    }

    private void OnDrawGizmosSelected()
    {
        float center = Application.isPlaying ? _startPos.x : transform.position.x;
        Vector3 y = new Vector3(0f, transform.position.y, 0f);

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(new Vector3(center - patrolDistance, y.y, 0f), new Vector3(center + patrolDistance, y.y, 0f));

        Gizmos.color = Color.red;
        if (shootRange > 0f) Gizmos.DrawWireSphere(transform.position, shootRange);
    }
}