using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    public float walkSpeed = 5f;
    public float runSpeed = 9f;
    public Transform cameraTransform;
    public Animator animator;

    [HideInInspector] public bool canMove = true;        // ✅ flag for locking movement
    [HideInInspector] public bool hasWateringCan = false; // ✅ track watering can possession
    public bool hasBroom = false; // Add this to PlayerMovement


    private Rigidbody rb;
    private Vector3 movement;
    private float currentSpeed;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (animator == null) animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (!canMove)
        {
            // 🔒 Prevents movement input & sets animation back to idle
            movement = Vector3.zero;
            if (animator != null) animator.SetFloat("Speed", 0f);
            return;
        }

        // Input
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        // Camera directions
        Vector3 forward = cameraTransform.forward;
        forward.y = 0f;
        forward.Normalize();

        Vector3 right = cameraTransform.right;
        right.y = 0f;
        right.Normalize();

        // Movement relative to camera
        movement = (forward * moveZ + right * moveX).normalized;

        // ---- Running check ----
        bool isRunning = Input.GetKey(KeyCode.LeftShift);
        currentSpeed = isRunning ? runSpeed : walkSpeed;

        // Animator parameter
        if (animator != null)
        {
            float animSpeed = movement.magnitude * (isRunning ? 2f : 1f);
            animator.SetFloat("Speed", animSpeed);
        }

        // Rotate instantly toward movement direction
        if (movement != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movement);
            rb.rotation = targetRotation;
        }
    }

    void FixedUpdate()
    {
        if (!canMove) return; // 🔒 no movement in physics
        rb.MovePosition(rb.position + movement * currentSpeed * Time.fixedDeltaTime);
    }

    // ✅ New method for locking/unlocking movement
    public void LockMovement(bool locked)
    {
        canMove = !locked;

        if (locked)
        {
            // immediately stop movement + force idle anim
            movement = Vector3.zero;
            if (animator != null) animator.SetFloat("Speed", 0f);
        }
    }
}
