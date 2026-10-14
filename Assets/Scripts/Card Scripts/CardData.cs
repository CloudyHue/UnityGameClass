using UnityEngine;

// This is very barebone code for the creation of a unity data asset, which can store a cards information within the editor, and so that other scripts may use that data
[CreateAssetMenu(fileName = "NewCard", menuName = "Cards/Card Data")]
public class CardData : ScriptableObject
{
    public string cardName;

    [TextArea]
    public string description;

    public CardRarity rarity;
}