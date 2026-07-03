using UnityEngine;
using System.Collections.Generic;
using System;
using UnityEngine.Events;
using Unity.VisualScripting;

public class Pan : MonoBehaviour
{
    public List<Ingredient> ingredients = new();
    public int NextIngredientIndex { get; private set; } = 0;

    [SerializeField] private List<Sprite> panSprites;
    [SerializeField] private SpriteRenderer _sr;

    public event Action OnCorrectIngredientAdded;
    public event Action OnWrongIngredientAdded;
    public event Action OnFinish;

    [Header("Shake Settings")]
    private bool isShaking;
    private float shakeTimer = 0f;
    public float shakeTime;
    public float shakeSpeed;
    public float shakeDistance;
    private Vector3 startPosition;
    [Header("Audio")]
    [SerializeField] private AudioClip successSFX;
    [SerializeField] private AudioClip failSFX;



    private void Awake()
    {
        startPosition = new Vector2(transform.localPosition.x + shakeDistance/2, transform.localPosition.y);
    }

    private void Update()
    {
        if(!isShaking) return;
        shakeTimer += Time.deltaTime;

        float offsetX = Mathf.Sin(Time.time * shakeSpeed) * shakeDistance;

        transform.localPosition = startPosition + new Vector3(offsetX, 0, 0);
        if(shakeTimer >= shakeTime)
        {
            shakeTimer = 0f;
            isShaking = false;
        }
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
            AudioManager.Instance.PlaySFX(failSFX, .08f);
        }
    }

    private void HandleCorrectIngredientAdded()
    {
        //If we're currently on the last ingredient, don't swap sprite — but still advance so listeners know we're done
        AudioManager.Instance.PlaySFX(successSFX, .08f);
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
            isShaking = true;
        }
    }

    




}
