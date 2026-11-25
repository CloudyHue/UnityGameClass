using UnityEngine;

public class PermanentAbilityManager : MonoBehaviour
{
    [SerializeField] private PlayerDash playerDash;
    [SerializeField] private PlayerAttack playerAttack;

    public void GrantAbility(PermanentCardData cardData)
    {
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