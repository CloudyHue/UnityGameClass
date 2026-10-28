using UnityEngine;

public class SkeletonStats : MonoBehaviour
{
    public static float MaxHealth => 40f * DifficultyManager.DifficultyModifier;
    public static float Damage => 30f * DifficultyManager.DifficultyModifier;
    public static float MoveSpeed => 1.0f * DifficultyManager.DifficultyModifier;
}
