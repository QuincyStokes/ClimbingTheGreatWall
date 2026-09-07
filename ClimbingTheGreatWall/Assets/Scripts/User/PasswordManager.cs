using System.Linq;
using UnityEngine;

public class PasswordManager : MonoBehaviour
{
    
    public static PasswordManager Instance; 
    [SerializeField] private string PlayerPrefsPasswordKey;
    

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;    
        }

        //DEBUG
        //ResetPassword();

        InitialPasswordCheck();
    }


#if UNITY_EDITOR
    private void Update()
    {
        // if(Input.GetKeyDown(KeyCode.F1))
        // {
        //     ResetPassword();   
        // }
    }
#endif


    
    public PasswordError TrySetPassword(string pw)
    {
        PasswordError pe = IsValidPassword(pw);
        if(pe == PasswordError.ACCEPTED)
        {
            Debug.Log($"PASSWORD SET: {pw}");
            PlayerPrefs.SetString(PlayerPrefsPasswordKey, pw);   

        }
        return pe;
    }

    private PasswordError IsValidPassword(string password)
    {
        int minLength = 8;
        
        if (password.Length < minLength) return PasswordError.TOO_SHORT;
        if (!password.Any(char.IsUpper)) return PasswordError.NO_UPPERCASE; // Needs uppercase
        if (!password.Any(char.IsDigit)) return PasswordError.NO_DIGIT; // Needs number

        return PasswordError.ACCEPTED;
    }

    public string GetErrorMessagerFromError(PasswordError pe)
    {
        switch(pe)
        {
            case PasswordError.ACCEPTED:
                return "Password Accepted.";
            case PasswordError.NO_UPPERCASE:
                return "Invalid Password. Must contain an uppercase letter.";
            case PasswordError.NO_DIGIT:
                return "Invalid Password. Must contain a number 0-9";
            case PasswordError.CONTAINS_SPECIAL_CHARACTER:
                return "Invalid Password. Password CANNOT contain special characters !@#$%^&*()_+-=[]{}|;:,.<>?";
            case PasswordError.TOO_SHORT:
                return "Invalid Password. Password must be at least 8 characters.";
            default:
                return "Invalid Password";
                
        }
    }

    private void ResetPassword()
    {
        PlayerPrefs.SetString(PlayerPrefsPasswordKey, "");
    }

    public bool HasPasswordBeenSet()
    {
        if(PlayerPrefs.GetString(PlayerPrefsPasswordKey) == "") return false;
        else return true;
    }

    private void InitialPasswordCheck()
    {
        if(!PlayerPrefs.HasKey(PlayerPrefsPasswordKey))
        {
            //set to an empty string, this is how we'll check for no password
            PlayerPrefs.SetString(PlayerPrefsPasswordKey, "");
        }
    }

    /// <summary>
    /// Returns true if the given password matches the saved one. Assumes password has been set already.
    /// </summary>
    /// <param name="password"></param>
    /// <returns></returns>
    public bool PasswordCheck(string password)
    {
        return PlayerPrefs.GetString(PlayerPrefsPasswordKey) == password;
    }

}

public enum PasswordError
{
    ACCEPTED,
    NO_UPPERCASE,
    NO_DIGIT,
    CONTAINS_SPECIAL_CHARACTER,
    TOO_SHORT
}
