using System;
using UnityEngine;

public class OpenDoors : MonoBehaviour
{
    private Animator animator;
    private bool isOpen = false;
    public bool PowerUpNeeded = false;
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isOpen)
        {
            if (!PowerUpNeeded)
            {
                isOpen = true;
                animator.SetTrigger("Open");
            }
            else
            {
                if (PlayerController.Instance.HavePowerUp())
                {
                    isOpen = true;
                    animator.SetTrigger("Open");
                }
            }
           
        }
    }
}
