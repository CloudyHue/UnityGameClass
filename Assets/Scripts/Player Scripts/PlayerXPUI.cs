using TMPro;
using UnityEngine;

public class PlayerXPUI : MonoBehaviour
{
    private TextMeshProUGUI xpText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        xpText = GetComponent<TextMeshProUGUI>();
        UpdateXPText();
        PlayerXP.XPChanged += UpdateXPText;
    }

    private void UpdateXPText()
    {
        xpText.text = $"Player XP:{System.Math.Round(PlayerStats.Xp)}/{System.Math.Round(PlayerStats.MaxXp)}";
    }

}
