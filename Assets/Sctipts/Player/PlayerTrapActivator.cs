using UnityEngine;

public class PlayerTrapActivator : MonoBehaviour
{
    PlayerHealth health;

    private void Start()
    {
        health = GetComponent<PlayerHealth>();
    }

    private void OnTriggerEnter(Collider other)
    {
        SpikeTrap trap = other.GetComponent<SpikeTrap>();

        if (trap != null )
        {
            trap.Activate();
            DamagePlayer();
        }
    }

    void DamagePlayer()
    {
        health.Damage(1);
    }


}

