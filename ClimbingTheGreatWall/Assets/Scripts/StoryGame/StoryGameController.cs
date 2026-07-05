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
    [SerializeField] private TMP_Text questionText;
    [SerializeField] private List<Text> answerTexts;
    [SerializeField] private Button quizButton;


     //* ---- Internal --- *//
    private StoryData _currentStory;
    private int _currentStoryImageIndex;
    private int _currentStoryIndex;

    private void Start()
    {
        _currentStory = storyDatas[0];
        storyImage.sprite = _currentStory.storySprites[0];
        _currentStoryImageIndex = 0;
        storyQuizParent.SetActive(false);
        storyboardParent.SetActive(true);
    }

    public void NextImage()
    {
        if(_currentStoryImageIndex >= _currentStory.storySprites.Count()-1)
        {
            //Complete story or go next story
            //MenuScreenController.Singleton.LoadScene("MainMenu");
            //Load quiz
            SetupQuiz();
        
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
        LoadQuizQuestion(1);

    }

    private void LoadQuizQuestion(int index)
    {
        StoryQuestion q = questions.questions[index];
        questionText.text = q.question;
        for(int i = 0; i < q.answers.Count; i++)
        {
            answerTexts[i].text = $"{i}. {q.answers[i]}";
        }
    }
}


[System.Serializable]
public struct StoryQuestion
{
    public string question;
    public List<string> answers;
    public List<int> correctIndexes;
}

