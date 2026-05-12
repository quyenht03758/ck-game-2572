using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 4.5f;
    public float jumpForce = 12.5f;
    public AudioSource audioSource;
    public AudioClip AudioJump;

    private Rigidbody2D rb;
    private bool grounded = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
        }
        rb.freezeRotation = true;
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 2.5f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        // Khong ma sat de khong dinh vao canh be
        var mat = new PhysicsMaterial2D("NoFriction");
        mat.friction = 0f;
        mat.bounciness = 0f;
        var col = GetComponent<BoxCollider2D>();
        if (col != null) col.sharedMaterial = mat;
        rb.sharedMaterial = mat;

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    private float autoTimer = 0f;
    private int screenshotCount = 0;
    private float lastScreenshotTime = 0f;

    void Update()
    {
        // Điều khiển thủ công bằng bàn phím
        float move = Input.GetAxis("Horizontal");

        // Nhảy khi bấm Space
        if (Input.GetButtonDown("Jump") && grounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            grounded = false;
            if (audioSource != null && AudioJump != null)
                audioSource.PlayOneShot(AudioJump);
        }

        rb.linearVelocity = new Vector2(move * moveSpeed, rb.linearVelocity.y);

        if (move > 0) transform.localScale = new Vector3(1, 1, 1);
        else if (move < 0) transform.localScale = new Vector3(-1, 1, 1);

        // Auto Screenshot removed to avoid API errors

        // Rot xuong vuc = chet
        if (transform.position.y < -10f)
        {
            var gcObj = GameObject.Find("Gameplay Controller");
            if (gcObj != null)
                gcObj.GetComponent<GameplayController>().PlayerDie();
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        // Kiem tra dat bang huong va cham (khong can tag "Ground")
        foreach (ContactPoint2D contact in col.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                grounded = true;
                break;
            }
        }

        // Kiem tra ke dich bang component (khong can tag "Enemy")
        if (col.gameObject.GetComponent<EnemyPatrol>() != null)
        {
            Destroy(gameObject);
            var gcObj = GameObject.Find("Gameplay Controller");
            if (gcObj != null)
                gcObj.GetComponent<GameplayController>().PlayerDie();
        }
    }
}
