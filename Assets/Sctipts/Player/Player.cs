using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
public class Player : MonoBehaviour
{
    
    [SerializeField] private AudioSource LandingAudioSource;
    [SerializeField] private AudioClip LandingClip;
    [SerializeField] private float Speed = 10f;
    [SerializeField] private float GravityScale = 2f;
    [SerializeField] private float TurnSpeed = 550f;
    [SerializeField] private float JumpHeight = 1f;
    [SerializeField] Animator Animator;
    [SerializeField] CharacterController CharacterController;
    [Header("Unity Events")]
    [Header("Component References")]
    private Vector2 MoveInput;
    private float VerticalVelocity = 0f;
    private bool JumpInput;
    private bool InputEnable = true;
    private bool WasGrounded;
    public UnityEvent CoinCollected;
    public UnityEvent Jumped;
    private bool IsGrounded;

    private void Start()
    {
        IsGrounded = CharacterController.isGrounded;
        WasGrounded = IsGrounded;
    }

    #region Input Handling methods
    public void onmove(InputAction.CallbackContext context)
    {
        if (InputEnable == false)
        {
            MoveInput = Vector2.zero;
            return;
        }

        MoveInput = context.ReadValue<Vector2>();
        
    }
    public void onAttack(InputAction.CallbackContext context)
    {
        if (InputEnable == false)
            return;
        //TODO set Input Attac here
    }

    public void onJump(InputAction.CallbackContext context)
    {
        if (InputEnable == false)
        {
            JumpInput = false;
            return;
        }

        if (context.performed)
            JumpInput = true;
    }

    public void OnPause(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            UIManager.Instance.TogglePause();
        }
    }

    #endregion

    #region Unity callbacks

    private void Update()
    {
        if (!InputEnable)
        {
            MoveInput = Vector2.zero;
        }
        UpdateMovment();
        UpdateAnimator();
       
    }

    private void OnTriggerEnter(Collider other)
    {
        var LevelExit = other.GetComponent<LevelExit>();

        if(LevelExit != null)
        {
            LevelExit.ExitLevel();
        }
    }

    #endregion


    #region character Controll Methods

    void UpdateMovment()
    {
        Vector3 MoveInput3D = new Vector3(MoveInput.x, 0f, MoveInput.y);

        Vector3 motion = MoveInput3D * Speed * Time.deltaTime;

        UpdatePlayerRotation(MoveInput3D);


        if (IsGrounded)
            VerticalVelocity = -3f;

        else
            VerticalVelocity += Physics.gravity.y * GravityScale * Time.deltaTime;

        //Jumping
        if (JumpInput && IsGrounded)
        {
            VerticalVelocity = Mathf.Sqrt(2f * JumpHeight * Mathf.Abs(Physics.gravity.y * GravityScale));
            JumpInput = false;

            Jumped.Invoke();

        }
        motion.y = VerticalVelocity * Time.deltaTime;


        CollisionFlags flags = CharacterController.Move(motion);

        IsGrounded = (flags & CollisionFlags.Below) != 0;

        if (!WasGrounded && IsGrounded && VerticalVelocity < 0f)
        {
            LandingAudioSource.PlayOneShot(LandingClip);
        }

        WasGrounded = IsGrounded;


    }
    void UpdatePlayerRotation(Vector3 moveinput)
    {
        if (moveinput.sqrMagnitude < 0.01f)
            return;

        Vector3 PlayerRotation = transform.rotation.eulerAngles;
        PlayerRotation.y = GetAngelFromVector(moveinput);
        //transform.rotation = Quaternion.Euler(PlayerRotation);
        Quaternion Targetrotation = Quaternion.Euler(PlayerRotation);
        float Maxdegreesdelta = TurnSpeed * Time.deltaTime;
        transform.rotation = Quaternion.RotateTowards(transform.rotation , Targetrotation, Maxdegreesdelta);
    }

    float GetAngelFromVector(Vector3 direction)
    {
        Quaternion rotation = Quaternion.LookRotation(direction, Vector3.up);

        return rotation.eulerAngles.y;

    }
    #endregion

    #region Other Methods


    public void RespawnAt(Vector3 position)
    {
        CharacterController.enabled = false;

        transform.position = position;

        CharacterController.enabled = true;

        VerticalVelocity = 0f;
        MoveInput = Vector2.zero;
        IsGrounded = false;
        WasGrounded = false;
        JumpInput = false;
        InputEnable = true;

        Animator.SetBool("Alive", true);
        Animator.SetBool("Jump", false);
        Animator.SetBool("fall", false);
    }

    void UpdateAnimator()
    {
        bool jump = false;
        bool fall = false;

        if (IsGrounded)
        {
            jump = false;
            fall = false;
        }
        else
        {
            if (VerticalVelocity >= 0f)
                jump = true;
            else
                fall = true;
        }

        Vector3 horizontalVelocity = CharacterController.velocity;
        horizontalVelocity.y = 0f;

        float movementSpeed = horizontalVelocity.magnitude;

        Animator.SetFloat("Speed", movementSpeed);
        Animator.SetBool("Jump", jump);
        Animator.SetBool("fall", fall);
    }

    public void OnDeath()
    {
        Debug.Log("OnDeath called");
        Animator.SetBool("Alive", false);
        InputEnable = false;
    
    
    }
    #endregion
}
