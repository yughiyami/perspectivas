using UnityEngine;

public enum AnimalRarity
{
    Common,
    Rare,
    Epic
}

public class AnimalData : MonoBehaviour
{
    public string speciesName;
    public AnimalRarity rarity;
    public string description;
    
    [Header("Scaling State")]
    public float originalScaleMultiplier = 1f;
    
    public float GetCurrentScaleMultiplier()
    {
        return transform.localScale.x / originalScaleMultiplier;
    }
}
