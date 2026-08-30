using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuScreenController : MonoBehaviour
{
    public static MenuScreenController Singleton;
    public List<GameObject> screens;
    public GameObject homeScreen;
    public GameObject titleScreen;
    public GameObject passwordScreen;
    
    private void Awake()
    {
        //ShowScreen(homeScreen);
        Singleton = this;
    }

    private void Start()
    {
        ResolveSplashScreen();
    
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

    private void ResolveSplashScreen()
    {
        if(!PasswordManager.Instance.HasPasswordBeenSet())
        {
            ShowScreen(passwordScreen);
        }
        else if(SplashScreenBrain.Instance.shouldShowSplashScreen)
        {
            ShowScreen(titleScreen);
            SplashScreenBrain.Instance.shouldShowSplashScreen = false;
        }
        else
        {
            ShowScreen(homeScreen);
        }
    }
    
}
