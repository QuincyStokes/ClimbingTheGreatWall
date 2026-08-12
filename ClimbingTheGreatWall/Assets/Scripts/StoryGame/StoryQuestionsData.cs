using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewQuestionsData", menuName = "ScriptableObject/QuestionsData")]
public class QuestionsData : ScriptableObject
{
    public List<QuizQuestion> questions;
}
