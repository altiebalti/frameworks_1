using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Stats")]
    public int health = 3;
    public float moveSpeed = 2f;
    public int damage = 1;
    public int scoreValue = 10;

    [Header("Animation")]
    public Sprite[] walkFront;
    public Sprite[] walkBack;
    public Sprite[] walkSide;
    public Sprite[] deathAnim;
    public float animSpeed = 0.15f;

    [Header("Pathfinding")]
    public float stuckCheckTime = 0.5f;
    public float stuckDistance = 0.1f;
    public float avoidDuration = 0.8f;

    private Transform player;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private float animTimer = 0f;
    private int animFrame = 0;
    private bool isDying = false;
    private float deathTimer = 0f;

    private Vector2 lastPosition;
    private float stuckTimer = 0f;
    private float avoidTimer = 0f;
    private Vector2 avoidDirection;
    private bool isAvoiding = false;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        lastPosition = transform.position;
    }

    void Update()
    {
        if (isDying)
        {
            if (deathAnim != null && deathAnim.Length > 0)
            {
                deathTimer += Time.deltaTime;
                if (deathTimer >= animSpeed)
                {
                    deathTimer = 0f;
                    animFrame++;
                    if (animFrame >= deathAnim.Length)
                    {
                        Destroy(gameObject);
                        return;
                    }
                    spriteRenderer.sprite = deathAnim[animFrame];
                }
            }
            return;
        }

        if (player == null) return;
        if (GameManager.Instance != null && GameManager.Instance.isGameOver)
        {
            if (rb != null) rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 directionToPlayer = ((Vector2)player.position - (Vector2)transform.position).normalized;
        Vector2 moveDirection = directionToPlayer;

        if (isAvoiding)
        {
            avoidTimer -= Time.deltaTime;
            moveDirection = avoidDirection;
            if (avoidTimer <= 0f)
            {
                isAvoiding = false;
            }
        }
        else
        {
            stuckTimer += Time.deltaTime;
            if (stuckTimer >= stuckCheckTime)
            {
                float movedDistance = Vector2.Distance(transform.position, lastPosition);
                if (movedDistance < stuckDistance)
                {
                    Vector2 perpendicular = new Vector2(-directionToPlayer.y, directionToPlayer.x);
                    if (Random.value < 0.5f) perpendicular = -perpendicular;
                    avoidDirection = perpendicular;
                    isAvoiding = true;
                    avoidTimer = avoidDuration;
                }
                lastPosition = transform.position;
                stuckTimer = 0f;
            }
        }

        if (rb != null)
        {
            rb.linearVelocity = moveDirection * moveSpeed;
        }

        AnimateEnemy(moveDirection);
    }

    void AnimateEnemy(Vector2 direction)
    {
        Sprite[] currentAnim = walkFront;
        bool flipX = false;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        if (angle < 0) angle += 360f;

        if (angle >= 45f && angle < 135f)
            currentAnim = walkBack;
        else if (angle >= 225f && angle < 315f)
            currentAnim = walkFront;
        else if (angle >= 315f || angle < 45f)
        {
            currentAnim = walkSide;
            flipX = false;
        }
        else
        {
            currentAnim = walkSide;
            flipX = true;
        }

        spriteRenderer.flipX = flipX;
        transform.rotation = Quaternion.identity;

        if (currentAnim != null && currentAnim.Length > 0)
        {
            animTimer += Time.deltaTime;
            if (animTimer >= animSpeed)
            {
                animTimer = 0f;
                animFrame = (animFrame + 1) % currentAnim.Length;
            }
            spriteRenderer.sprite = currentAnim[animFrame];
        }
    }

    public void TakeDamage(int dmg)
    {
        health -= dmg;
        if (health <= 0)
        {
            GameManager.Instance?.AddScore(scoreValue);
            isDying = true;
            animFrame = 0;
            deathTimer = 0f;

            if (rb != null) rb.linearVelocity = Vector2.zero;

            var col = GetComponent<Collider2D>();
            if (col != null) col.enabled = false;

            if (deathAnim == null || deathAnim.Length == 0)
                Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerController>()?.TakeDamage(damage);
        }
    }
}
