using UnityEngine;

public class Hammer_Movement : MonoBehaviour
{
    [Header("Sincronía con la animación")]
    [SerializeField] private float sampleRate = 12f;   
    [SerializeField] private int framesDown = 4;       
    [SerializeField] private int framesAtBottom = 4;  
    [SerializeField] private int framesUp = 4;       
    [SerializeField] private int framesAtTop = 1;      
    [SerializeField] private bool stepByFrame = true;  

    [Header("Movimiento")]
    [SerializeField] private float moveDistance = 0.6f; 

    [Header("Daño")]
    [SerializeField] private bool damagesPlayer = true;

    private Animator _anim;
    private Rigidbody2D _rb;
    private Transform _hammer;   
    private Vector2 _topPos;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.bodyType = RigidbodyType2D.Kinematic;

        _anim = GetComponentInParent<Animator>();
        if (_anim == null)
            Debug.LogWarning("Hammer_Movement: no se encontró un Animator en el objeto padre.");

        _hammer = transform.parent != null ? transform.parent : transform;
        _topPos = _rb.position;
    }


    private Vector2 StrikeDirection()
    {
        Transform reference = _hammer != null ? _hammer : transform;
        return -reference.up;
    }

    private void FixedUpdate()
    {
        if (_anim == null) return;


        AnimatorStateInfo info = _anim.GetCurrentAnimatorStateInfo(0);
        float t = (info.normalizedTime % 1f) * info.length;
        if (t < 0f) t += info.length;

        if (stepByFrame)
            t = Mathf.Floor(t * sampleRate + 0.0001f) / sampleRate;

        float downTime = framesDown / sampleRate;
        float bottomTime = framesAtBottom / sampleRate;
        float upTime = framesUp / sampleRate;


        float amount;
        if (t < downTime)
            amount = t / downTime;
        else if (t < downTime + bottomTime)
            amount = 1f;
        else if (t < downTime + bottomTime + upTime)
            amount = 1f - (t - downTime - bottomTime) / upTime;
        else
            amount = 0f;

        _rb.MovePosition(_topPos + StrikeDirection() * (moveDistance * amount));
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!damagesPlayer) return;

        if (collision.gameObject.CompareTag("Player") &&
            collision.gameObject.TryGetComponent(out PlayerController player))
        {
            player.TakeDamage();
        }
    }

    private void OnDrawGizmosSelected()
    {
        Transform reference = transform.parent != null ? transform.parent : transform;
        Vector3 start = Application.isPlaying ? (Vector3)_topPos : transform.position;
        Vector3 dir = -reference.up;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(start, start + dir * moveDistance);
        Gizmos.DrawWireSphere(start + dir * moveDistance, 0.2f);
    }
}