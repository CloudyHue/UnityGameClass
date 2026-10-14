using UnityEngine;

[CreateAssetMenu(fileName = "NewCard", menuName = "Cards/Card Data")]
public class CardData : ScriptableObject
{
    public string cardName;

    [TextArea]
    public string description;

    public CardStat cardStat;
    public float cardValue;

    public CardRarity rarity;
}