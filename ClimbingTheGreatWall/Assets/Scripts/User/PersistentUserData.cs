using UnityEngine;

public class PersistentUserData : MonoBehaviour
{
    public static PersistentUserData User;

    private void Awake()
    {   
        if(User == null)
        {
            User = this;
            DontDestroyOnLoad(gameObject);
        }
        if(!PlayerPrefs.HasKey("storyIndex"))
        {
            PlayerPrefs.SetInt("storyIndex", 0);
        }
    }

    public void UpdateCompletedStoryIndex(int index)
    {
        PlayerPrefs.SetInt("storyIndex", index);
    }

    public int GetStoryIndex()
    {
        return PlayerPrefs.GetInt("storyIndex");
    }
}
