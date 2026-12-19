using UnityEngine;

public class Blink : MonoBehaviour
{
    [SerializeField] GameObject[] Targets;
    [SerializeField] float OnDration = 0.2f;
    [SerializeField] float OffDration = 0.4f;

    float Timer = 0f;
    bool state = true;
    float blinkstoptime = 0f;

    public void ActivateBlink(float duration)
    {
        blinkstoptime = Time.time + duration;
    }

    void UpdateBlinkFSM()
    {
        if (state == true)
        {
            SetTargetsActive(true);

            if (Timer >= OnDration)
            {
                Timer = 0f;
                state = false;
            }
        }
        else
        {
            SetTargetsActive(false);

            if (Timer >= OffDration)
            {
                Timer = 0f;
                state = true;
            }
        }
        Timer += Time.deltaTime;
    }

    private void Update()
    {
        if (Time.time <= blinkstoptime)
            UpdateBlinkFSM();
        else
            SetTargetsActive(true);
    }

    void SetTargetsActive(bool Active)
    {
        for (int i = 0; i < Targets.Length; i++)
            Targets[i].SetActive(Active);   
    }
}
