using UnityEngine;

public class PlayerAttackHitBox : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {

        IAttackble attackable = collision.GetComponent<IAttackble>();
        if (attackable != null)
        {
            attackable.Attack(PlayerStats.SlashDamage);
        }
    }
}
