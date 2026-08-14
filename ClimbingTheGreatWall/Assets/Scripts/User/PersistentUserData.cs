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

        FriedRiceGame.OnFriedRiceCompleted  += HandleFriedRiceGameCompleted;
    }



    public void UpdateCompletedStoryIndex(int index)
    {
        PlayerPrefs.SetInt("storyIndex", index);
    }

    public int GetStoryIndex()
    {
        return PlayerPrefs.GetInt("storyIndex");
    }

    private void HandleFriedRiceGameCompleted()
    {
        IncrementInt("Times_Completed_Fried_Rice");
    }

    private void IncrementInt(string key, int amount = 1)
    {
        if(PlayerPrefs.HasKey(key))
        {
            PlayerPrefs.SetInt(key, PlayerPrefs.GetInt(key, 0) + amount);
        }
    }


}
