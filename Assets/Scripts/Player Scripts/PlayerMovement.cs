using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{

    private Rigidbody2D rb;
    private Vector2 moveInput;
    public Vector2 MoveInput => moveInput;
    public bool MovementOverridden { get; set; }
    public float MoveSpeedMultiplier { get; set; } = 1f;
    private Vector2 facingDirection = Vector2.up;
    public float ActiveMoveSpeed;

    // Lets other scripts (like PlayerAnimation) know which way the player is facing
    public Vector2 FacingDirection => facingDirection;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        ActiveMoveSpeed = PlayerStats.MoveSpeed;
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();

        if (moveInput != Vector2.zero)
        {
            // This statement is meant for possible controller support, allowing the game to tell if a 
            // controller player should move vertically or horizonally
            if (Mathf.Abs(moveInput.x) > Mathf.Abs(moveInput.y))
            {
                // horizonal movement
                if (moveInput.x > 0)
                {
                    facingDirection = Vector2.right;
                    transform.eulerAngles = new Vector3(0, 0, 270);
                }
                else
                {
                    facingDirection = Vector2.left;
                    transform.eulerAngles = new Vector3(0, 0, 90);
                }
            }
            else
            {
                // vertical movement
                if (moveInput.y > 0)
                {
                    facingDirection = Vector2.up;
                    transform.eulerAngles = new Vector3(0, 0, 0);
                }
                else
                {
                    facingDirection = Vector2.down;
                    transform.eulerAngles = new Vector3(0, 0, 180);
                }
            }
        }
    }

    private void FixedUpdate()
    {
        if (MovementOverridden)
        {
            return;
        }

        rb.linearVelocity = moveInput * PlayerStats.MoveSpeed * MoveSpeedMultiplier;
    }
}