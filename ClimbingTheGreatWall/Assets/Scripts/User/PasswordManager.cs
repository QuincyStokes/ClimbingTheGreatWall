using System.Linq;
using UnityEngine;

public class PasswordManager : MonoBehaviour
{
    
    [SerializeField] private string PlayerPrefsPasswordKey;


    private bool TrySetPassword(string pw)
    {
        if(IsValidPassword(pw) == PasswordError.ACCEPTED)
        {
            PlayerPrefs.SetString(PlayerPrefsPasswordKey, pw);
            return true;
        }
        else
        {
            return false;
        }
    }

    private PasswordError IsValidPassword(string password)
    {
        int minLength = 8;
        
        if (password.Length < minLength) return PasswordError.TOO_SHORT;
        if (!password.Any(char.IsUpper)) return PasswordError.NO_UPPERCASE; // Needs uppercase
        if (!password.Any(char.IsDigit)) return PasswordError.NO_DIGIT; // Needs number
        
        // Check for special characters
        string specialChars = @"!@#$%^&*()_+-=[]{}|;:,.<>?";
        if (!password.Any(ch => specialChars.Contains(ch))) return PasswordError.CONTAINS_SPECIAL_CHARACTER;

        return PasswordError.ACCEPTED;
    }

    private string GetErrorMessagerFromError(PasswordError pe)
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
                return "Invalid Password. Password CANNOT contain special characters @!@#$%^&*()_+-=[]{}|;:,.<>?";
            case PasswordError.TOO_SHORT:
                return "Invalid Password. Password must be at least 8 characters.";
            default:
                return "Invalid Password";
                
        }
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
