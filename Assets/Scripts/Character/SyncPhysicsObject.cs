using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SyncPhysicsObject : MonoBehaviour
{
    Rigidbody rigidbody3D;
    ConfigurableJoint joint;

    [SerializeField]
    Rigidbody animatedRigidbody3D;

    [SerializeField]
    bool syncAnimation = false;

    //Keep track for starting rotation
    Quaternion startLocalRotation;

    // RAGDOLL (ADDED): запоминаем стартовый spring
    float startSlerpPositionSpring;

    void Awake()
    {
        rigidbody3D = GetComponent<Rigidbody>();
        joint = GetComponent<ConfigurableJoint>();

        //Store the starting local rotation
        startLocalRotation = transform.localRotation;

        // RAGDOLL (ADDED)
        if (joint != null)
            startSlerpPositionSpring = joint.slerpDrive.positionSpring;
    }

    public void UpdateJointFromAnimation()
    {
        if (!syncAnimation)
            return;

        ConfigurableJointExtensions.SetTargetRotationLocal(
            joint,
            animatedRigidbody3D.transform.localRotation,
            startLocalRotation
        );
    }

    // =========================
    // RAGDOLL (ADDED)
    // =========================

    /// <summary>
    /// Regular ragdoll: отключаем "подтягивание" сустава.
    /// </summary>
    public void MakeRagdoll()
    {
        if (joint == null)
            return;

        JointDrive drive = joint.slerpDrive;
        drive.positionSpring = 0f; // regular ragdoll
        joint.slerpDrive = drive;
    }

    /// <summary>
    /// Active ragdoll: возвращаем spring как был.
    /// </summary>
    public void MakeActiveRagdoll()
    {
        if (joint == null)
            return;

        JointDrive drive = joint.slerpDrive;
        drive.positionSpring = startSlerpPositionSpring;
        joint.slerpDrive = drive;
    }
}