using UnityEngine;

public class SceneInitializer : MonoBehaviour
{
    public enum SceneType
    {
        GamePlay,
        MainMenu
    }
    [SerializeField] SceneType sceneType = SceneType.GamePlay;

    private void Start()
    {
        if(sceneType == SceneType.GamePlay)
        {
            UIManager.Instance.ShowHUD();
        }
        else if (sceneType == SceneType.MainMenu)
        {
            UIManager.Instance.ShowMainMenu();
        }
        

        

    }


}




