using UnityEngine;

namespace Player
{
    [RequireComponent(typeof(PlayerAnimations))]
    public class PlayerAttack : MonoBehaviour
    {
        [SerializeField] private PlayerAttackObject attackPrefab;
        
        private PlayerAnimations _anim;
        private PlayerMovement _movement;
        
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
            if (!Input.GetButtonDown("Fire1")) return;
            _anim.CallAttack();
            Attack();
        }

        private void Attack()
        {
            var attack = Instantiate(attackPrefab, transform.position, Quaternion.identity);
            attack.flip = _movement.GetFlipState();
            _movement.PlayHitSound();
            _movement.ResetVelocity();
        }
    }
}