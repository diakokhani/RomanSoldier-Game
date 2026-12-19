using UnityEngine;


[SelectionBase]
public class SprinningBlades : MonoBehaviour
{
    [SerializeField] private Transform MeshTransform;
    [SerializeField] private float SprinningSpeed = 120f;
    [SerializeField] private float MoveSpeed = 5f;
    [SerializeField] private float waitDuration = 1f;
    [SerializeField] Vector3 DestinationOffset = new Vector3(0f , 0.7f , 0f);
    [Space(20)]

    float Timer = 0f;
    enum Estates
    {
        WaitStrart,
        WaitEnd,
        MoveToEnd,
        MoveToStart
        
    }

    Estates state = Estates.MoveToEnd;

    Vector3 StartPosition;
    Vector3 EndPosition;

    #region FSM Method

    void ChangeState (Estates newState)
    {
        state = newState;
        Timer = 0f;
    }

    bool MoveTo(Vector3 destination)
    {
        transform.position = Vector3.MoveTowards(
            transform.position, destination, MoveSpeed * Time.deltaTime);

        return Vector3.Distance(transform.position, destination) <= 0.001f;
    }

    void UpdateFSM()
    {
        if (state == Estates.MoveToEnd)
        {
            if (MoveTo(EndPosition))
            {
                ChangeState(Estates.WaitEnd);
            }
        }
        else if (state == Estates.MoveToStart)
        {
            if (MoveTo(StartPosition))
            {
                ChangeState(Estates.WaitStrart);
            }
        }
        else if(state == Estates.WaitEnd)
        {
            if(Timer >= waitDuration)
            {
                ChangeState(Estates.MoveToStart);
            }
        }
        else if (state == Estates.WaitStrart)
        {
            if (Timer >= waitDuration)
            {
                ChangeState(Estates.MoveToEnd);
            }
        }





        Timer += Time.deltaTime;
    }

    #endregion


    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.darkRed;
       
        Vector3 Offset = Vector3.up;
        Vector3 DestinationPosition = transform.position + DestinationOffset + Offset;

        Gizmos.DrawLine(DestinationPosition, transform.position + DestinationOffset);
        Gizmos.DrawLine(transform.position + Offset, DestinationPosition);
       
        Gizmos.DrawSphere(DestinationPosition, 0.1f);
    }


    private void Start()
    {
        StartPosition = transform.position;
        EndPosition = transform.position + DestinationOffset;
    }

    private void Update()
    {
        UpdateMesh();
        UpdateFSM();
    }

    private bool hasDamagedPlayer = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasDamagedPlayer)
            return;

        var health = other.GetComponentInParent<PlayerHealth>();

        if (health != null)
        {
            health.Damage(1);
            hasDamagedPlayer = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        var health = other.GetComponentInParent<PlayerHealth>();

        if (health != null)
        {
            hasDamagedPlayer = false;
        }
    }

    private void UpdateMesh()
    {
        MeshTransform.Rotate(0f, SprinningSpeed * Time.deltaTime, 0f);
    }


}


