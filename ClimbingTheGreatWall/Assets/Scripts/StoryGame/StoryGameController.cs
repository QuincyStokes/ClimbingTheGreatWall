using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using System;
using UnityEngine.SceneManagement;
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
    [SerializeField] private GameObject quizQuestionPanel;   // Question text, toggles and submit button
    [SerializeField] private GameObject quizResultsPanel;    // ResultsPage (scroll view of result cards)
    [SerializeField] private TMP_Text questionText;
    [SerializeField] private List<Text> answerTexts;
    [SerializeField] private Button quizButton;
    [SerializeField] private QuizToggleGroup toggleButtonGroup;
    [SerializeField] private Transform quizResultParent;
    [SerializeField] private QuizResultCard quizResultCardPrefab;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private Button finishButtonPrefab;
     //* ---- Internal --- *//
    private StoryData _currentStory;
    private int _currentStoryImageIndex;
    private int _currentStoryIndex;


    //* ------- Quiz Internals ------- .//
    private StoryQuestion currentStoryQuestion;
    private Dictionary<StoryQuestion, int> questionsAndAnswers = new();
    private int currentQuizQuestionIndex = 0;

    private void Start()
    {
        _currentStory = storyDatas[0];
        storyImage.sprite = _currentStory.storySprites[0];
        _currentStoryImageIndex = 0;
        toggleButtonGroup.OnAnswerChanged += HandleAnswerChanged;
        storyQuizParent.SetActive(false);
        storyboardParent.SetActive(true);
    }

    private void OnDestroy()
    {
        toggleButtonGroup.OnAnswerChanged -= HandleAnswerChanged;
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
        storyboardParent.SetActive(false);
        storyQuizParent.SetActive(true);
        quizQuestionPanel.SetActive(true);
        quizResultsPanel.SetActive(false);
        LoadQuizQuestion(currentQuizQuestionIndex);

    }

    private void LoadQuizQuestion(int index)
    {
        if(index >= questions.questions.Count)
        {
            HandleQuizFinished();
            return;
        }
        toggleButtonGroup.ClearSelection();
        quizButton.interactable = false;
        StoryQuestion q = questions.questions[index];
        currentStoryQuestion = q;
        questionText.text = q.question;
        for(int i = 0; i < answerTexts.Count; i++)
        {
            answerTexts[i].text = i < q.answers.Count ? $"{GetAnswerLabel(i)}. {q.answers[i]}" : string.Empty;
        }
    }

    // Turns a 0-based answer index into a display label: 0 -> "A", 1 -> "B", ...
    private static string GetAnswerLabel(int index) => ((char)('A' + index)).ToString();

    public void QuizAnswerSubmitted()
    {
        int index = toggleButtonGroup.GetSelectedIndex();
        questionsAndAnswers[currentStoryQuestion] = index;//Store the user's answers 
        currentQuizQuestionIndex++;
        DebugDictionary();
        LoadQuizQuestion(currentQuizQuestionIndex);
    }

    private void HandleQuizFinished()
    {
        // Swap from the question view to the results view.
        quizQuestionPanel.SetActive(false);
        quizResultsPanel.SetActive(true);

        // Clear any cards already in the container (e.g. a design-time template, or a previous run).
        for(int i = quizResultParent.childCount - 1; i >= 0; i--)
        {
            Destroy(quizResultParent.GetChild(i).gameObject);
        }

        // Instantiate and initialize a QuizResultCard for each question, tallying the score.
        int correctCount = 0;
        foreach(StoryQuestion sq in questions.questions)
        {
            int userAnswer = questionsAndAnswers.TryGetValue(sq, out int a) ? a : -1;
            if(sq.correctIndexes.Contains(userAnswer))
            {
                correctCount++;
            }

            QuizResultCard card = Instantiate(quizResultCardPrefab, quizResultParent);
            card.Initialize(sq, userAnswer);
        }

        Button b = Instantiate(finishButtonPrefab, quizResultParent);
        b.onClick.AddListener(ReturnToMainMenu);

        // Cards were spawned (and the panel enabled) this frame, so the ContentSizeFitter
        // can read stale sizes. Force the content to recompute its height immediately.
        if(quizResultParent is RectTransform contentRect)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(contentRect);
        }

        if(scoreText != null)
        {
            scoreText.text = $"{correctCount} / {questions.questions.Count} correct";
        }
    }

    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    private void HandleAnswerChanged(int index)
    {
        quizButton.interactable = true;
    }

    //* HELPER
    private void DebugDictionary()
    {
        foreach(StoryQuestion sq in questionsAndAnswers.Keys)
        {
            Debug.Log($"{sq.question} = {questionsAndAnswers[sq]}");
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

