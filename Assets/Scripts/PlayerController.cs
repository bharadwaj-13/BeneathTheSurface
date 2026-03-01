using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;

    [Header("Jump")]
    public float jumpForce = 12f;
    public float doubleJumpForce = 20f;

    [Header("Shooting")]
    public GameObject bulletPrefab;
    public Transform firePoint;

    [Header("Fall / Game Over")]
    public AudioSource audioSource;     // Drag the player's AudioSource here
    public AudioClip fallSound;         // Drag fall sound clip here
    public float extraBelowCamera = 2f; // How far below camera before game over
    public GameObject gameOverUI;       // Optional: drag a UI panel/text here

    private Rigidbody2D rb;
    private bool isGrounded;
    private int jumpCount;
    private bool isGameOver;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        jumpCount = 0;
        isGameOver = false;

        // If you forgot to assign audioSource, try to grab it automatically
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        // Hide UI at start if assigned
        if (gameOverUI != null)
            gameOverUI.SetActive(false);
    }

    void Update()
    {
        if (isGameOver) return;

        Move();
        Jump();
        Shoot();
        DetectFallOut();
    }

    void Move()
    {
        float moveX = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveX * moveSpeed, rb.linearVelocity.y);

        if (moveX > 0)
            transform.localScale = new Vector3(0.5f, 0.5f, 1);
        else if (moveX < 0)
            transform.localScale = new Vector3(-0.5f, 0.5f, 1);
    }

    void Jump()
    {
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.Space))
        {
            if (isGrounded)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                jumpCount = 1;
                isGrounded = false;
            }
            else if (jumpCount == 1)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, doubleJumpForce);
                jumpCount = 2;
            }
        }
    }

    void Shoot()
    {
        if (!Input.GetMouseButtonDown(0)) return;

        if (bulletPrefab == null || firePoint == null || Camera.main == null)
            return;

        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = (mousePos - (Vector2)firePoint.position).normalized;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        Bullet bulletScript = bullet.GetComponent<Bullet>();
        if (bulletScript != null)
            bulletScript.SetDirection(direction);
    }

    void DetectFallOut()
    {
        if (Camera.main == null) return;

        float camBottom = Camera.main.transform.position.y - Camera.main.orthographicSize;

        if (transform.position.y < camBottom - extraBelowCamera)
        {
            GameOver();
        }
    }

    void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        // play sound once
        if (audioSource != null && fallSound != null)
            audioSource.PlayOneShot(fallSound);

        // stop player physics + movement
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false; // freezes rigidbody

        // show UI
        if (gameOverUI != null)
            gameOverUI.SetActive(true);

        // stop taking input
        enabled = false;
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            jumpCount = 0;
        }
    }

    void OnCollisionExit2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Ground"))
            isGrounded = false;
    }
}