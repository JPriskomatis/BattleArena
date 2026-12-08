using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private float runSpeed = 5f;
    [SerializeField] private float gravity = -9.8f;

    [SerializeField] private float cameraRotateSpeed = 25f;
    [SerializeField] private bool shouldFaceMoveDirection = true;

    private float currentSpeed = 0f;
    private bool isRunning = false;
    private Animator anim;

    private CharacterController controller;
    private Vector3 moveInput;
    private Vector3 velocity;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        anim = GetComponent<Animator>();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnRun(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            isRunning = true;
        } else if (context.canceled)
        {
            isRunning = false;
        }
    }

    private void Update()
    {

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0;
        right.y = 0;

        forward.Normalize();
        right.Normalize();

        if (moveInput.sqrMagnitude > 0.01f)
        {
            currentSpeed = isRunning ? runSpeed : walkSpeed;
        }
        else
        {
            currentSpeed = 0f;
        }

        Vector3 moveDirection = forward * moveInput.y + right * moveInput.x;
        controller.Move(moveDirection * currentSpeed * Time.deltaTime);

        if(shouldFaceMoveDirection && moveDirection.sqrMagnitude > 0.001f)
        {
            Quaternion toRotation = Quaternion.LookRotation(moveDirection, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, toRotation, cameraRotateSpeed * Time.deltaTime);
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        anim.SetFloat("Speed", currentSpeed);
    }
}
