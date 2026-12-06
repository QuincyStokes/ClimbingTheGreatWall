using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="NewCharacterDataList", menuName = "ScriptableObject/CharacterDataList")]

public class CharacterDataListSO : ScriptableObject
{
    public List<CharacterData> data;
}
