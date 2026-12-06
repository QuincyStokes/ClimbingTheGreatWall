using Unity.VisualScripting;
using UnityEngine;

public class CharacterCardCreator : MonoBehaviour
{
    [Header("CharacterData SO")]
    [SerializeField] private CharacterDataListSO characterData;

    [Header("Character Card Prefab")]
    [SerializeField] private CharacterCard characterCardPrefab;

    [SerializeField] private Transform content;

    private void Start()
    {
        Initialize();
    }

    public void Initialize()
    {
        foreach (CharacterData cd in characterData.data)
        {
            CharacterCard cc = Instantiate(characterCardPrefab, content);
            cc.Initialize(cd);
        }
    }
}
