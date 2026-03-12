using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HandGrabHandler : MonoBehaviour
{
    [SerializeField] Animator animator;

    FixedJoint fixedJoint;
    Rigidbody rigidbody3D;
    NetworkPlayer networkPlayer;

    void Awake()
    {
        networkPlayer = transform.root.GetComponent<NetworkPlayer>();
        rigidbody3D = GetComponent<Rigidbody>();

        rigidbody3D.solverIterations = 255;

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    public void UpdateState()
    {
        // Если grabbing активен — держим "grab" анимацию
        if (networkPlayer != null && networkPlayer.IsGrabingActive)
        {
            if (animator != null)
                animator.SetBool("isGrabing", true);

            return;
        }

        // Если grabbing НЕ активен — отпускаем (если держали)
        if (fixedJoint != null)
        {
            if (fixedJoint.connectedBody != null)
            {
                float forceAmountMultiplier = 0.1f;

                if (fixedJoint.connectedBody.transform.root.TryGetComponent(out NetworkPlayer otherPlayerNetworkPlayer))
                {
                    if (otherPlayerNetworkPlayer.IsActiveRagdoll)
                        forceAmountMultiplier = 10;
                    else
                        forceAmountMultiplier = 15;
                }

                fixedJoint.connectedBody.AddForce(
                    (networkPlayer.transform.forward + Vector3.up * 0.25f) * forceAmountMultiplier,
                    ForceMode.Impulse
                );
            }

            Destroy(fixedJoint);
        }

        if (animator != null)
        {
            animator.SetBool("isCarrying", false);
            animator.SetBool("isGrabing", false);
        }
    }

    bool TryCarryObject(Collision collision)
    {
        if (networkPlayer == null)
            return false;

        // Оффлайн: просто запрещаем grab если ragdoll
        if (!networkPlayer.IsActiveRagdoll)
            return false;

        if (!networkPlayer.IsGrabingActive)
            return false;

        if (fixedJoint != null)
            return false;

        if (collision.transform.root == networkPlayer.transform)
            return false;

        if (!collision.collider.TryGetComponent(out Rigidbody otherObjectRigidbody))
            return false;

        fixedJoint = gameObject.AddComponent<FixedJoint>();
        fixedJoint.connectedBody = otherObjectRigidbody;

        fixedJoint.autoConfigureConnectedAnchor = false;
        fixedJoint.connectedAnchor = collision.transform.InverseTransformPoint(collision.GetContact(0).point);

        if (animator != null)
            animator.SetBool("isCarrying", true);

        return true;
    }

    void OnCollisionEnter(Collision collision)
    {
        TryCarryObject(collision);
    }
}