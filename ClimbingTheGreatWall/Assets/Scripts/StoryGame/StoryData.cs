using UnityEngine;


[CreateAssetMenu(fileName = "NewStory", menuName = "ScriptableObject/StoryData")]
[System.Serializable]
public class StoryData : ScriptableObject
{
    public string storyName;
    public Sprite[] storySprites;
    public QuestionsData storyQuestionData;
    public bool IsTest;
}
