using UnityEngine;

public class Projectile : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private float speed = 5;
    private bool hit;
    private float lifetime;
    private Rigidbody2D rb;
    private Vector2 currentDirection;

    //private Animator anim;
    private CircleCollider2D boxCollider;

    private void Awake()
    {
        //anim = 
        rb = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<CircleCollider2D>();
    }
    private void Update()
    {
        if (hit) return;
        bool paused = GameSystems.State?.IsPaused ?? false;
        if (paused)
        {
            rb.linearVelocity = new Vector2(0, 0);
        }
        else
        {
            rb.linearVelocity = currentDirection;
            lifetime += Time.deltaTime;
            if (lifetime > 5) gameObject.SetActive(false);
        }

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == 3)
            return;
        hit = true;
        boxCollider.enabled = false;
        Enemy enemy;
        if (collision.TryGetComponent(out enemy))
        {
            enemy.Die();
        }
        Deactivate();
        //anim.SetTrigger("explode");
    }
    public void SetDirection()
    {
        lifetime = 0;
        gameObject.SetActive(true);
        hit = false;
        boxCollider.enabled = true;

        Vector3 aimDirection = Camera.main.ScreenToWorldPoint(GameInput.PointerPosition) - transform.position;
        float angle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
        aimDirection.z = 0;
        aimDirection.Normalize();
        currentDirection = aimDirection * speed;
        rb.linearVelocity = aimDirection * speed;
    }
    public void Deactivate()
    {
        gameObject.SetActive(false);
    }
}
