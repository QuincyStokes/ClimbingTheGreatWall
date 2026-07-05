using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
public class StoryGameController : MonoBehaviour
{


    [Header("References")]
    public StoryData[] storyDatas;
    public Image storyImage;
    public TMP_Text buttonText;
    [SerializeField] private GameObject storyboardParent;


    [Header("Audio")]
    [SerializeField] private AudioClip pageTurnSFX;


    [Header("Quiz")]
    [SerializeField] private StoryQuestionsData questions;
    [SerializeField] private GameObject storyQuizParent;


     //* ---- Internal --- *//
    private StoryData _currentStory;
    private int _currentStoryImageIndex;
    private int _currentStoryIndex;

    private void Start()
    {
        _currentStory = storyDatas[0];
        storyImage.sprite = _currentStory.storySprites[0];
        _currentStoryImageIndex = 0;

    }

    public void NextImage()
    {
        if(_currentStoryImageIndex >= _currentStory.storySprites.Count()-1)
        {
            //Complete story or go next story
            //MenuScreenController.Singleton.LoadScene("MainMenu");
            //Load quiz
        
        }
        else
        {
            _currentStoryImageIndex++;
            storyImage.sprite = _currentStory.storySprites[_currentStoryImageIndex];
            AudioManager.Instance.PlaySFX(pageTurnSFX, .1f);
            if(_currentStoryImageIndex >= _currentStory.storySprites.Count()-1)
            {
                //Complete story or go next story
                buttonText.text = "Finish";

            }
        }
        
    }

    public void NextStory()
    {
        if(_currentStoryIndex >= storyDatas.Count()-1)
        {
            //No more stories
           
        }
        else
        {
            _currentStoryIndex++;

        }
    }

    private void SetupQuiz()
    {
        storyQuizParent.SetActive(true);

    }

    private void LoadQuizQuestion(int index)
    {
        
    }
}


[System.Serializable]
public struct StoryQuestion
{
    public string question;
    public List<string> answers;
    public int correctAnswerIndex;
}

