using UnityEngine;

public class PermanentAbilityManager : MonoBehaviour
{
    [SerializeField] private PlayerDash playerDash;
    [SerializeField] private PlayerAttack playerAttack;

    public bool GrantAbility(PermanentCardData cardData)
    {
        if (cardData == null || IsAbilityOwned(cardData))
            return false;

        SaveManager saveManager = GetComponent<SaveManager>();

        if (saveManager == null)
            return false;

        if (!saveManager.TrySpendPermanentCard())
            return false;

        switch (cardData.cardType)
        {
            case PermanentCardType.Dash:
                playerDash.UnlockDash();
                break;

            case PermanentCardType.ChargedAttack:
                playerAttack.UnlockChargedAttack();
                break;

            case PermanentCardType.ReturnToSender:
                PlayerParry.HasReturnToSender = true;
                break;
        }

        saveManager.SavePermanentProgress();

        return true;
    }

    public bool IsAbilityOwned(PermanentCardData cardData)
    {
        switch (cardData.cardType)
        {
            case PermanentCardType.Dash:
                return playerDash.IsDashUnlocked();

            case PermanentCardType.ChargedAttack:
                return playerAttack.IsChargeAttackUnlocked();

            case PermanentCardType.ReturnToSender:
                return PlayerParry.HasReturnToSender;

            default:
                return false;
        }
    }

    public void GrantDashForTesting()
    {
        playerDash.UnlockDash();
    }

    public void GrantChargedAttackForTesting()
    {
        playerAttack.UnlockChargedAttack();
    }
}