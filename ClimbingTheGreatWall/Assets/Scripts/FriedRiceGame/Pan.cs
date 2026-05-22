using UnityEngine;
using System.Collections.Generic;
using System;
using UnityEngine.Events;

public class Pan : MonoBehaviour
{
    public List<Ingredient> ingredients = new();
    public int NextIngredientIndex { get; private set; } = 0;

    [SerializeField] private List<Sprite> panSprites;
    [SerializeField] private SpriteRenderer _sr;

    public event Action OnCorrectIngredientAdded;
    public event Action OnWrongIngredientAdded;
    public event Action OnFinish;


    private void Awake()
    {
        
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.GetComponent<FriedRiceIngredient>().type == ingredients[NextIngredientIndex])
        {
            //Handle correct ingredient inserted, for now destroy
            Destroy(other.gameObject);
            HandleCorrectIngredientAdded();
            OnCorrectIngredientAdded?.Invoke();
        }
        else
        {
            //SOme popup about this being the wrong ingredient
            OnWrongIngredientAdded?.Invoke();
        }
    }

    private void HandleCorrectIngredientAdded()
    {
        //If we're currently on the last ingredient, don't swap sprite — but still advance so listeners know we're done
        if(NextIngredientIndex == ingredients.Count-1)
        {
            NextIngredientIndex++;
            Debug.Log("No more ingredients!");
            OnFinish?.Invoke();
        }
        else
        {
            _sr.sprite = panSprites[NextIngredientIndex];
            NextIngredientIndex++;
            Debug.Log("Correct ingredient added.");
        }
    }




}
