using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class QuizResultCard : MonoBehaviour
{
    [SerializeField] private TMP_Text questionText;

    //There will be 4 TMP_Text objects
    [SerializeField] private List<TMP_Text> answerTexts;

    [Header("Result Colors")]
    [SerializeField] private Color correctColor = new Color(0.15f, 0.70f, 0.20f);   // green
    [SerializeField] private Color incorrectColor = new Color(0.80f, 0.15f, 0.15f); // red

    // Each answer text's authored color, captured before we tint anything so untouched
    // answers keep the look designed in the prefab.
    private Color[] _defaultColors;

    public void Initialize(StoryQuestion sq, int answer)
    {
        CacheDefaultColors();

        questionText.text = sq.question;

        //Go through all of the possible answers.
        //The text for the correct answer(s) is green.
        //A wrong answer the user selected is red.
        //Every other answer keeps its default color.
        for (int i = 0; i < answerTexts.Count; i++)
        {
            if (answerTexts[i] == null) continue;

            // Hide any slots this question doesn't use (e.g. fewer than 4 answers).
            if (i >= sq.answers.Count)
            {
                answerTexts[i].gameObject.SetActive(false);
                continue;
            }

            answerTexts[i].gameObject.SetActive(true);
            answerTexts[i].text = $"{GetAnswerLabel(i)}. {sq.answers[i]}";

            bool isCorrect = sq.correctIndexes.Contains(i);
            bool isUsersWrongChoice = (i == answer) && !isCorrect;

            if (isCorrect)
            {
                answerTexts[i].color = correctColor;
            }
            else if (isUsersWrongChoice)
            {
                answerTexts[i].color = incorrectColor;
            }
            else
            {
                answerTexts[i].color = _defaultColors[i];
            }
        }
    }

    private void CacheDefaultColors()
    {
        if (_defaultColors != null) return;

        _defaultColors = new Color[answerTexts.Count];
        for (int i = 0; i < answerTexts.Count; i++)
        {
            _defaultColors[i] = answerTexts[i] != null ? answerTexts[i].color : Color.black;
        }
    }

    // Turns a 0-based answer index into a display label: 0 -> "A", 1 -> "B", ...
    private static string GetAnswerLabel(int index) => ((char)('A' + index)).ToString();
}
