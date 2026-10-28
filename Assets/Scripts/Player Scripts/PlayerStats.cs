using UnityEngine;

public static class PlayerStats 
{
    public static float MaxHealth = 100f;
    public static float SlashDamage = 10f;
    public static float AttackSpeed = 2f;
    public static float MoveSpeed = 5f;
    public static float MaxDefense = 100f;

    public static float AttackHitboxDuration = 0.15f;
    public static float HealthRegen = 2f;
    public static float AttackReach = 1.5f;
    public static float AttackDegrees = 100f;

    // Resets player stats to their defaults inbetween playtests, this method may be needed later for when a run ends and stats need to be reset
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStats()
    {
        MaxHealth = 100f;
        SlashDamage = 10f;
        AttackSpeed = 2f;
        MoveSpeed = 5f;
        AttackHitboxDuration = 0.15f;
        HealthRegen = 1f;
        AttackReach = 1.5f;
        AttackDegrees = 100f;
    }
}
