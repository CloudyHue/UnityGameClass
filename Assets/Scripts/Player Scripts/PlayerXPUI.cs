using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerXPUI : MonoBehaviour
{
    [SerializeField] private TMP_Text xpText;
    [SerializeField] private Image xpFill;

    private void OnEnable()
    {
        PlayerXP.XPChanged += UpdateXPUI;
        PlayerXP.LevelChanged += UpdateXPUI;

        UpdateXPUI();
    }

    private void OnDisable()
    {
        PlayerXP.XPChanged -= UpdateXPUI;
        PlayerXP.LevelChanged -= UpdateXPUI;
    }

    private void UpdateXPUI()
    {
        xpText.text = $"{Mathf.RoundToInt(PlayerStats.Xp)}/{Mathf.RoundToInt(PlayerStats.MaxXp)}";

        float fillAmount = 0f;

        if (PlayerStats.MaxXp > 0f)
        {
            fillAmount = Mathf.Clamp01(PlayerStats.Xp / PlayerStats.MaxXp);
        }

        xpFill.fillAmount = fillAmount;
    }
}