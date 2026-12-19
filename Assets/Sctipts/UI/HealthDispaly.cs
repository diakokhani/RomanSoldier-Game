using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem.Controls;
public class HealthDispaly : MonoBehaviour
{
    [SerializeField] GameObject HealthIconPrefab;
    [SerializeField] List<GameObject> Icons;

    [SerializeField] private int points = 0;


    public int Points
    {
        get { return  points; }

        set 
        {
            int Oldvalu = points;


           points = value;

            ManageIcons(points - Oldvalu);
        }

    }

    void ManageIcons(int deltspoints)
    {
        if(deltspoints == 0) return;

        if(deltspoints > 0)
        {
            //Adding extra Icons
            for(int i = 0;i < deltspoints; i++)
            {
                var newIcon =Instantiate(HealthIconPrefab, transform);
            
                Icons.Add(newIcon);
            }

        }
        else
        {
            //removing extra Icons
            for (int i = 0; i < -deltspoints; i++)
            {
                var icon = Icons[Icons.Count - 1];
                Icons.Remove(icon);
                Destroy(icon);


            }

        }


    }



}
