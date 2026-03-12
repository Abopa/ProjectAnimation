using UnityEngine;

public class DamageTriggerRagdoll : MonoBehaviour
{
    public float minImpactSpeed = 3f;
    public float ragdollForceMultiplier = 2f;
    public float ragdollTime = 3f;

    private EnemyRagdoll ragdoll;

    void Start()
    {
        ragdoll = GetComponent<EnemyRagdoll>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (ragdoll == null) return;

        if (!collision.collider.CompareTag("CauseDamage"))
            return;

        float impactSpeed = collision.relativeVelocity.magnitude;
        if (impactSpeed < minImpactSpeed)
            return;

        ContactPoint contact = collision.contacts[0];

        Vector3 hitDirection = collision.relativeVelocity.normalized;
        Vector3 hitForce = hitDirection * impactSpeed * ragdollForceMultiplier;

        ragdoll.EnableRagdollForSeconds(hitForce, contact.point, ragdollTime);
    }
}