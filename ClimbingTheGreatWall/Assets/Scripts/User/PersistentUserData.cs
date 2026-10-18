using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class PersistentUserData : MonoBehaviour
{
    public static PersistentUserData User;

    private DateTime oldTimeStamp;

    private void Awake()
    {   
        if(User == null)
        {
            User = this;
            DontDestroyOnLoad(gameObject);
        }
        ResolveKeyInitialization();

        //Activity Events
        FriedRiceGame.OnFriedRiceCompleted  += HandleActivityCompleted;
        StoryGameController.OnStoryGameCompleted  += HandleActivityCompleted;
        MobileDrawingManager.OnDumplingDrawCompleted  += HandleActivityCompleted;

        //Quiz Event
        StoryGameController.OnQuizCompleted += HandleQuizCompleted;


    }

    private void Start()
    {
        oldTimeStamp = DateTime.Now;
    }



    public void UpdateCompletedStoryIndex(int index)
    {
        PlayerPrefs.SetInt("storyIndex", index);
    }

    private void HandleActivityCompleted(string intKey)
    {
        IncrementInt(intKey);
    }

    public int GetStoryIndex()
    {
        return PlayerPrefs.GetInt("storyIndex");
    }

    private void IncrementInt(string key, int amount = 1)
    {
        if(PlayerPrefs.HasKey(key))
        {
            PlayerPrefs.SetInt(key, PlayerPrefs.GetInt(key, 0) + amount);
            Debug.Log($"{key} incremented to {PlayerPrefs.GetInt(key, 0)}");
        }
        else
        {
            PlayerPrefs.SetInt(key, amount);
            Debug.Log($"{key} Set to {PlayerPrefs.GetInt(key, 0)}");
        }
    }

    private void ResolveKeyInitialization()
    {
        if(!PlayerPrefs.HasKey("storyIndex"))
        {
            PlayerPrefs.SetInt("storyIndex", 0);
        }

        if(!PlayerPrefs.HasKey("time_spent_in_app"))
        {
            PlayerPrefs.SetFloat("time_spent_in_app", 0);
        }
    }

    private void UpdateTimeSpent()
    {
        TimeSpan difference = DateTime.Now - oldTimeStamp;
        oldTimeStamp = DateTime.Now;
        float totalSeconds = PlayerPrefs.GetFloat("time_spent_in_app");
        PlayerPrefs.SetFloat("time_spent_in_app", totalSeconds + (float)difference.TotalSeconds);
        totalSeconds = PlayerPrefs.GetFloat("time_spent_in_app");
        TimeSpan time = TimeSpan.FromSeconds(totalSeconds);
        Debug.Log($"Total Time updated to: {time.ToString(@"hh\:mm\:ss")}");
    }

    public int GetInt(string key)
    {
        return PlayerPrefs.GetInt(key, -1);
    }

    public float GetFloat(string key)
    {
        return (float)Math.Round(PlayerPrefs.GetFloat(key, -1), 2);
    }

    public string GetTimeSpentInApp()
    {
        UpdateTimeSpent();
        float totalSeconds = PlayerPrefs.GetFloat("time_spent_in_app");
        TimeSpan time = TimeSpan.FromSeconds(totalSeconds);
        return time.ToString(@"hh\:mm\:ss");

    }

    private void HandleQuizCompleted(QuizAttempt qa)
    {
        Debug.Log($"{qa.TestName} : {qa.CalculateScorePercentage()}%");
        
        //Check if it's better than our best score
        if(qa.CalculateScorePercentage() > PlayerPrefs.GetFloat("Best_Test_Score", 0.0f))
        {
            PlayerPrefs.SetFloat("Best_Test_Score", qa.CalculateScorePercentage());
        }

        //Load this score as the most recent score
        PlayerPrefs.SetFloat("Recent_Test_Score", qa.CalculateScorePercentage());
        
        //Check if its our very first test, 
        if(PlayerPrefs.GetFloat("First_Test_Score", 0.0f) == 0.0)
        {
            PlayerPrefs.SetFloat("First_Test_Score", qa.CalculateScorePercentage());
        }
        

        

    }

    private void OnApplicationQuit()
    {
        UpdateTimeSpent();
    }


    private void OnDisable()
    {
        FriedRiceGame.OnFriedRiceCompleted  -= HandleActivityCompleted;
        StoryGameController.OnStoryGameCompleted  -= HandleActivityCompleted;
        MobileDrawingManager.OnDumplingDrawCompleted  -= HandleActivityCompleted;
        StoryGameController.OnQuizCompleted -= HandleQuizCompleted;

    }


}
