using UnityEngine;

public class SkeletonMageStats : MonoBehaviour
{
    public static float MaxHealth => 60f * DifficultyManager.DifficultyModifier;
    public static float Damage => 40f * DifficultyManager.DifficultyModifier;
    public static float MoveSpeed => 1.0f * DifficultyManager.DifficultyModifier;
}
