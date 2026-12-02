
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class FishController : MonoBehaviour
{
    [Header("Movement")]
    public float swimSpeed = 5f;
    public float rotationSpeed = 5f;
    public float acceleration = 4f;

    public Transform cameraTransform;

    [Header("Swimming Boundaries")]
    public float swimArea = 140f;
    public float minHeight = 3f;
    public float maxHeight = 40f;

    [Header("Sprint and Stamina")]
    public float sprintSpeed = 9f;
    public float maxStamina = 100f;
    public float currentStamina = 100f;
    public float staminaDrain = 25f;
    public float staminaRecovery = 15f;

    private bool isSprinting;
    private bool exhausted;

    private Rigidbody rb;
    private Vector3 movement;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        currentStamina = maxStamina;
    }

    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float forward = Input.GetAxisRaw("Vertical");
        float vertical = 0f;

        if (Input.GetKey(KeyCode.Space))
            vertical = 1f;

        if (Input.GetKey(KeyCode.LeftControl))
            vertical = -1f;

        Vector3 cameraForward = cameraTransform.forward;
        Vector3 cameraRight = cameraTransform.right;

        cameraForward.y = 0f;
        cameraRight.y = 0f;

        cameraForward.Normalize();
        cameraRight.Normalize();

        movement = (
            cameraForward * forward +
            cameraRight * horizontal +
            Vector3.up * vertical
        ).normalized;

        // Sprinting
        isSprinting =
            Input.GetKey(KeyCode.LeftShift) &&
            movement.sqrMagnitude > 0.01f &&
            currentStamina > 0f &&
            !exhausted;

        if (isSprinting)
        {
            currentStamina -= staminaDrain * Time.deltaTime;

            if (currentStamina <= 0f)
            {
                exhausted = true;
                isSprinting = false;
            }
        }
        else
        {
            currentStamina += staminaRecovery * Time.deltaTime;
        }

        currentStamina = Mathf.Clamp(
            currentStamina, 0f, maxStamina
        );

        if (currentStamina >= maxStamina * 0.25f)
        {
            exhausted = false;
        }
    }

    void FixedUpdate()
    {
        rb.angularVelocity = Vector3.zero;
        
        float currentSpeed =
            isSprinting ? sprintSpeed : swimSpeed;

        Vector3 targetVelocity = movement * currentSpeed;

        rb.linearVelocity = Vector3.Lerp(
            rb.linearVelocity,
            targetVelocity,
            acceleration * Time.fixedDeltaTime
        );

        Vector3 facing = new Vector3(
            movement.x, 0f, movement.z
        );

        if (facing.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(facing);

            rb.MoveRotation(Quaternion.Slerp(
                rb.rotation,
                targetRotation,
                rotationSpeed * Time.fixedDeltaTime
            ));
        }

        // Swimming boundaries
        Vector3 boundedPosition = rb.position;

        boundedPosition.x = Mathf.Clamp(
            boundedPosition.x, -swimArea, swimArea
        );

        boundedPosition.y = Mathf.Clamp(
            boundedPosition.y, minHeight, maxHeight
        );

        boundedPosition.z = Mathf.Clamp(
            boundedPosition.z, -swimArea, swimArea
        );

        if (boundedPosition != rb.position)
        {
            rb.position = boundedPosition;
        }
    }
}
