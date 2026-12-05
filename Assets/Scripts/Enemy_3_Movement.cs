using UnityEngine;
using System.Collections;

public class Enemy_3_Movement : MonoBehaviour
{
    [SerializeField] private float speed = 3f;
    [SerializeField] private float detectionRange = 6f;
    [SerializeField] private float stopDistance = 0.5f;

    [Header("Saltos")]
    [SerializeField] private float jumpForce = 6f;       // altura de cada salto
    [SerializeField] private float jumpInterval = 1.2f;  // segundos entre saltos
    [SerializeField] private float jumpIntervalRandom = 0.4f; // variación aleatoria para que sea impredecible

    [Header("Daño")]
    [SerializeField] private float hurtDuration = 0.4f;
    [SerializeField] private bool hasHurtAnimation = false;

    private Transform _player;
    private Rigidbody2D _rb;
    private SpriteRenderer _sr;
    private Animator _anim;
    private Vector3 _startPos;
    private float _direction = 0f;
    private bool _isHurt = false;
    private bool _isGrounded = false;
    private float _nextJumpTime = 0f;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _sr = GetComponent<SpriteRenderer>();
        _anim = GetComponent<Animator>();
        _startPos = transform.position;

        GameObject p = GameObject.FindWithTag("Player");
        if (p != null) _player = p.transform;
    }

    private void OnEnable()  { PlayerController.OnPlayerRespawn += ResetPosition; }
    private void OnDisable() { PlayerController.OnPlayerRespawn -= ResetPosition; }

    private void ResetPosition()
    {
        transform.position = _startPos;
        _rb.linearVelocity = Vector2.zero;
        _direction = 0f;
        _nextJumpTime = 0f;
    }

    void Update()
    {
        if (_player == null) return;

        float distance = Vector2.Distance(transform.position, _player.position);

        if (distance <= detectionRange && distance > stopDistance)
        {
            _direction = _player.position.x > transform.position.x ? 1f : -1f;
            _sr.flipX = _direction < 0;

            // Salta cada cierto tiempo, solo si está en el suelo
            if (_isGrounded && Time.time >= _nextJumpTime)
            {
                Jump();
            }
        }
        else
        {
            _direction = 0f;
        }

        if (_anim != null) _anim.SetFloat("movement", Mathf.Abs(_direction));
    }

    private void FixedUpdate()
    {
        _rb.linearVelocity = new Vector2(_direction * speed, _rb.linearVelocity.y);
    }

    private void Jump()
    {
        _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, jumpForce);
        _isGrounded = false;
        _nextJumpTime = Time.time + jumpInterval + Random.Range(-jumpIntervalRandom, jumpIntervalRandom);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Platform")) return;

        foreach (ContactPoint2D contacto in collision.contacts)
        {
            if (contacto.normal.y > 0.5f)
            {
                _isGrounded = true;
                return;
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Platform"))
            _isGrounded = false;
    }

    public void TakeDamage()
    {
        if (_isHurt) return;
        StartCoroutine(HurtRoutine());
    }

    private IEnumerator HurtRoutine()
    {
        _isHurt = true;
        if (hasHurtAnimation && _anim != null) _anim.SetBool("GetsHurt", true);
        yield return new WaitForSeconds(hurtDuration);
        if (hasHurtAnimation && _anim != null) _anim.SetBool("GetsHurt", false);
        _isHurt = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}