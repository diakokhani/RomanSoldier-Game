
using UnityEngine;
using UnityEngine.Events;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [SerializeField] int points = 6;
    [SerializeField] float BottomlessPity = -5f;
    [SerializeField] bool DrawGizmos = true;

    private Vector3 CheckpointPosition;
    private Player player;
    private bool fallHandled = false;

    public UnityEvent Died;
    public UnityEvent Damaged;

    public int Points
    {
        get { return points; }
        set
        {
            bool wasAlive = points > 0;
            points = value;

            if (points <= 0 && wasAlive)
            {
                Died.Invoke();
                UIManager.Instance.ShowGameOverMenu();
            }
        }
    }

    public bool Alive => points > 0;

    private void Start()
    {
        player = GetComponent<Player>();

        // Initial spawn position
        CheckpointPosition = transform.position;
    }

    private void Update()
    {
        if (!Alive)
            return;

        if (transform.position.y <= BottomlessPity && !fallHandled)
        {
            fallHandled = true;

            Damage(1);

            if (Alive)
            {
                player.RespawnAt(CheckpointPosition);
                fallHandled = false;
            }
        }

        UIManager.Instance.HealthDispaly.Points = Points;
    }

    public void SetCheckpoint(Vector3 position)
    {
        CheckpointPosition = position;
        Debug.Log("Checkpoint Saved: " + position);
    }

    public void Kill()
    {
        Damage(Points);
    }

    public void Damage(int damage)
    {
        if (!Alive)
            return;

        Points -= damage;

        if (Alive)
            Damaged.Invoke();
    }

    private void OnDrawGizmosSelected()
    {
        if (!DrawGizmos)
            return;

        Gizmos.color = Color.red;

        Vector3 center = new Vector3(
            transform.position.x,
            BottomlessPity - 0.5f,
            transform.position.z
        );

        Gizmos.DrawCube(center, new Vector3(10f, 1f, 10f));
    }
}
