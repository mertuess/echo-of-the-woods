using UnityEngine;

namespace Player
{
    [RequireComponent(typeof(PlayerAnimations))]
    public class PlayerAttack : MonoBehaviour
    {
        [SerializeField] private int attackSpeed = 1;
        [SerializeField] private PlayerAttackObject attackPrefab;
        
        private PlayerAnimations _anim;
        private PlayerMovement _movement;
        private float _nextAttackTime = .0f;
        
        private void Start()
        {
            _anim = GetComponent<PlayerAnimations>();
            _movement = GetComponent<PlayerMovement>();
        }

        private void Update()
        {
            InputCheck();
        }

        private void InputCheck()
        {
            if (!Input.GetButtonDown("Fire1") || Time.time < _nextAttackTime || _movement.GetDashState()) return;
            _nextAttackTime = Time.time + 1.0f / attackSpeed;
            _anim.CallAttack();
            ExecuteAttack();
        }

        private void ExecuteAttack()
        {
            var attack = Instantiate(attackPrefab, transform.position, Quaternion.identity);
            attack.flip = _movement.GetFlipState();
            _movement.PlayHitSound();
            _movement.ResetVelocity();
        }
    }
}