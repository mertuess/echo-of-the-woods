using System;
using UnityEngine;

namespace Player
{
    [RequireComponent(typeof(Camera))]
    public class PlayerCamera : MonoBehaviour
    {
        [SerializeField] private Transform playerTransform;
        [SerializeField] private float zValue = -10.0f;
        [SerializeField] private float lerpStrength;

        private void Start()
        {
            if (!playerTransform)
            {
                playerTransform = GameObject.FindWithTag("Player").transform;
            }
        }

        private void FixedUpdate()
        {
            var nextPosition = new Vector3(playerTransform.position.x, playerTransform.position.y, zValue);
            transform.position = Vector3.Lerp(transform.position, nextPosition, lerpStrength);
        }
    }
}
