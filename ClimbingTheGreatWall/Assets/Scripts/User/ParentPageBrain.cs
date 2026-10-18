using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ParentPageBrain : MonoBehaviour
{
    //Refresh all stats

    [Header("Activity References")]
    [SerializeField]  private TMP_Text _dumplingDrawCount;
    [SerializeField]  private TMP_Text _friedRiceCount;
    [SerializeField]  private TMP_Text _storyCount;

    [Header("Test Score References")]
    [SerializeField] private TMP_Text _bestTestScore;
    [SerializeField] private TMP_Text _recentTestScore;
    [SerializeField] private TMP_Text _firstTestScore;


    [Header("Time Referneces")]
    [SerializeField] private TMP_Text _timeSpent;
    
    private void OnEnable()
    {
        RefreshProgressStats();
    }

    public void RefreshProgressStats()
    {
        _dumplingDrawCount.text = PersistentUserData.User.GetInt("Times_Dumpling_Draw_Completed").ToString();
        _friedRiceCount.text = PersistentUserData.User.GetInt("Times_Completed_Fried_Rice").ToString();
        _storyCount.text = PersistentUserData.User.GetInt("Times_Completed_Story").ToString();

        _bestTestScore.text = $"{PersistentUserData.User.GetFloat("Best_Test_Score")*100}%";
        _recentTestScore.text = $"{PersistentUserData.User.GetFloat("Recent_Test_Score")*100}%".ToString();
        _firstTestScore.text = $"{PersistentUserData.User.GetFloat("First_Test_Score")*100}%".ToString();
    
        _timeSpent.text = PersistentUserData.User.GetTimeSpentInApp();
    }
}
