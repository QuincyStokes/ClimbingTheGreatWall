using TMPro;
using UnityEngine;

public class CharacterCard : MonoBehaviour
{
    [Header("Card UI References")]
    [SerializeField] private TMP_Text chineseCharacterText;
    [SerializeField] private TMP_Text englishWordText;
        public CharacterData CharacterData {get; private set;}

    public void Initialize(CharacterData cd)
    {
        chineseCharacterText.text = cd.Character.ToString();
        englishWordText.text = cd.EnglishTransation;
    }
}
