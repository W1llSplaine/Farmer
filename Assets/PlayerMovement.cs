using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer), typeof(Animator))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private bool artFacesRightByDefault = true;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private Vector2 moveInput;
    private bool isSide;

    private static readonly int SpeedHash = Animator.StringToHash("speed");
    private static readonly int IsSideHash = Animator.StringToHash("isSide");

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        rb.linearVelocity = moveInput * moveSpeed;

        // Flip sprite horizontally when moving left/right
        if (Mathf.Abs(moveInput.x) > 0.01f)
        {
            bool movingRight = moveInput.x > 0f;
            spriteRenderer.flipX = artFacesRightByDefault ? !movingRight : movingRight;
            isSide = true;
        }
        else if (Mathf.Abs(moveInput.y) > 0.01f)
        {
            // Pure up/down movement returns to front/back Idle stance
            isSide = false;
        }

        float speed = moveInput.magnitude;
        animator.SetFloat(SpeedHash, speed);
        animator.SetBool(IsSideHash, isSide);
    }

    public void Move(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }
}
