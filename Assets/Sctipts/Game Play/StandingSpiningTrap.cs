
using UnityEngine;
using System.Collections;

public class StandingSpiningTrap : MonoBehaviour
{
    [SerializeField] private float SpinningSpeed = 500f;
    [SerializeField] private Transform MeshTransform;
    [SerializeField] private float DamageInterval = 1f;

    private Coroutine damageCoroutine;

    private void Update()
    {
        MeshTransform.Rotate(
            0f,
            SpinningSpeed * Time.deltaTime,
            0f
        );
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();

        if (health != null && damageCoroutine == null)
        {
            damageCoroutine = StartCoroutine(DamagePlayer(health));
        }
    }

    private void OnTriggerExit(Collider other)
    {
        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();

        if (health != null && damageCoroutine != null)
        {
            StopCoroutine(damageCoroutine);
            damageCoroutine = null;
        }
    }

    private IEnumerator DamagePlayer(PlayerHealth health)
    {
        while (true)
        {
            health.Damage(1);

            yield return new WaitForSeconds(DamageInterval);
        }
    }
}
