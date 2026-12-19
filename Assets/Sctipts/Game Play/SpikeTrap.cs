using System.Threading;
using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

[SelectionBase]
public class SpikeTrap : MonoBehaviour
{
    [SerializeField] GameObject SpikesMesh;
    [SerializeField] float TransitionDuration = 0.2f;
    [SerializeField] float ActiveDuration = 0.5f;
    [SerializeField] Vector3 SpikesActivePosition = Vector3.zero;
    [SerializeField] Vector3 SpikesIdelPosition = new Vector3(0f, -0.5f , 0f);


    [Space(30)]
    [SerializeField] private List<IDamageable> damageables;

    [Header("Sounds")]
    [SerializeField] AudioClip ActivationSound;
    [Header("Components")]
    [SerializeField] AudioSource AudioSource;

    private float Timer;


    #region Unity FSM
    enum EState
    {
        Idle,
        TransitionToActive,
        Active,
        TransitionToIdle
    }

    EState state = EState.Idle;


    void ChangeState(EState newState)
    {
        Timer = 0f;

        state = newState;
        if (state == EState.Idle)
            SpikesMesh.SetActive(false);
        else
            SpikesMesh.SetActive(true);
         
        if(state == EState.TransitionToActive)
        {
            AudioSource.PlayOneShot(ActivationSound);
        }
    }


    void UpdateFSM()
    {
        if (state == EState.TransitionToActive)
        {
            Vector3 p = Vector3.Lerp(SpikesIdelPosition, SpikesActivePosition, Timer / TransitionDuration);
            SpikesMesh.transform.localPosition = p;

            if (Timer >= TransitionDuration)
            {
                ChangeState(EState.Active);
            }
        }
        else if (state == EState.TransitionToIdle)
        {
            Vector3 p = Vector3.Lerp(SpikesActivePosition, SpikesIdelPosition, Timer / TransitionDuration);
            SpikesMesh.transform.localPosition = p;

            if (Timer >= TransitionDuration)
            {
                ChangeState(EState.Idle);
            }

        }
        else if (state == EState.Active)
        {
            if (Timer > ActiveDuration)
            {
                ChangeState(EState.TransitionToIdle);
            }
        }

        Timer += Time.deltaTime;
    }
    #endregion

    #region Unity Methods


    private void Start()
    {
        SpikesMesh.SetActive(false);
    }

    private void Update()
    {
       UpdateFSM();
    }

    #endregion

    [ContextMenu ("Activate Spike Trap")]
    public void Activate()
    {
        if(state == EState.Idle)
        {
            ChangeState(EState.TransitionToActive);
        }

    }

    void HideSpikes()
    {
        SpikesMesh.SetActive(false);
    }

}
