using TMPro;
using UnityEngine;

public class PlayerLevelUI : MonoBehaviour
{
    private TextMeshProUGUI levelText;
    void Start()
    {
        levelText = GetComponent<TextMeshProUGUI>();
        UpdateLevelText();
        PlayerXP.LevelChanged += UpdateLevelText;
    }

    private void UpdateLevelText()
    {
        levelText.text = $"Level:{PlayerStats.Level}";
    }

}
