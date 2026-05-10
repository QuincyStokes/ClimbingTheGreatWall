using UnityEngine;

public class FriedRiceIngredient : MonoBehaviour
{
    public Ingredient type;
}


public enum Ingredient
{
    NONE,
    Rice,
    Egg,
    Vegetable,
    SoySauce,
    Seasoning
}
