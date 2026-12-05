using UnityEngine;

public class Gun : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 10f;
    public float fireRate = 0.2f;

    [SerializeField] private SpriteRenderer playerSprite; // el sprite del Player

    private float nextFireTime = 0f;
    private Vector3 _baseLocalPos;

    private void Awake()
    {
        // Posición de la mano tal como la dejaste en el editor (mirando a la derecha)
        _baseLocalPos = transform.localPosition;
    }

    private void Update()
    {
        Gun_rotation();

        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    private void Gun_rotation()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;

        // Se decide el lado según la posición del jugador, no del arma
        bool aimingLeft = mousePos.x < transform.parent.position.x;

        // 1. El personaje mira hacia el mouse
        if (playerSprite != null) playerSprite.flipX = aimingLeft;

        // 2. La mano cambia de lado (espejo en X)
        transform.localPosition = new Vector3(
            aimingLeft ? -_baseLocalPos.x : _baseLocalPos.x,
            _baseLocalPos.y,
            _baseLocalPos.z
        );

        // 3. Rotación hacia el mouse
        Vector3 direction = mousePos - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        // 4. Voltea el sprite del arma para que no quede boca abajo
        transform.localScale = new Vector3(1f, aimingLeft ? -1f : 1f, 1f);
    }

    private void Shoot()
    {
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = firePoint.right * bulletSpeed;
        }
    }
}