using System;
using UnityEngine;

public static class PlayerStats 
{
    public static float MaxHealth = 100f;
    public static float CurrentHealth = 100f;
    public static float CurrentDefense = 100f;
    public static float SlashDamage = 10f;
    public static float AttackSpeed = 2f;
    public static float MoveSpeed = 5f;
    public static float MaxDefense = 100f;

    public static float AttackHitboxDuration = 0.15f;
    public static float HealthRegen = 1f;
    public static float AttackReach = 1.5f;
    public static float AttackDegrees = 100f;
    public static int Level = 1;
    public static float MaxXp = 100;
    public static float Xp = 0;
    public static float ArmorOnParry = 0f;

    public static void ResetStats()
    {
        MaxHealth = 100f;
        CurrentHealth = MaxHealth;
        MaxDefense = 100f;
        CurrentDefense = MaxDefense;
        SlashDamage = 10f;
        AttackSpeed = 2f;
        MoveSpeed = 5f;
        AttackHitboxDuration = 0.15f;
        HealthRegen = 1f;
        AttackReach = 1.5f;
        AttackDegrees = 100f;
        Level = 1;
        MaxXp = 100;
        Xp = 0;
        ArmorOnParry = 0f;
    }
    public static PlayerStatsSaveData GetSaveData()
    {
        // Unity's native json converter cannot serialize static classes so we need to use a new serializable PlayerStatsSaveData instance.

        return new PlayerStatsSaveData
        {
            MaxHealth = MaxHealth,
            SlashDamage = SlashDamage,
            AttackSpeed = AttackSpeed,
            CurrentHealth = CurrentHealth,
            CurrentDefense = CurrentDefense,
            MoveSpeed = MoveSpeed,
            MaxDefense = MaxDefense,
            AttackHitboxDuration = AttackHitboxDuration,
            HealthRegen = HealthRegen,
            AttackReach = AttackReach,
            AttackDegrees = AttackDegrees,
            Level = Level,
            MaxXp = MaxXp,
            Xp = Xp,
            ArmorOnParry = ArmorOnParry

        };
    }

    public static void LoadSaveData(PlayerStatsSaveData data)
    {
        MaxHealth = data.MaxHealth;
        SlashDamage = data.SlashDamage;
        CurrentHealth = data.CurrentHealth;
        CurrentDefense = data.CurrentDefense;
        AttackSpeed = data.AttackSpeed;
        MoveSpeed = data.MoveSpeed;
        MaxDefense = data.MaxDefense;
        AttackHitboxDuration = data.AttackHitboxDuration;
        HealthRegen = data.HealthRegen;
        AttackReach = data.AttackReach;
        AttackDegrees = data.AttackDegrees;
        Level = data.Level;
        MaxXp = data.MaxXp;
        Xp = 0;
        ArmorOnParry = data.ArmorOnParry;
        PlayerXP.AwardXP(data.Xp);
    }

}

[Serializable]
public class PlayerStatsSaveData
{
    public float MaxHealth;
    public float CurrentHealth;
    public float CurrentDefense;
    public float SlashDamage;
    public float AttackSpeed;
    public float MoveSpeed;
    public float MaxDefense;

    public float AttackHitboxDuration;
    public float HealthRegen;
    public float AttackReach;
    public float AttackDegrees;

    public int Level;
    public float MaxXp;
    public float Xp;
    public float ArmorOnParry;
}
