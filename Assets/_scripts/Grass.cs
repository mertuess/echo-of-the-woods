using System;
using UnityEngine;

public class Grass : MonoBehaviour
{
    private static readonly int Entered = Animator.StringToHash("Entered");
    private Animator _anim;

    private void Start()
    {
        _anim = GetComponent<Animator>();
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player") || other.gameObject.CompareTag("Enemy"))
        {
            _anim.SetTrigger(Entered);
        }
    }
}
