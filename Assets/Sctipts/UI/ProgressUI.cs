using System;
using TMPro;
using UnityEngine;

public class ProgressUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI RemainingCoinsLabel;
    [SerializeField] GameObject MainPanel;
    [SerializeField] GameObject SeccessPanel;

    private void Start()
    {
        MainPanel.SetActive(true);
        SeccessPanel.SetActive(false);
    }

    public void SetRemainingCoins(int amount)
    {
        RemainingCoinsLabel.text = amount.ToString();
    
        if(amount > 0)
        {
            MainPanel.SetActive(true);
            SeccessPanel.SetActive(false);
        }
        else
        {
            MainPanel.SetActive(false);
            SeccessPanel.SetActive(true);
        }
    
    }


}
