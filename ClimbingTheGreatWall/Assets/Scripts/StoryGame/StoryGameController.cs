using System.Linq;
using UnityEngine;
using UnityEngine.UI;
public class StoryGameController : MonoBehaviour
{


    [Header("References")]
    public StoryData[] storyDatas;
    public Image storyImage;

    


    private StoryData _currentStory;
    private int _currentStoryImageIndex;
    private int _currentStoryIndex;


    private void Start()
    {
        _currentStory = storyDatas[0];
        storyImage.sprite = _currentStory.storySprites[0];

    }

    public void NextImage()
    {
        if(_currentStoryImageIndex >= _currentStory.storySprites.Count()-1)
        {
            //Complete story or go next story
        }
        else
        {
            _currentStoryImageIndex++;
            storyImage.sprite = _currentStory.storySprites[_currentStoryImageIndex];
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

}
