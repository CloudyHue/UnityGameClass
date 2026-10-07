using UnityEngine;

public static class SwarmStats 
{

    public static float MaxHealth => 20f * DifficultyManager.DifficultyModifier;
    public static float Damage => 10f * DifficultyManager.DifficultyModifier;
    public static float MoveSpeed => 1.5f * DifficultyManager.DifficultyModifier;

}
