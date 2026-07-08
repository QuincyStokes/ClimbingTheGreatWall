using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class QuizToggleGroup : MonoBehaviour
{
    [Header("Quiz Options")]
    [SerializeField] private List<Toggle> quizToggles = new List<Toggle>();

    // Event fired when the selected answer changes, returning the new selected index (-1 if none)
    public event Action<int> OnAnswerChanged;

    private void OnEnable()
    {
        // Register listeners for each toggle
        for (int i = 0; i < quizToggles.Count; i++)
        {
            int index = i; // Cache index for the lambda capture
            if (quizToggles[i] != null)
            {
                quizToggles[i].onValueChanged.AddListener((isOn) => HandleToggleChanged(index, isOn));
            }
        }
    }

    private void OnDisable()
    {
        // Unregister listeners to avoid memory leaks
        for (int i = 0; i < quizToggles.Count; i++)
        {
            if (quizToggles[i] != null)
            {
                quizToggles[i].onValueChanged.RemoveAllListeners();
            }
        }
    }

    private void HandleToggleChanged(int index, bool isOn)
    {
        if (isOn)
        {
            // Enforce single selection manually
            DeselectOthers(index);
            
            // Fire event with the active index
            OnAnswerChanged?.Invoke(index);
        }
        else
        {
            // If the current toggle was turned off and no others are on, fire -1
            if (GetSelectedIndex() == -1)
            {
                OnAnswerChanged?.Invoke(-1);
            }
        }
    }

    private void DeselectOthers(int activeIndex)
    {
        for (int i = 0; i < quizToggles.Count; i++)
        {
            if (i != activeIndex && quizToggles[i] != null && quizToggles[i].isOn)
            {
                // Set without triggering infinite loops because HandleToggleChanged checks 'if (isOn)'
                quizToggles[i].isOn = false;
            }
        }
    }

    /// <summary>
    /// Returns the 0-based index of the currently active toggle. Returns -1 if nothing is selected.
    /// </summary>
    public int GetSelectedIndex()
    {
        for (int i = 0; i < quizToggles.Count; i++)
        {
            if (quizToggles[i] != null && quizToggles[i].isOn)
            {
                return i;
            }
        }
        return -1;
    }

    /// <summary>
    /// Force clears all selections.
    /// </summary>
    public void ClearSelection()
    {
        foreach (var toggle in quizToggles)
        {
            if (toggle != null) toggle.isOn = false;
        }
    }
}