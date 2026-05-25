using System;
using Enemy;
using UnityEngine;

namespace Player
{
    [RequireComponent(typeof(BoxCollider2D), typeof(Animator))]
    public class PlayerAttackObject : MonoBehaviour
    {
        public bool flip = false;

        private void Start()
        {
            var multiplier = 1;
            if (flip) multiplier = -1;
            GetComponentInChildren<SpriteRenderer>().flipX = flip;
            var collision = GetComponent<BoxCollider2D>();
            collision.offset *= multiplier;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject.CompareTag("Enemy"))
            {
                other.GetComponent<EnemyController>().GetHit();
            }
        }

        public void DestroySelf()
        {
            Destroy(gameObject);
        }
    }
}