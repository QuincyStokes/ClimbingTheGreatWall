using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewStoryQuestion", menuName = "ScriptableObject/StoryQuestionsData")]
public class StoryQuestionsData : ScriptableObject
{
    public List<StoryQuestion> questions;
}
