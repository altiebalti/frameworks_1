using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;

    [Header("Shooting")]
    public GameObject bulletPrefab;
    public float bulletSpeed = 10f;
    public float fireRate = 0.2f;

    [Header("Health")]
    public int maxHealth = 5;
    public int currentHealth;
    public float invincibleTime = 1f;

    [Header("Animation Sprites")]
    public Sprite[] walkSouth;
    public Sprite[] walkNorth;
    public Sprite[] walkSide;
    public Sprite[] walkDiagDown;
    public Sprite[] walkDiagUp;
    public Sprite idleSouth;
    public float animSpeed = 0.15f;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Vector2 mousePos;
    private float nextFireTime = 0f;
    private float invincibleUntil = 0f;
    private SpriteRenderer spriteRenderer;
    private float animTimer = 0f;
    private int animFrame = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        currentHealth = maxHealth;
        if (idleSouth != null)
            spriteRenderer.sprite = idleSouth;
    }

    void Update()
    {
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");

        mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 lookDir = mousePos - (Vector2)transform.position;

        transform.rotation = Quaternion.identity;

        AnimatePlayer(lookDir);

        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            Shoot(lookDir);
            nextFireTime = Time.time + fireRate;
        }

        if (Time.time < invincibleUntil)
        {
            spriteRenderer.enabled = Mathf.Sin(Time.time * 20f) > 0;
        }
        else
        {
            spriteRenderer.enabled = true;
        }
    }

    void AnimatePlayer(Vector2 lookDir)
    {
        float angle = Mathf.Atan2(lookDir.y, lookDir.x) * Mathf.Rad2Deg;
        if (angle < 0) angle += 360f;

        Sprite[] currentAnim = walkSouth;
        bool flipX = false;

        if (angle >= 67.5f && angle < 112.5f)
        {
            currentAnim = walkNorth;
        }
        else if (angle >= 247.5f && angle < 292.5f)
        {
            currentAnim = walkSouth;
        }
        else if (angle >= 337.5f || angle < 22.5f)
        {
            currentAnim = walkSide;
            flipX = false;
        }
        else if (angle >= 157.5f && angle < 202.5f)
        {
            currentAnim = walkSide;
            flipX = true;
        }
        else if (angle >= 22.5f && angle < 67.5f)
        {
            currentAnim = walkDiagUp;
            flipX = false;
        }
        else if (angle >= 112.5f && angle < 157.5f)
        {
            currentAnim = walkDiagUp;
            flipX = true;
        }
        else if (angle >= 202.5f && angle < 247.5f)
        {
            currentAnim = walkDiagDown;
            flipX = true;
        }
        else if (angle >= 292.5f && angle < 337.5f)
        {
            currentAnim = walkDiagDown;
            flipX = false;
        }

        spriteRenderer.flipX = flipX;

        if (moveInput.magnitude > 0.1f && currentAnim != null && currentAnim.Length > 0)
        {
            animTimer += Time.deltaTime;
            if (animTimer >= animSpeed)
            {
                animTimer = 0f;
                animFrame = (animFrame + 1) % currentAnim.Length;
            }
            spriteRenderer.sprite = currentAnim[animFrame];
        }
        else
        {
            animFrame = 0;
            animTimer = 0f;
            if (currentAnim != null && currentAnim.Length > 0)
                spriteRenderer.sprite = currentAnim[0];
            else if (idleSouth != null)
                spriteRenderer.sprite = idleSouth;
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = moveInput.normalized * moveSpeed;
    }

    void Shoot(Vector2 direction)
    {
        if (bulletPrefab == null) return;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion bulletRotation = Quaternion.Euler(0, 0, angle - 90f);

        Vector2 spawnOffset = direction.normalized * 0.3f;
        Vector3 spawnPos = transform.position + (Vector3)spawnOffset;

        GameObject bullet = Instantiate(bulletPrefab, spawnPos, bulletRotation);
        Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();
        bulletRb.linearVelocity = direction.normalized * bulletSpeed;

        Destroy(bullet, 3f);
    }

    public void TakeDamage(int damage)
    {
        if (Time.time < invincibleUntil) return;

        currentHealth -= damage;
        invincibleUntil = Time.time + invincibleTime;

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            GameManager.Instance?.GameOver();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            TakeDamage(1);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            TakeDamage(1);
        }
    }
}
