
using UnityEngine;

public class LandingSound : MonoBehaviour
{
    [SerializeField] private CharacterController controller;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip landingSound;

    private bool wasGrounded;

    private void Start()
    {
        wasGrounded = controller.isGrounded;
    }

    private void LateUpdate()
    {
        bool isGrounded = controller.isGrounded;

        
        if (!wasGrounded && isGrounded)
        {
            audioSource.PlayOneShot(landingSound);
        }

        wasGrounded = isGrounded;
    }
}
