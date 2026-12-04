using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CardPool", menuName = "Cards/Card Pool")]
public class CardPool : ScriptableObject
{
    public List<CardData> cards;
}