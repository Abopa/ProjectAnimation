using UnityEngine;

public class WalkDust : MonoBehaviour
{
    public Rigidbody rb;
    public ParticleSystem dustParticles;

    public float minSpeedToDust = 1f;
    public float groundCheckDistance = 1.2f;
    public LayerMask groundMask;

    void Update()
    {
        if (rb == null || dustParticles == null)
            return;

        bool isGrounded = Physics.Raycast(transform.position, Vector3.down, groundCheckDistance, groundMask);

        Vector3 horizontalVelocity = rb.linearVelocity;
        horizontalVelocity.y = 0f;
        float speed = horizontalVelocity.magnitude;

        bool shouldPlay = isGrounded && speed > minSpeedToDust;

        if (shouldPlay)
        {
            if (!dustParticles.isPlaying)
                dustParticles.Play();
        }
        else
        {
            if (dustParticles.isPlaying)
                dustParticles.Stop();
        }
    }
}