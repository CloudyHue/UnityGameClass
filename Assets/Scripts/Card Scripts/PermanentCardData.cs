using UnityEngine;

[CreateAssetMenu(fileName = "NewPermanentCard", menuName = "Cards/Permanent Card Data")]
public class PermanentCardData : ScriptableObject
{
    public string cardName;

    [TextArea]
    public string description;

    public PermanentCardType cardType;
}