using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    GameObject player;
    Transform playerPosition;
    public event Action OnDeath;
    public PlayerHealth playerHealth;
    [SerializeField] private float moveSpeed = 1f;
    [SerializeField] private float playerDistance = 0.5f;
    [SerializeField] private float attackCooldown = 1;
    [SerializeField] private int enemyDamage = 5;
    [SerializeField] private int maxHealth = 20;
    private float currentAttackCooldown = 0f;
    private int currentHealth;

    public bool isDead = false;
    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;


    private Rigidbody2D rb;
    


    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
    }

    void Start()
    {
        player = GameObject.FindWithTag("Player");
        if(player == null) return;
        playerHealth = player.GetComponent<PlayerHealth>();
        playerPosition = player.transform;       
    }

    void Update()
    {
        if (currentAttackCooldown > 0)
        {
            currentAttackCooldown -= Time.deltaTime;
        }
    }

    void FixedUpdate()
    {
        MoveEnemy();
    }

    public void MoveEnemy()
    {
        if(playerPosition == null) return;

        Vector2 direction = (Vector2)playerPosition.position - rb.position;
        Vector2 directionNormalized = direction.normalized;

        if(direction.magnitude < playerDistance)
        {
            return;
        }
        Vector2 newPosition = rb.position + directionNormalized * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(newPosition);
    }
    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (playerHealth.isDead)
            {
                return;
            }

            if (currentAttackCooldown <= 0)
            {
                playerHealth.TakeDamage(enemyDamage);
                currentAttackCooldown = attackCooldown;
            }
        }
    }
    public void TakeDamage(int damageAmount)
    {
        if(isDead || currentHealth <= 0 || damageAmount <= 0) return;

        currentHealth = Mathf.Max(0,currentHealth - damageAmount);
        if(currentHealth <= 0)
        {
            isDead = true;
            OnDeath?.Invoke();
            Destroy(gameObject);
        }
    }
    
}
