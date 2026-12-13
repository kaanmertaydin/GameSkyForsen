using UnityEngine;

public class Projectile : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private CircleCollider2D circleCollider2D;

    private Vector2 direction;
    private int damageAmount;
    private GameObject sourceObject;
    private GameObject projectilePrefab;

    [SerializeField] public float speed = 6f;
    [SerializeField] public float despawnTime = 4f;
    

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        circleCollider2D = GetComponent<CircleCollider2D>();
    }

    public void Init(Vector2 dir, int damage, GameObject source, GameObject projectileObject)
    {
        direction = dir;
        damageAmount = damage;
        sourceObject = source;
        projectilePrefab = projectileObject;

        rb.linearVelocity = direction * speed;
        Destroy(gameObject, despawnTime);
    }
    void OnTriggerEnter2D(Collider2D collision)
{
    GameObject targetObject = collision.gameObject;

    if (sourceObject != null && targetObject == sourceObject) return;

    bool sourceIsPlayer = sourceObject != null && sourceObject.CompareTag("Player");

    if (sourceIsPlayer)
    {
        if (collision.TryGetComponent<Enemy>(out Enemy enemy))
        {
            enemy.TakeDamage(damageAmount);
            Destroy(gameObject);
        }
    }
    else
    {
        if (collision.TryGetComponent<PlayerHealth>(out PlayerHealth playerHealth))
        {
            playerHealth.TakeDamage(damageAmount);
            Destroy(gameObject);
        }
    }
}
}
