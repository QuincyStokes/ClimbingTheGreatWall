using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuScreenController : MonoBehaviour
{
    public static MenuScreenController Singleton;
    public List<GameObject> screens;
    public GameObject startScreen;
    
    private void Awake()
    {
        ShowScreen(startScreen);
        Singleton = this;
    }

    public void ShowScreen(GameObject screen)
    {
        foreach(GameObject go in screens)
        {
            go.SetActive(false);
        }
        screen.SetActive(true);
    }

    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    
}
