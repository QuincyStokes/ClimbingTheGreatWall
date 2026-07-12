using System.Collections;
using TMPro;
using UnityEditor.VersionControl;
using UnityEngine;

public class FriedRiceUI : MonoBehaviour
{
    [SerializeField] private Pan pan;
    [SerializeField] private TMP_Text messageText;

    private Coroutine messageCoroutine;

    private void Start()
    {
        messageText.text = "";
        messageText.gameObject.SetActive(false);

        pan.OnCorrectIngredientAdded += HandleCorrectIngredientAdded;
        pan.OnWrongIngredientAdded += HandleWrongIngredientAdded;
    }

    private void HandleWrongIngredientAdded()
    {
        if(messageCoroutine != null) StopCoroutine(messageCoroutine);

        messageCoroutine = StartCoroutine(ShowText("Wrong Ingredient!", 2, isBad:true));
    }

    private void HandleCorrectIngredientAdded()
    {
        if(messageCoroutine != null) StopCoroutine(messageCoroutine);
        messageCoroutine = StartCoroutine(ShowText("Nice!", 2, isBad:false));
    }


    private IEnumerator ShowText(string content, float duration, bool isBad)
    {
        if(isBad)
        {
            messageText.color = Color.red;
        }
        else
        {
            messageText.color = Color.darkGreen;    
        }
        messageText.text = content;
        messageText.gameObject.SetActive(true);
        yield return new WaitForSeconds(duration);
        messageText.text = "";
        messageText.gameObject.SetActive(false);
    }
}
