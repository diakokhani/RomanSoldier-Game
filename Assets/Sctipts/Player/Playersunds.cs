
using UnityEngine;

 public class Playersunds : MonoBehaviour
 {
    [Space(20)]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] AudioClip JumpSound;
    [SerializeField] AudioClip CoinSound;


    public void onJumped()
     {
        audioSource.PlayOneShot(JumpSound);
     }

     public void onCoinCollected()
     {
        audioSource.PlayOneShot(CoinSound);
    }
 }

