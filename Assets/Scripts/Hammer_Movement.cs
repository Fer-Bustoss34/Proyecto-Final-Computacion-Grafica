using UnityEngine;

public class Hammer_Movement : MonoBehaviour
{
    [Header("Sincronía con la animación")]
    [SerializeField] private float sampleRate = 12f;   // Samples del clip
    [SerializeField] private int framesDown = 4;       // cuadros que tarda en bajar
    [SerializeField] private int framesAtBottom = 4;   // cuadros quieto abajo
    [SerializeField] private int framesUp = 4;         // cuadros que tarda en subir
    [SerializeField] private int framesAtTop = 1;      // cuadros quieto arriba
    [SerializeField] private bool stepByFrame = true;  // salta de cuadro en cuadro, como el sprite

    [Header("Movimiento")]
    [SerializeField] private float moveDistance = 0.6f; // recorrido de la hitbox (en unidades del mundo)

    [Header("Daño")]
    [SerializeField] private bool damagesPlayer = true;

    private Animator _anim;
    private Rigidbody2D _rb;
    private Transform _hammer;   // objeto padre: su orientación define hacia dónde golpea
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

    // Dirección del golpe: el "abajo" del martillo, ya rotado
    private Vector2 StrikeDirection()
    {
        Transform reference = _hammer != null ? _hammer : transform;
        return -reference.up;
    }

    private void FixedUpdate()
    {
        if (_anim == null) return;

        // Tiempo actual dentro del clip, en segundos
        AnimatorStateInfo info = _anim.GetCurrentAnimatorStateInfo(0);
        float t = (info.normalizedTime % 1f) * info.length;
        if (t < 0f) t += info.length;

        if (stepByFrame)
            t = Mathf.Floor(t * sampleRate + 0.0001f) / sampleRate;

        float downTime = framesDown / sampleRate;
        float bottomTime = framesAtBottom / sampleRate;
        float upTime = framesUp / sampleRate;

        // Cuánto ha bajado la hitbox en este instante (0 = arriba, 1 = abajo del todo)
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
        // Muestra el recorrido en la Scene, ya con la rotación aplicada
        Transform reference = transform.parent != null ? transform.parent : transform;
        Vector3 start = Application.isPlaying ? (Vector3)_topPos : transform.position;
        Vector3 dir = -reference.up;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(start, start + dir * moveDistance);
        Gizmos.DrawWireSphere(start + dir * moveDistance, 0.2f);
    }
}