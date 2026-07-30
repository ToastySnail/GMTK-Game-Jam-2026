using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed;
    [SerializeField] private float jumpHeight;
    [SerializeField] private InputAction horizontalMovement;
    [SerializeField] private InputAction jumpAction;
    [SerializeField] private AudioClip footStepSound;
    private AudioSource audioSource;
    private SpriteRenderer spriteRenderer;
    private bool movementLocked;
    private Animator animator;

    private Rigidbody2D rb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }
    
    void Update()
    {
        if (movementLocked) return;

        float horizontalInput = horizontalMovement.ReadValue<Vector2>().x;

        bool running = horizontalInput != 0 && !InAir();

        animator.SetBool("Running", running);
        
        if (horizontalInput < 0)
        {
            spriteRenderer.flipX = false;
        }
        else if (horizontalInput > 0)
        {
            spriteRenderer.flipX = true;
        }

        float step = horizontalInput * moveSpeed * Time.deltaTime;
        transform.position += new Vector3(step, 0, 0);
        
        if (running && !audioSource.isPlaying)
        {
            audioSource.Play();
        }
        else if (!running && audioSource.isPlaying)
        {
            audioSource.Stop();
        }

        if (jumpAction.triggered && Mathf.Abs(rb.linearVelocity.y) < 0.001f)
        {
            animator.SetBool("Running", false);
            animator.SetBool("Jumping", true);
            rb.AddForce(new Vector2(0, jumpHeight), ForceMode2D.Impulse);
        } 

        if (!InAir())
        {
            animator.SetBool("Jumping", false);
        }
    }

    public void StopMovement(bool turnOffMovement = true)
    {
        movementLocked = turnOffMovement;
        animator.SetBool("Running", !turnOffMovement);
    }

    void OnEnable()
    {
        horizontalMovement.Enable();
        jumpAction.Enable();
    }

    void OnDisable()
    {
        horizontalMovement.Disable();
        jumpAction.Disable();
    }

    bool InAir()
    {
        return Mathf.Abs(rb.linearVelocity.y) > 0.001f;
    }
}
