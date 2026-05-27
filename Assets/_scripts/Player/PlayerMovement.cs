using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Player
{
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Defaults")]
        [SerializeField] private int defaultHitPoints;
        [SerializeField] private Color defaultColor;
        [SerializeField] private Color hitColor;
        
        [Header("Movement Settings")]
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float jumpForce = 10f;
    
        [Header("Ground Check")]
        [SerializeField] private float groundCheckDistance = 0.5f;
        [SerializeField] private LayerMask groundLayer;
        
        [Header("Audio Settings")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private float stepsFreq = .5f;
        [SerializeField] private AudioClip[] stepsClips;
        [SerializeField] private AudioClip hitClip;

        [Header("UI")]
        [SerializeField] private Slider hitPointsSlider;
        
        [Header("Dash Settings")]
        [SerializeField] private float dashForce = 20f;
        [SerializeField] private float dashDuration = 0.2f;
        [SerializeField] private float dashCooldown = 1f;
        
        private Rigidbody2D _rb;
        private SpriteRenderer _renderer;
        
        private float _moveInput;
        private bool _isGrounded;
        private int _hitPoints;
        
        private bool _isDashing;
        private float _dashCooldownTimer;
        private float _dashDurationTimer;

        private void Start()
        {
            _rb = GetComponent<Rigidbody2D>();
            _renderer = GetComponentInChildren<SpriteRenderer>();
            _hitPoints = defaultHitPoints;
            hitPointsSlider.maxValue = defaultHitPoints;
            hitPointsSlider.value = _hitPoints;
            StartCoroutine(StepsTimer());
        }

        private void Update()
        {
            HandleDash();
            if (_isDashing) return;
            
            GetValues();
            Movement();
        }

        private void GetValues()
        {
            _moveInput = Input.GetAxisRaw("Horizontal");
            _isGrounded = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance, groundLayer).collider;
            Debug.DrawRay(transform.position, Vector2.down * groundCheckDistance, Color.green);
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

            Jump();
        }

        private void HandleDash()
        {
            if (_dashCooldownTimer > 0)
                _dashCooldownTimer -= Time.deltaTime;
    
            if (_dashDurationTimer > 0)
                _dashDurationTimer -= Time.deltaTime;
    
            if (_isDashing && _dashDurationTimer <= 0)
                StopDash();
    
            if (Input.GetButtonDown("Dash") && !_isDashing && _dashCooldownTimer <= 0)
                StartDash();
        }
        
        private void StartDash()
        {
            _isDashing = true;
            _dashDurationTimer = dashDuration;
            _dashCooldownTimer = dashCooldown;
    
            var dashDirection = _moveInput != 0 ? _moveInput : (_renderer.flipX ? -1f : 1f);
    
            _rb.linearVelocity = new Vector2(dashDirection * dashForce, 0);
            
            StartCoroutine(DashInvincibility());
        }
        
        private void StopDash()
        {
            _isDashing = false;
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _rb.linearVelocity.y);
        }

        private void Jump()
        {
            if (!Input.GetButtonDown("Jump") || !_isGrounded) return;
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, jumpForce);
            audioSource.PlayOneShot(stepsClips[Random.Range(0, stepsClips.Length)]);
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
        
        public void GetHit()
        {
            audioSource.PlayOneShot(hitClip);
            
            _rb.linearVelocity = Vector2.zero;
            
            _renderer.color = hitColor;
            
            StopAllCoroutines();
            StartCoroutine(ReturnColor());
            
            _hitPoints--;

            hitPointsSlider.value = _hitPoints;
            
            if (_hitPoints <= 0)
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void ResetVelocity() => _rb.linearVelocity = Vector2.zero;
        public float GetMoveInput() => _moveInput;
        public bool GetGroundedState() => _isGrounded;
        public bool GetDashState() => _isDashing;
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
        
        private IEnumerator ReturnColor()
        {
            yield return new WaitForSeconds(0.1f);
            _renderer.color = defaultColor;
        }
        
        private IEnumerator DashInvincibility()
        {
            Physics2D.IgnoreLayerCollision(gameObject.layer, LayerMask.NameToLayer("Enemies"), true);
            yield return new WaitForSeconds(dashDuration);
            Physics2D.IgnoreLayerCollision(gameObject.layer, LayerMask.NameToLayer("Enemies"), false);
        }
    }
}