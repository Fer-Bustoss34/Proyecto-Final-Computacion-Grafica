using UnityEngine;
using System.Collections;

public class Enemy_2_Movement : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    [SerializeField] private float detectionRange = 6f;
    [SerializeField] private float patrolDistance = 3f;
    [SerializeField] private float hurtDuration = 0.4f;
    [SerializeField] private bool hasHurtAnimation = false;

    private Transform _player;
    private SpriteRenderer _sr;
    private Animator _anim;
    private Vector2 _startPos;
    private float _patrolDir = 1f;
    private bool _isHurt = false;

    private void Awake()
    {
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
        _patrolDir = 1f;
    }

    void Update()
    {
        if (_player == null) return;

        Vector2 target;
        float distance = Vector2.Distance(transform.position, _player.position);

        if (distance <= detectionRange)
        {
            target = _player.position;
        }
        else
        {
            target = new Vector2(_startPos.x + _patrolDir * patrolDistance, _startPos.y);

            if (Mathf.Abs(transform.position.x - target.x) < 0.1f)
                _patrolDir *= -1f;
        }

        Vector2 newPos = Vector2.MoveTowards(transform.position, target, speed * Time.deltaTime);

        if (newPos.x > transform.position.x) _sr.flipX = false;
        else if (newPos.x < transform.position.x) _sr.flipX = true;

        _anim.SetFloat("movement", newPos != (Vector2)transform.position ? 1f : 0f);

        transform.position = newPos;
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
    }
}