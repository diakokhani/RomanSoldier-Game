using System.Runtime.CompilerServices;
using UnityEngine;


[SelectionBase]
public class coinAnimator : MonoBehaviour
{
    
    [SerializeField] float Angularspeed = 200f;
    [SerializeField] float coinHeight = 0.7f;
    [SerializeField] float movementAmplitude = 0.5f;
    [SerializeField] float movementFrequency = 1f;
    [SerializeField] Transform coinMesh;
    
    private void Update()
    {
        //Rotating the coin
        coinMesh.Rotate(0f, Angularspeed * Time.deltaTime, 0f);
        //move thr coin up and down using sin.
        float deltay = movementAmplitude * Mathf.Sin(movementFrequency * Time.time);

        coinMesh.localPosition = new Vector3(0f, coinHeight + deltay, 0f);
    }




}
