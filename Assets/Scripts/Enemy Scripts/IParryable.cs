using UnityEngine;

public interface IParryable
{
    ParryResult Parry(Vector2 playerPosition);
}