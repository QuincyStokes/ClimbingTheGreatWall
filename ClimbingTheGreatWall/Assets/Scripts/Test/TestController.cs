using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
public class TestController : MonoBehaviour
{
    [Header("Quiz References")]
    [SerializeField] private List<QuestionsData> questionDatas;
    [SerializeField] private GameObject quizQuestionPanel;   // Question text, toggles and submit button
    [SerializeField] private GameObject quizResultsPanel;    // ResultsPage (scroll view of result cards)
    [SerializeField] private TMP_Text questionText;
    [SerializeField] private List<Text> answerTexts;
    [SerializeField] private Button nextButton;
    [SerializeField] private QuizToggleGroup toggleButtonGroup;
    [SerializeField] private Transform quizResultParent;
    [SerializeField] private QuizResultCard quizResultCardPrefab;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private Button finishButtonPrefab;


    //* -------- Quiz Internal --------- */
    private QuizQuestion currentQuizQuestion;
    private Dictionary<QuizQuestion, int> questionsAndAnswers = new();
    private int currentQuizQuestionIndex = 0;
}
