using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PasswordUI : MonoBehaviour
{

    [Header("References")]
    [SerializeField] private TMP_InputField passwordField1;
    [SerializeField] private TMP_InputField passwordField2;
    [SerializeField] private TMP_Text errorText;
    [SerializeField] private Button nextButton;
    [SerializeField] private Button enterButton;

    public void OnPasswordSubmitted()
    {
        if(passwordField1.text == passwordField2.text)
        {
            PasswordError pe = PasswordManager.Instance.TrySetPassword(passwordField1.text);
            if(pe == PasswordError.ACCEPTED)
            {
                errorText.color = Color.green;
                nextButton.gameObject.SetActive(true);
                enterButton.gameObject.SetActive(false);
            }
            else
            {
                errorText.color = Color.red;
            }
            string error = PasswordManager.Instance.GetErrorMessagerFromError(pe);
            errorText.text = error;

        }
        else
        {
            errorText.color = Color.red;
            errorText.text = "Passwords do not match.";
        }
    }


}
