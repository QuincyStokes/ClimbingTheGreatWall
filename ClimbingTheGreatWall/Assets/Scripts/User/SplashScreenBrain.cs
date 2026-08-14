using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class SplashScreenBrain : MonoBehaviour
{
    public static SplashScreenBrain Instance;
    public bool shouldShowSplashScreen;
    [Header("ScreenReferences")]
    [SerializeField] private GameObject mainMenuScreen;
    [SerializeField] private GameObject splashScreen;


    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
       
        
        shouldShowSplashScreen = true;
    }
}
