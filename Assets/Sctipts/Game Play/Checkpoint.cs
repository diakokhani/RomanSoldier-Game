
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private Transform SpawnPoint;

    private bool Activated = false;

    private void OnTriggerEnter(Collider other)
    {
        if (Activated)
            return;

        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();

        if (health == null)
            return;

        Activated = true;

        Vector3 spawnPosition = SpawnPoint != null
            ? SpawnPoint.position
            : transform.position;

        health.SetCheckpoint(spawnPosition);

        Debug.Log(gameObject.name + " Activated!");
    }
}
