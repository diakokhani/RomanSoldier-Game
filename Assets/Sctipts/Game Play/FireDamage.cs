
using UnityEngine;
using System.Collections;

public class FireDamage : MonoBehaviour
{
    [SerializeField] private float damageInterval = 1f;

    private Coroutine damageCoroutine;

    private void OnTriggerEnter(Collider other)
    {
        PlayerHealth player = other.GetComponent<PlayerHealth>();

        if (player != null && damageCoroutine == null)
        {
            damageCoroutine = StartCoroutine(DamagePlayer(player));
        }
    }

    private void OnTriggerExit(Collider other)
    {
        PlayerHealth player = other.GetComponent<PlayerHealth>();

        if (player != null && damageCoroutine != null)
        {
            StopCoroutine(damageCoroutine);
            damageCoroutine = null;
        }
    }

    private IEnumerator DamagePlayer(PlayerHealth player)
    {
        while (true)
        {
            yield return new WaitForSeconds(damageInterval);

            player.Damage(1);
        }
    }
}
