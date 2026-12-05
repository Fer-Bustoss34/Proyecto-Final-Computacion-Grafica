using UnityEngine;
using System.Collections;

public class Enemy_1_Movement : MonoBehaviour
{
    [SerializeField] private float speed = 3f;
    [SerializeField] private float detectionRange = 6f;
    [SerializeField] private float attackRange = 1f;   // distancia a la que empieza a atacar
    [SerializeField] private float hurtDuration = 0.4f;
    [SerializeField] private bool hasHurtAnimation = false;

    private Transform _player;
    private Rigidbody2D _rb;
    private SpriteRenderer _sr;
    private Animator _anim;
    private Vector3 _startPos;
    private float _direction = 0f;
    private bool _isHurt = false;
    private bool _inAttack = false;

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
        _inAttack = false;
        _anim.SetBool("inAttack", false);
    }

    void Update()
    {
        if (_player == null) return;

        float distance = Vector2.Distance(transform.position, _player.position);
        float towardsPlayer = _player.position.x > transform.position.x ? 1f : -1f;

        if (distance <= attackRange)
        {
            // Pegado al jugador: se detiene, lo mira y ataca
            _inAttack = true;
            _direction = 0f;
            _sr.flipX = towardsPlayer < 0;
        }
        else if (distance <= detectionRange)
        {
            // Lo ve pero está lejos: lo persigue
            _inAttack = false;
            _direction = towardsPlayer;
            _sr.flipX = _direction < 0;
        }
        else
        {
            _inAttack = false;
            _direction = 0f;
        }

        _anim.SetBool("inAttack", _inAttack);
        _anim.SetFloat("movement", Mathf.Abs(_direction));
    }

    private void FixedUpdate()
    {
        _rb.linearVelocity = new Vector2(_direction * speed, _rb.linearVelocity.y);
    }

    public void TakeDamage()
    {
        if (_isHurt) return;
        StartCoroutine(HurtRoutine());
    }

    private IEnumerator HurtRoutine()
    {
        _isHurt = true;
        if (hasHurtAnimation) _anim.SetBool("GetsHurt", true);
        yield return new WaitForSeconds(hurtDuration);
        if (hasHurtAnimation) _anim.SetBool("GetsHurt", false);
        _isHurt = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}