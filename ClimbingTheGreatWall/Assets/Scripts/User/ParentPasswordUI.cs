using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ParentPasswordUI : MonoBehaviour
{
    [Header("Password Entry")]
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private GameObject passwordEntryScreen;
    [SerializeField] private TMP_Text errorText;

    [Header("Password Resetting")]
    [SerializeField]private TMP_InputField newPasswordInputField;
    [SerializeField] private TMP_Text passwordResetErrorText;
    [SerializeField] private Button doneButton;

    private void Awake()
    {
        passwordEntryScreen.SetActive(true);
        ResetTexts();
    }

    private void ResetTexts()
    {
        errorText.text = "";
        passwordResetErrorText.text = "";
        newPasswordInputField.text = "";
    }

    public void OnPasswordSubmitButtonPressed()
    {
        if(PasswordManager.Instance.PasswordCheck(inputField.text))
        {
            passwordEntryScreen.SetActive(false);
        }
        else
        {
            errorText.text = "Invalid Password.";
        }
    }

    public void OnPasswordChangeButtonPressed()
    {
        
        PasswordError pe = PasswordManager.Instance.TrySetPassword(newPasswordInputField.text);
        if(pe == PasswordError.ACCEPTED)
        {
            passwordResetErrorText.color = Color.green;
        }
        else
        {
            passwordResetErrorText.color = Color.red;
        }
        string error = PasswordManager.Instance.GetErrorMessagerFromError(pe);
        passwordResetErrorText.text = error;
        doneButton.gameObject.SetActive(true);
        
        
    }
}
