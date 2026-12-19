using System.Collections.Generic;
using System.Security;
using NUnit.Framework;
using UnityEngine;

public class LevelPrigressTracer : MonoBehaviour
{
   
    public int RemainingCoins => Coins.Count;

    [SerializeField] List<GameObject> Coins;
    [SerializeField] LevelExit LevelExit;

    private void Start()
    {
        Coins = new List<GameObject> (GameObject.FindGameObjectsWithTag("Coin"));
    }

    private void Update()
    {
        int PreviousRemainingCoins = RemainingCoins;

        //Removing null Coins from our list
        for (int i =Coins.Count - 1; i >= 0; i--)
        {
            var coin = Coins[i];
            
            if (coin == null)
            {
                Coins.RemoveAt(i);
            }
        }
    
        if(PreviousRemainingCoins != RemainingCoins && RemainingCoins == 0)
        {
            LevelExit.OpenGet();
        }

        //Updating UI
        UIManager.Instance.progressUI.SetRemainingCoins(RemainingCoins);
    }


}
