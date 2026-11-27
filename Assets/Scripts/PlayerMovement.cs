    using UnityEngine;

    public class PlayerMovement : MonoBehaviour
    {
        public float walkSpeed = 5f;
        public float runSpeed = 8f;
        public float jumpForce = 12f;
        public Transform groundCheck;
        public float groundCheckRadius = 0.1f;
        public LayerMask groundLayer;
        public bool canMove = true;

        private Rigidbody2D rigidbodyComponent;
        private SpriteRenderer spriteRenderer;
        private Animator animator;
        private float inputX;
        private bool isRunning;
        private bool jumpPressed;
        private bool isGrounded;

        public AudioClip jumpSound;
        public AudioClip[] footstepSounds;
        public float walkStepTime = 0.4f;
        public float runStepTime = 0.25f;

        private float stepTimer;
        private AudioSource audioSource;

        void Start()
        {
            rigidbodyComponent = GetComponent<Rigidbody2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            animator = GetComponent<Animator>();
            audioSource = GetComponent<AudioSource>();
        }

        void Update()
        {
            if (!canMove)
            {
                inputX = 0;
                isRunning = false;
                UpdateAnimations();
                return;
            }

            // Read keyboard or controller through GameInput, which follows the Input Device setting.
            inputX = GameInput.MoveX();
            isRunning = GameInput.RunHeld();

            if (GameInput.JumpPressed())
            {
                jumpPressed = true;
            }

            if (inputX > 0)
            {
                spriteRenderer.flipX = false;
            }
            else if (inputX < 0)
            {
                spriteRenderer.flipX = true;
            }

            UpdateAnimations();
            PlayFootstepSound();
        }

        void PlayFootstepSound()
        {
            bool isWalking = isGrounded && Mathf.Abs(rigidbodyComponent.linearVelocity.x) > 0.1f;

            if (!isWalking)
            {
                stepTimer = 0f;
                return;
            }

            stepTimer -= Time.deltaTime;

            if(stepTimer <= 0 && footstepSounds.Length > 0)
            {
            AudioClip step = footstepSounds[Random.Range(0, footstepSounds.Length)];
                audioSource.PlayOneShot(step);
        
                stepTimer = isRunning ? runStepTime : walkStepTime;
            }
        }

        void UpdateAnimations()
        {
            animator.SetFloat("Speed", Mathf.Abs(rigidbodyComponent.linearVelocity.x));
            animator.SetBool("isRunning", isRunning);
            animator.SetBool("isGrounded", isGrounded);
            animator.SetFloat("yVelocity", rigidbodyComponent.linearVelocity.y);
        }

        void FixedUpdate()
        {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

            float speed = isRunning ? runSpeed : walkSpeed;
            rigidbodyComponent.linearVelocity = new Vector2(inputX * speed, rigidbodyComponent.linearVelocity.y);

                    if (jumpPressed && isGrounded)
            {
                rigidbodyComponent.linearVelocity = new Vector2(rigidbodyComponent.linearVelocity.x, jumpForce);

                if (jumpSound != null)
                {
                    audioSource.PlayOneShot(jumpSound);
                }
            }
            jumpPressed = false;
        }

        void OnDrawGizmosSelected()
        {
            if (groundCheck == null) return;
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }