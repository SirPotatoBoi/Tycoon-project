using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed;
    public float runSpeed;
    float moveSpeed;


    public float groundDrag;

    public float jumpForce;
    public float jumpCooldown;
    public float airMultiplier;
    bool readyToJump;

    [Header("Keybinds just pretend these work for now")]
    public Key jumpKey = Key.Space;
    public Key sprintKey = Key.LeftShift;

    [Header("GroundCheck")]
    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask whatIsGround;
    bool grounded;

    public Transform orientation;

    float horizontalInput;
    float verticalInput;

    [Header("Misc")]
    public Camera playerCam;
    
    public float fovGradient = 6;

    float targetFOV;

    Vector3 moveDirection;

    Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        readyToJump = true;
    }

    private void Update()
    {
        // ground check
        grounded = Physics.CheckSphere(groundCheck.position, groundDistance, whatIsGround);

        MyInput();
        SpeedControl();

        // handle drag
        if (grounded)
            rb.linearDamping = groundDrag;
        else
            rb.linearDamping = 0;
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    private void MyInput()
    {
        horizontalInput = (Keyboard.current.dKey.isPressed ? 1f : 0f) - (Keyboard.current.aKey.isPressed ? 1f : 0f);
        verticalInput = (Keyboard.current.wKey.isPressed ? 1f : 0f) - (Keyboard.current.sKey.isPressed ? 1f : 0f);

        // when to sprint
        if (Keyboard.current.leftShiftKey.isPressed)
        {
            targetFOV = 90f;
            moveSpeed = runSpeed;
            playerCam.fieldOfView = Mathf.Lerp(playerCam.fieldOfView, targetFOV, fovGradient * Time.deltaTime); // changes fov gradually instead of snapping
        }
        else
        {
            targetFOV = 60f;
            moveSpeed = walkSpeed;
            playerCam.fieldOfView = Mathf.Lerp(playerCam.fieldOfView, targetFOV, fovGradient * Time.deltaTime);
        }

        // when to jump
        if (Keyboard.current.spaceKey.isPressed && readyToJump && grounded) 
        {
            readyToJump = false;
            Jump();
            Invoke(nameof(ResetJump), jumpCooldown); // lets you continousely jump by holding the jump key
        }
    }

    private void MovePlayer()
    {
        // calculate movement direction
        moveDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;

        // on ground
        if (grounded)
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f, ForceMode.Force);

        // in air
        else if(!grounded)
        {
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f * airMultiplier, ForceMode.Force);
        }
    }

    private void SpeedControl()
    {
        Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        // limit velocity if needed
        if(flatVel.magnitude > moveSpeed) // <-- if you go faster than your movement speed
        {
            Vector3 limitedVel = flatVel.normalized * moveSpeed; // <-- you calculate what your max velocity would be
            rb.linearVelocity = new Vector3(limitedVel.x, rb.linearVelocity.y, limitedVel.z); // <-- then apply it
        }
    }

    private void Jump()
    {
        // reset y velocity
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse); // impulse -> only applies force once
    }

    private void ResetJump()
    {
        readyToJump = true;
    }

    public float GetSpeed()
    {
        return rb.linearVelocity.magnitude;
    }
}
