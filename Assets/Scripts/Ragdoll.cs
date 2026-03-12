using UnityEngine;
using System.Collections;

public class EnemyRagdoll : MonoBehaviour
{
    public Animator animator;
    public Rigidbody mainRb;
    public Collider mainCollider;
    public MonoBehaviour[] scriptsToDisable;

    private Rigidbody[] ragdollBodies;
    private Collider[] ragdollColliders;

    private bool isRagdoll;

    void Start()
    {
        ragdollBodies = GetComponentsInChildren<Rigidbody>();
        ragdollColliders = GetComponentsInChildren<Collider>();

        DisableRagdoll();
    }

    public void EnableRagdoll(Vector3 hitForce, Vector3 hitPoint)
    {
        if (isRagdoll) return;

        isRagdoll = true;

        if (animator != null)
            animator.enabled = false;

        if (mainRb != null)
        {
            mainRb.linearVelocity = Vector3.zero;
            mainRb.angularVelocity = Vector3.zero;
            mainRb.isKinematic = true;
        }

        if (mainCollider != null)
            mainCollider.enabled = false;

        foreach (var script in scriptsToDisable)
        {
            if (script != null)
                script.enabled = false;
        }

        foreach (Rigidbody rb in ragdollBodies)
        {
            if (rb == mainRb) continue;
            rb.isKinematic = false;
        }

        foreach (Collider col in ragdollColliders)
        {
            if (col == mainCollider) continue;
            col.enabled = true;
        }

        Rigidbody nearest = GetNearestRigidbody(hitPoint);
        if (nearest != null)
        {
            nearest.AddForceAtPosition(hitForce, hitPoint, ForceMode.Impulse);
        }
    }

    public void DisableRagdoll()
    {
        isRagdoll = false;

        foreach (Rigidbody rb in ragdollBodies)
        {
            if (rb == mainRb) continue;
            rb.isKinematic = true;
        }

        foreach (Collider col in ragdollColliders)
        {
            if (col == mainCollider) continue;
            col.enabled = false;
        }

        if (mainCollider != null)
            mainCollider.enabled = true;

        if (mainRb != null)
            mainRb.isKinematic = false;

        if (animator != null)
            animator.enabled = true;

        foreach (var script in scriptsToDisable)
        {
            if (script != null)
                script.enabled = true;
        }
    }

    public void EnableRagdollForSeconds(Vector3 hitForce, Vector3 hitPoint, float seconds)
    {
        EnableRagdoll(hitForce, hitPoint);
        StartCoroutine(RecoverAfterDelay(seconds));
    }

    IEnumerator RecoverAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        DisableRagdoll();
    }

    Rigidbody GetNearestRigidbody(Vector3 point)
    {
        Rigidbody nearest = null;
        float minDist = Mathf.Infinity;

        foreach (Rigidbody rb in ragdollBodies)
        {
            if (rb == mainRb) continue;

            float dist = Vector3.Distance(rb.worldCenterOfMass, point);
            if (dist < minDist)
            {
                minDist = dist;
                nearest = rb;
            }
        }

        return nearest;
    }
}