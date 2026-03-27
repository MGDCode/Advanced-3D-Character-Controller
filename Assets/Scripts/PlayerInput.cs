using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    // Need to implement player movement script so that this script can reference what non-input movement state the player is in such as idle or in air.
    [Header("Player Input States")]
    [SerializeField] private bool isWalking;
    [SerializeField] private bool isRunning;
    [SerializeField] private bool isJumping;
    [SerializeField] private bool isCrouching;
    [SerializeField] private bool isLooking;

    private InputAction moveAction;
    private InputAction runAction;
    private InputAction jumpAction;
    private InputAction crouchAction;
    private InputAction lookingAction;

    public bool IsWalking => isWalking;
    public bool IsRunning => isRunning;
    public bool IsJumping => isJumping;
    public bool IsCrouching => isCrouching;
    public bool IsLooking => isLooking;

    public void Input()
    {
        if (moveAction.ReadValue<Vector2>().magnitude > 0)
        {
            isWalking = true;
        }
        else
        {
            isWalking = false;
        }

        if (runAction.IsPressed() && !crouchAction.IsPressed()) //to add: also if not in air
        {
            isRunning = true;
        }
        else
        {
            isRunning = false;
        }

        if (jumpAction.IsPressed() && !crouchAction.IsPressed())
        {
            isJumping = true;
        }
        else
        {
            isJumping = false;
        }

        if (crouchAction.IsPressed()) //to add: also if not in air
        {
            isCrouching = true;
        }
        else
        {
            isCrouching = false;
        }

        if (lookingAction.ReadValue<Vector2>().magnitude > 0)
        {
            isLooking = true;
        }
        else
        {
            isLooking = false;
        }
    }

    private void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        runAction = InputSystem.actions.FindAction("Sprint");
        jumpAction = InputSystem.actions.FindAction("Jump");
        crouchAction = InputSystem.actions.FindAction("Crouch");
        lookingAction = InputSystem.actions.FindAction("Look");
    }

    private void Update()
    {
        Input();
    }
}
