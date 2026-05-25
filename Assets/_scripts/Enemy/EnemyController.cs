using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Enemy
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class EnemyController : MonoBehaviour
    {
        [Header("Enemy Settings")]
        [SerializeField] private float moveSpeed;
        [SerializeField] private int defaultHitPoints;
        [SerializeField] private Color defaultColor;
        [SerializeField] private Color hitColor;
        
        [Header("Raycast Settings")]
        [SerializeField] private float groundCheckDistance = 0.5f;  // длина луча вниз
        [SerializeField] private float wallCheckDistance = 0.3f;   // длина луча вперёд
        [SerializeField] private LayerMask groundLayer;
        
        [Header("Audio Settings")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip hitClip;
        
        private float _moveDirection;
        private int _hitPoints;
        private Vector2 _startPosition;

        private Rigidbody2D _rb;
        private SpriteRenderer _renderer;
        
        private void Start()
        {
            _rb = GetComponent<Rigidbody2D>();
            _renderer = GetComponentInChildren<SpriteRenderer>();
            _moveDirection = -1;
            _hitPoints = defaultHitPoints;
            _startPosition = transform.position;
        }

        private void Update()
        {
            Move();
            CheckDirectionChange();
        }
        
        private void CheckDirectionChange()
        {
            var forwardDirection = Vector2.right * _moveDirection;
            
            var wallHit = Physics2D.Raycast(transform.position, forwardDirection, wallCheckDistance, groundLayer);
            
            var groundCheckOrigin = (Vector2)transform.position + forwardDirection * 0.5f;
            var groundHit = Physics2D.Raycast(groundCheckOrigin, Vector2.down, groundCheckDistance, groundLayer);
            
            Debug.DrawRay(transform.position, forwardDirection * wallCheckDistance, Color.red);
            Debug.DrawRay(groundCheckOrigin, Vector2.down * groundCheckDistance, Color.green);
            
            if (wallHit.collider || !groundHit.collider)
            {
                _moveDirection *= -1;
            }
        }

        private void Move()
        {
            _rb.linearVelocity = new Vector2(_moveDirection * moveSpeed, _rb.linearVelocity.y);

        }

        public void GetHit()
        {
            audioSource.PlayOneShot(hitClip);
            
            _rb.linearVelocity = Vector2.zero;
            
            _renderer.color = hitColor;
            
            StopAllCoroutines();
            StartCoroutine(ReturnColor());
            
            _hitPoints--;
            if (_hitPoints <= 0)
                Destroy(gameObject);
        }

        private void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.CompareTag("Player"))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }

        private IEnumerator ReturnColor()
        {
            yield return new WaitForSeconds(0.1f);
            _renderer.color = defaultColor;
        }
    }
}