using UnityEngine;

public class Player_Movement : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Vector2 movement;
    private BoxCollider2D col;
    private Animator animator;
    private PlayerHealth playerHealth;

    public Vector2 facing = Vector2.down;

    
    
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<BoxCollider2D>();
        animator = GetComponentInChildren<Animator>();
        playerHealth = GetComponent<PlayerHealth>();
    }

    void Update()
    {
        if(PauseMenu.isPaused) return;
        if(playerHealth.isDead) return;

        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        movement = movement.normalized;

        if (InventoryUI.IsOpen)
        {
            movement = Vector2.zero;
        }

        if(movement != Vector2.zero)
        {
            if (Mathf.Abs(movement.x) > Mathf.Abs(movement.y))
            {
                facing = new Vector2(Mathf.Sign(movement.x), 0);
            }
            else
            {
                facing = new Vector2(0, Mathf.Sign(movement.y));
            }
        }

        animator.SetFloat("Horizontal",facing.x);
        animator.SetFloat("Vertical", facing.y);
        animator.SetFloat("Speed", movement.sqrMagnitude);
    }
    void FixedUpdate()
    {
        Vector2 pos = rb.position;
        Vector2 move = movement * moveSpeed * Time.fixedDeltaTime;

        if (CanStandAt(new Vector2(pos.x + move.x, pos.y)))
            pos.x += move.x;

        if (CanStandAt(new Vector2(pos.x, pos.y + move.y)))
            pos.y += move.y;
        
        rb.MovePosition(pos);
    }

    private bool CanStandAt(Vector2 position)
    {
        Vector2 center = position + col.offset;
        Vector2 half = col.size / 2f;

        Vector2 bottomLeft = new Vector2(center.x - half.x, center.y - half.y);
        Vector2 bottomRight = new Vector2(center.x + half.x, center.y - half.y);

        return IslandGeneral.Instance.IsWalkable(bottomLeft)
            && IslandGeneral.Instance.IsWalkable(bottomRight);
    }

}
