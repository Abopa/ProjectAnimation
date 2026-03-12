using UnityEngine;

public class EnemyGangBeastAI : MonoBehaviour
{
    public Transform player;
    public Rigidbody rb;
    public Animator animator;
    public Transform visual;

    [Header("Movement")]
    public float chaseDistance = 15f;
    public float stopDistance = 2.2f;
    public float moveForce = 28f;
    public float maxSpeed = 4f;
    public float rotateSpeed = 8f;

    [Header("Personality")]
    public float wobbleAmount = 0.25f;
    public float burstForce = 8f;
    public float burstCooldownMin = 1.2f;
    public float burstCooldownMax = 2.5f;
    public float pauseChance = 0.18f;
    public float pauseDuration = 0.5f;

    [Header("Ground Check")]
    public float groundCheckDistance = 1.3f;
    public LayerMask groundMask = ~0;

    private float burstTimer;
    private float pauseTimer;
    private Vector3 randomMoveOffset;

    private void Start()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
        }

        SetNextBurstTime();
        PickNewOffset();
    }

    private void FixedUpdate()
    {
        if (player == null || rb == null)
        {
            SetAnimationSpeed(0f);
            return;
        }

        if (pauseTimer > 0f)
            pauseTimer -= Time.fixedDeltaTime;

        if (burstTimer > 0f)
            burstTimer -= Time.fixedDeltaTime;

        Vector3 toPlayer = player.position - transform.position;
        Vector3 flatToPlayer = new Vector3(toPlayer.x, 0f, toPlayer.z);
        float distance = flatToPlayer.magnitude;

        bool isGrounded = Physics.Raycast(transform.position, Vector3.down, groundCheckDistance, groundMask);

        if (flatToPlayer.sqrMagnitude > 0.001f)
        {
            Vector3 baseDirection = flatToPlayer.normalized;
            Vector3 moveDirection = (baseDirection + randomMoveOffset).normalized;

            RotateBody(baseDirection);

            if (distance <= chaseDistance && distance > stopDistance && isGrounded && pauseTimer <= 0f)
            {
                Move(moveDirection);
            }
            else
            {
                SlowDown();
            }

            if (distance <= stopDistance + 0.6f && burstTimer <= 0f && isGrounded)
            {
                DoBurst(baseDirection);
            }
        }

        ClampHorizontalSpeed();
        UpdateAnimator();

        if (Random.value < 0.02f)
            PickNewOffset();

        if (pauseTimer <= 0f && Random.value < 0.003f)
            TryPause();
    }

    private void RotateBody(Vector3 direction)
    {
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        Quaternion newRotation = Quaternion.Slerp(rb.rotation, targetRotation, rotateSpeed * Time.fixedDeltaTime);
        rb.MoveRotation(newRotation);
    }

    private void Move(Vector3 direction)
    {
        Vector3 horizontalVelocity = rb.linearVelocity;
        horizontalVelocity.y = 0f;

        if (horizontalVelocity.magnitude < maxSpeed)
        {
            rb.AddForce(direction * moveForce, ForceMode.Acceleration);
        }
    }

    private void DoBurst(Vector3 direction)
    {
        rb.AddForce(direction * burstForce, ForceMode.Impulse);
        SetNextBurstTime();

        if (Random.value < 0.35f)
            pauseTimer = pauseDuration;
    }

    private void SlowDown()
    {
        Vector3 v = rb.linearVelocity;
        v.x *= 0.9f;
        v.z *= 0.9f;
        rb.linearVelocity = v;
    }

    private void ClampHorizontalSpeed()
    {
        Vector3 velocity = rb.linearVelocity;
        Vector3 horizontalVelocity = new Vector3(velocity.x, 0f, velocity.z);

        if (horizontalVelocity.magnitude > maxSpeed)
        {
            horizontalVelocity = horizontalVelocity.normalized * maxSpeed;
            rb.linearVelocity = new Vector3(horizontalVelocity.x, velocity.y, horizontalVelocity.z);
        }
    }

    private void UpdateAnimator()
    {
        Vector3 horizontalVelocity = rb.linearVelocity;
        horizontalVelocity.y = 0f;

        float normalizedSpeed = Mathf.InverseLerp(0f, maxSpeed, horizontalVelocity.magnitude);
        SetAnimationSpeed(normalizedSpeed);

        if (visual != null && horizontalVelocity.sqrMagnitude > 0.05f)
        {
            Quaternion visualTarget = Quaternion.LookRotation(horizontalVelocity.normalized);
            visual.rotation = Quaternion.Slerp(visual.rotation, visualTarget, rotateSpeed * Time.fixedDeltaTime);
        }
    }

    private void SetAnimationSpeed(float value)
    {
        if (animator != null)
            animator.SetFloat("movementSpeed", value);
    }

    private void PickNewOffset()
    {
        randomMoveOffset = new Vector3(
            Random.Range(-wobbleAmount, wobbleAmount),
            0f,
            Random.Range(-wobbleAmount, wobbleAmount)
        );
    }

    private void SetNextBurstTime()
    {
        burstTimer = Random.Range(burstCooldownMin, burstCooldownMax);
    }

    private void TryPause()
    {
        if (Random.value < pauseChance)
            pauseTimer = pauseDuration;
    }
}