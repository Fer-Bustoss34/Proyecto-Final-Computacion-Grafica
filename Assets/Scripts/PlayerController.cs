using UnityEngine;
using System;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    // Los enemigos se suscriben a este evento para volver a su posición inicial
    public static event Action OnPlayerRespawn;

    [SerializeField] private float speed = 7f;
    [SerializeField] private float jumpforce = 8f;
    [SerializeField] private float hurtDuration = 0.4f;
    [SerializeField] private float invulnerabilityTime = 1.5f;
    [SerializeField] private int maxLives = 3;

    private Rigidbody2D _rb;
    private SpriteRenderer _sr;
    private Animator _anim;
    private float _horizontal = 0f;
    private bool _canJump = false;
    private bool _invulnerable = false;
    private int _lives;
    private Vector3 _startPos;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _sr = GetComponent<SpriteRenderer>();
        _anim = GetComponent<Animator>();
        _startPos = transform.position;
    }

    private void Start()
    {
        _lives = maxLives;
        if (LivesUI.Instance != null) LivesUI.Instance.SetLives(_lives);
    }

    void Update()
    {
        _horizontal = Input.GetAxisRaw("Horizontal");
        _anim.SetFloat("movement", Mathf.Abs(_horizontal));

        // El volteo del personaje lo controla el script Gun (según el mouse)

        if (Input.GetKeyDown(KeyCode.Space) && _canJump)
        {
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, jumpforce);
            _canJump = false;
        }

        // Solo para pruebas: H = recibir daño
        if (Input.GetKeyDown(KeyCode.H)) TakeDamage();
    }

    private void FixedUpdate()
    {
        _rb.linearVelocity = new Vector2(_horizontal * speed, _rb.linearVelocity.y);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Enemy")) TakeDamage();
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Platform")) return;

        foreach (ContactPoint2D contacto in collision.contacts)
        {
            if (contacto.normal.y > 0.5f)
            {
                _canJump = true;
                return;
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Platform"))
            _canJump = false;
    }

    public void TakeDamage()
    {
        if (_invulnerable) return;

        _lives--;
        if (LivesUI.Instance != null) LivesUI.Instance.SetLives(_lives);

        if (_lives <= 0) Respawn();

        StartCoroutine(HurtRoutine());
    }

    private void Respawn()
    {
        transform.position = _startPos;
        _rb.linearVelocity = Vector2.zero;
        _lives = maxLives;
        if (LivesUI.Instance != null) LivesUI.Instance.SetLives(_lives);
        if (ScoreManager.Instance != null) ScoreManager.Instance.ResetToLevelStart();

        // 1. Reactiva TODOS los enemigos, incluso los que murieron
        EnemyHealth[] enemies = FindObjectsByType<EnemyHealth>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (EnemyHealth enemy in enemies)
        {
            enemy.ResetEnemy();
        }

        // 2. Avisa a cada enemigo para que vuelva a su posición inicial.
        //    Se hace uno por uno para que un error en uno no bloquee a los demás.
        if (OnPlayerRespawn != null)
        {
            foreach (Action reset in OnPlayerRespawn.GetInvocationList())
            {
                try { reset(); }
                catch (Exception e) { Debug.LogException(e); }
            }
        }
    }

    private IEnumerator HurtRoutine()
    {
        _invulnerable = true;
        _anim.SetBool("GetsHurt", true);

        yield return new WaitForSeconds(hurtDuration);
        _anim.SetBool("GetsHurt", false);

        float restante = invulnerabilityTime - hurtDuration;
        while (restante > 0f)
        {
            _sr.enabled = !_sr.enabled;
            yield return new WaitForSeconds(0.1f);
            restante -= 0.1f;
        }

        _sr.enabled = true;
        _invulnerable = false;
    }
}