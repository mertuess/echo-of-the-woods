using System.Collections;
using UnityEngine;

namespace Player
{
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float jumpForce = 10f;
    
        [Header("Ground Check")]
        [SerializeField] private Transform groundCheckPoint;
        [SerializeField] private float groundCheckRadius = 0.2f;
        [SerializeField] private LayerMask groundLayer;
        
        [Header("Audio Settings")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private float stepsFreq = .5f;
        [SerializeField] private AudioClip[] stepsClips;
        [SerializeField] private AudioClip hitClip;
        
        private Rigidbody2D _rb;
        private SpriteRenderer _renderer;
        
        private float _moveInput;
        private bool _isGrounded;

        private void Start()
        {
            _rb = GetComponent<Rigidbody2D>();
            _renderer = GetComponentInChildren<SpriteRenderer>();
            StartCoroutine(StepsTimer());
        }

        private void Update()
        {
            GetValues();
            Movement();
        }

        private void GetValues()
        {
            _moveInput = Input.GetAxisRaw("Horizontal");
            _isGrounded = Physics2D.OverlapCircle(groundCheckPoint.position, groundCheckRadius, groundLayer);
        }

        private void Movement()
        {
            _rb.linearVelocity = new Vector2(_moveInput * moveSpeed, _rb.linearVelocity.y);

            _renderer.flipX = _moveInput switch
            {
                < 0 => true,
                > 0 => false,
                _ => _renderer.flipX
            };
            
            if (Input.GetButtonDown("Jump") && _isGrounded)
            {
                _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, jumpForce);
                audioSource.PlayOneShot(stepsClips[Random.Range(0, stepsClips.Length)]);
            }
        }

        private void PlayStepsSound()
        {
            if (Mathf.Abs(_rb.linearVelocity.x) > .0f && _isGrounded)
            {
                audioSource.PlayOneShot(stepsClips[Random.Range(0, stepsClips.Length)]);
            }
        }

        public void PlayHitSound()
        {
            audioSource.PlayOneShot(hitClip);
        }
    
        private void OnDrawGizmosSelected()
        {
            if (groundCheckPoint == null) return;
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheckPoint.position, groundCheckRadius);
        }

        public void ResetVelocity() => _rb.linearVelocity = Vector2.zero;
        public float GetMoveInput() => _moveInput;
        public bool GetGroundedState() => _isGrounded;
        public float GetVerticalSpeed() => _rb.linearVelocityY;
        public bool GetFlipState() => _renderer.flipX;

        private IEnumerator StepsTimer()
        {
            while (true)
            {
                PlayStepsSound();
                yield return new WaitForSeconds(stepsFreq);
            }
        }
    }
}