using UnityEngine;

public class Footsteps : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip[] footstepClips;
    public Rigidbody rb;

    public float minVelocityToStep = 0.8f;
    public float stepInterval = 0.45f;
    public float groundCheckDistance = 1.2f;
    public LayerMask groundMask;

    private float stepTimer;

    void Update()
    {
        if (audioSource == null || rb == null || footstepClips == null || footstepClips.Length == 0)
            return;

        bool isGrounded = Physics.Raycast(transform.position, Vector3.down, groundCheckDistance, groundMask);

        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");
        bool hasMoveInput = Mathf.Abs(moveX) > 0.1f || Mathf.Abs(moveZ) > 0.1f;

        Vector3 horizontalVelocity = rb.linearVelocity;
        horizontalVelocity.y = 0f;
        float speed = horizontalVelocity.magnitude;

        if (isGrounded && hasMoveInput && speed > minVelocityToStep)
        {
            stepTimer -= Time.deltaTime;

            if (stepTimer <= 0f)
            {
                PlayFootstep();
                stepTimer = stepInterval;
            }
        }
        else
        {
            stepTimer = 0f;
        }
    }

    void PlayFootstep()
    {
        int index = Random.Range(0, footstepClips.Length);
        audioSource.pitch = Random.Range(0.95f, 1.05f);
        audioSource.PlayOneShot(footstepClips[index]);
    }
}