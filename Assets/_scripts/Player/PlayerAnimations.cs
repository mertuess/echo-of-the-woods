using System;
using UnityEngine;

namespace Player
{
    [RequireComponent(typeof(Animator), typeof(PlayerMovement))]
    public class PlayerAnimations : MonoBehaviour
    {
        private Animator _anim;
        private PlayerMovement _movement;
        
        private static readonly int Speed = Animator.StringToHash("Speed");
        private static readonly int VerticalSpeed = Animator.StringToHash("VerticalSpeed");
        private static readonly int IsGrounded = Animator.StringToHash("IsGrounded");
        private static readonly int Attack = Animator.StringToHash("Attack");

        private void Start()
        {
            _anim = GetComponent<Animator>();
            _movement = GetComponent<PlayerMovement>();
        }

        private void FixedUpdate()
        {
            _anim.SetFloat(Speed, Mathf.Abs(_movement.GetMoveInput()));
            _anim.SetFloat(VerticalSpeed, _movement.GetVerticalSpeed());
            _anim.SetBool(IsGrounded, _movement.GetGroundedState());
        }

        public void CallAttack() => _anim.SetTrigger(Attack);
    }
}
