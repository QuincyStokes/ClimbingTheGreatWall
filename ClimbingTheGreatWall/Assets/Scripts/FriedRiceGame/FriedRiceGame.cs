using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class FriedRiceGame : MonoBehaviour
{
    [SerializeField] private List<GameObject> ingredientGameObjects;
    [SerializeField] private Pan pan;

    [SerializeField] private List<Transform> ingredientStartLocations;
    [SerializeField] private GameObject arrow;
    [SerializeField] private float arrowHoverSpeed = 3f;
    [SerializeField] private float arrowHoverAmplitude = 0.15f;
    [SerializeField] private AudioClip goodResultSFX;

    private Vector3 _arrowTargetPosition;
    private bool _arrowTracking;

    //* ----- Events ------ */
    public static Action<string> OnFriedRiceCompleted;

    private void Awake()
    {
        RandomizeIngredientLocations();

    }

    private void Start()
    {
        pan.OnCorrectIngredientAdded += HandleCorrectIngredientAdded;
        pan.OnWrongIngredientAdded += HandleWrongIngredientAdded;
        pan.OnFinish += HandleGameFinished;
        UpdateArrow();
    }

    private void Update()
    {
        if (!_arrowTracking || arrow == null) return;

        float offset = Mathf.Sin(Time.time * arrowHoverSpeed) * arrowHoverAmplitude;
        arrow.transform.position = _arrowTargetPosition + arrow.transform.up * offset;
    }

    private void HandleWrongIngredientAdded()
    {

    }

    private void HandleCorrectIngredientAdded()
    {
        UpdateArrow();
    }

    private void UpdateArrow()
    {
        if (arrow == null) return;

        if (pan.NextIngredientIndex >= pan.ingredients.Count)
        {
            _arrowTracking = false;
            arrow.SetActive(false);
            return;
        }

        Ingredient nextType = pan.ingredients[pan.NextIngredientIndex];
        GameObject target = null;
        for (int i = 0; i < ingredientGameObjects.Count; i++)
        {
            GameObject go = ingredientGameObjects[i];
            if (go == null) continue;
            FriedRiceIngredient ingredient = go.GetComponent<FriedRiceIngredient>();
            if (ingredient != null && ingredient.type == nextType)
            {
                target = go;
                break;
            }
        }

        if (target == null)
        {
            _arrowTracking = false;
            arrow.SetActive(false);
            return;
        }

        _arrowTargetPosition = target.transform.position;
        _arrowTracking = true;
        arrow.SetActive(true);
        arrow.transform.SetPositionAndRotation(
            _arrowTargetPosition,
            Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(0f, 360f))
        );
    }

    private void RandomizeIngredientLocations()
    {
        List<int> availableIndices = new List<int>();
        for (int i = 0; i < ingredientStartLocations.Count; i++)
        {
            availableIndices.Add(i);
        }

        for (int i = 0; i < ingredientGameObjects.Count; i++)
        {
            if (availableIndices.Count == 0) break;

            int randomIndex = UnityEngine.Random.Range(0, availableIndices.Count);
            int locationIndex = availableIndices[randomIndex];
            availableIndices.RemoveAt(randomIndex);

            ingredientGameObjects[i].transform.position = ingredientStartLocations[locationIndex].position;
        }
    }

    public void ReturnToMainMenu()
    {
        OnFriedRiceCompleted?.Invoke("Times_Completed_Fried_Rice");
        SceneManager.LoadScene("MainMenu");
    }

    private void HandleGameFinished()
    {
        StartCoroutine(GoodJobSequence());
        AudioManager.Instance.PlaySFX(goodResultSFX, .1f);
    }

    private IEnumerator GoodJobSequence()
    {
        yield return new WaitForSeconds(2f);
        ReturnToMainMenu();
    }
}


