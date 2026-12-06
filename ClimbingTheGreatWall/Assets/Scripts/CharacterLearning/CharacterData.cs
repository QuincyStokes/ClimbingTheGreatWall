using UnityEngine;


[CreateAssetMenu(fileName ="NewCharacterData", menuName = "ScriptableObject/CharacterData")]
public class CharacterData : ScriptableObject
{
    [SerializeField] private int characterId;
    [SerializeField] private char character;
    [SerializeField] private string englishTranslation;
    [SerializeField] private string definition;
    [SerializeField] private Sprite traceDrawing;


    //* --------- Getters ------- */

    public char Character => character;
    public string EnglishTransation => englishTranslation;
}
