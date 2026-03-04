using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(AudioSource))]
public class PlayerController : MonoBehaviour
{
    [Header("Sound Effects")]
    public AudioClip coinCollectClip;
    public AudioClip starCollectClip;
    public AudioClip obstacleHitClip;

    [Header("Audio")]
    public AudioSource walkAudio;

    [Header("Movement")]
    public float moveSpeed = 4f;
    public float jumpForce = 8f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.1f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private float horizontal;
    private bool isGrounded;

    // Mobile input
    private bool moveLeft, moveRight, jumpPressed;

    [Header("Control Lock")]
    public bool movementLocked = false;
    public static PlayerController Instance;

    void Awake()
    {
        Instance = this;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        walkAudio = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (!movementLocked)
        {
            horizontal = 0f;
            if (moveLeft) horizontal = -1f;
            if (moveRight) horizontal = 1f;
        }
        else horizontal = 0f;

        // Jump
        if (!movementLocked && jumpPressed && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            animator.SetTrigger("Jump");
            jumpPressed = false;
        }

        // Animator
        animator.SetFloat("Speed", Mathf.Abs(horizontal));
        animator.SetBool("IsGrounded", isGrounded);

        // Flip sprite
        if (horizontal > 0.1f) spriteRenderer.flipX = false;
        else if (horizontal < -0.1f) spriteRenderer.flipX = true;

        HandleWalkingSound();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(horizontal * moveSpeed, rb.linearVelocity.y);
        isGrounded = groundCheck != null &&
                     Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    // ---------------- INTERACTIONS ----------------
    void OnTriggerEnter2D(Collider2D other)
    {
        InteractiveObject obj = other.GetComponent<InteractiveObject>();
        if (obj == null) return;

        switch (obj.objectType)
        {
            case InteractiveObject.ObjectType.Collectable:
                HandleStar(obj);
                break;
            case InteractiveObject.ObjectType.Reward:
                HandleCoin(obj);
                break;
            case InteractiveObject.ObjectType.Puzzle:
                HandlePuzzle(obj);
                break;
            case InteractiveObject.ObjectType.Obstacle:
                HandleObstacle(obj);
                break;
            case InteractiveObject.ObjectType.Door:
                HandleDoor(obj);
                break;
        }
    }

    // ---------------- HANDLERS ----------------
    void HandleStar(InteractiveObject obj)
    {
        AudioManager.Instance?.PlaySFX(starCollectClip);
        LevelManager.Instance?.AddStar(); // updates HUD immediately
        Destroy(obj.gameObject);
    }

    void HandleCoin(InteractiveObject obj)
    {
        AudioManager.Instance?.PlaySFX(coinCollectClip);

        // Safe amount fallback
        int coinValue = obj.value > 0 ? obj.value : 10;

        LevelManager.Instance?.AddCoin(coinValue); // updates HUD + DB immediately
        Destroy(obj.gameObject);
    }

    void HandlePuzzle(InteractiveObject obj)
    {
        Puzzle p = obj.GetComponent<Puzzle>() ?? obj.GetComponentInChildren<Puzzle>();
        if (p != null)
        {
            PuzzleUIManager.Instance?.OpenPuzzle(p);
            if (p.givesKey) LevelManager.Instance?.CollectKey();
        }
    }

    void HandleObstacle(InteractiveObject obj)
    {
        AudioManager.Instance?.PlaySFX(obstacleHitClip);
        LevelManager.Instance?.GameOver();
    }

    void HandleDoor(InteractiveObject obj)
    {
        Door door = obj.GetComponent<Door>();
        if (door != null) door.TryOpen();
    }

    void HandleWalkingSound()
    {
        if (walkAudio == null) return;

        bool isWalking = Mathf.Abs(horizontal) > 0.1f && isGrounded;
        if (isWalking && !walkAudio.isPlaying) walkAudio.Play();
        else if (!isWalking && walkAudio.isPlaying) walkAudio.Stop();
    }

    // ---------------- MOBILE CONTROLS ----------------
    public void PressLeft() => moveLeft = true;
    public void ReleaseLeft() => moveLeft = false;
    public void PressRight() => moveRight = true;
    public void ReleaseRight() => moveRight = false;
    public void PressJump() => jumpPressed = true;
}
