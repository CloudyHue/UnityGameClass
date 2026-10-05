using UnityEngine;

public class DifficultyManager : MonoBehaviour
{
    [SerializeField] private float difficultyModifier = 1f;

    public float DifficultyModifier => difficultyModifier;
}
