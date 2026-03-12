using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NetworkPlayer : MonoBehaviour
{
    [SerializeField]
    Rigidbody rigidbody3D;

    [SerializeField]
    ConfigurableJoint mainJoint;

    [SerializeField]
    Animator animator;

    //Input
    Vector2 moveInputVector = Vector2.zero;
    bool isJumpButtonPressed = false;

    // ===== GRAB (ADDED) =====
    bool isGrabButtonPressed = false;
    bool isGrabbingActive = false;
    public bool IsGrabbingActive => isGrabbingActive;
    HandGrabHandler[] handGrabHandlers;
    // ========================

    //Controller settings
    float maxSpeed = 3;

    //States
    bool isGrounded = false;

    //Raycasts
    RaycastHit[] raycastHits = new RaycastHit[10];

    //Syncing of physics objects
    SyncPhysicsObject[] syncPhysicsObjects;

    // =========================
    // RAGDOLL
    // =========================
    [Header("Ragdoll")]
    [SerializeField] float reviveDelay = 3f;
    [SerializeField] float ragdollSpring = 0f;

    bool isActiveRagdoll = true;
    public bool IsActiveRagdoll => isActiveRagdoll;
    public bool IsGrabingActive => isGrabbingActive; // именно Grabing, как у тебя в аниматоре/коде

    float startSlerpPositionSpring;
    float lastTimeBecameRagdoll = -999f;

    void Awake()
    {
        syncPhysicsObjects = GetComponentsInChildren<SyncPhysicsObject>();

        // GRAB (ADDED)
        handGrabHandlers = GetComponentsInChildren<HandGrabHandler>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (mainJoint != null)
            startSlerpPositionSpring = mainJoint.slerpDrive.positionSpring;
    }

    void Update()
    {
        //Move input
        moveInputVector.x = Input.GetAxis("Horizontal");
        moveInputVector.y = Input.GetAxis("Vertical");

        if (Input.GetKeyDown(KeyCode.Space))
            isJumpButtonPressed = true;

        // GRAB (ADDED)
        isGrabButtonPressed = Input.GetKey(KeyCode.G);
        isGrabbingActive = isGrabButtonPressed;

        // RAGDOLL test
        if (Input.GetKeyDown(KeyCode.R))
            MakeRagdoll();

        if (Input.GetKeyDown(KeyCode.T))
        {
            if (Time.time - lastTimeBecameRagdoll >= reviveDelay)
                MakeActiveRagdoll();
        }
    }

    void FixedUpdate()
    {
        // Если мы в обычном ragdoll — не управляем персонажем и не обновляем grab
        if (!isActiveRagdoll)
            return;

        //Assume that we are not grounded. 
        isGrounded = false;

        //Check if we are grounded
        int numberOfHits = Physics.SphereCastNonAlloc(rigidbody3D.position, 0.1f, transform.up * -1, raycastHits, 0.5f);

        //Check for valid results
        for (int i = 0; i < numberOfHits; i++)
        {
            //Ignore self hits
            if (raycastHits[i].transform.root == transform)
                continue;

            isGrounded = true;
            break;
        }

        //Apply extra gravity to charcter to make it less floaty
        if (!isGrounded)
            rigidbody3D.AddForce(Vector3.down * 10);

        float inputMagnitued = moveInputVector.magnitude;

        Vector3 localVelocifyVsForward = transform.forward * Vector3.Dot(transform.forward, rigidbody3D.linearVelocity);
        float localForwardVelocity = localVelocifyVsForward.magnitude;

        if (inputMagnitued != 0)
        {
            Quaternion desiredDirection = Quaternion.LookRotation(
                new Vector3(moveInputVector.x, 0, moveInputVector.y * -1),
                transform.up
            );

            //Rotate target towards direction
            mainJoint.targetRotation = Quaternion.RotateTowards(
                mainJoint.targetRotation,
                desiredDirection,
                Time.fixedDeltaTime * 300
            );

            if (localForwardVelocity < maxSpeed)
            {
                //Move the character in the direction it is facing
                rigidbody3D.AddForce(transform.forward * inputMagnitued * 30);
            }
        }

        if (isGrounded && isJumpButtonPressed)
        {
            rigidbody3D.AddForce(Vector3.up * 20, ForceMode.Impulse);
            isJumpButtonPressed = false;
        }

        animator.SetFloat("movementSpeed", localForwardVelocity * 0.4f);

        // Update the joints rotation based on the animations
        for (int i = 0; i < syncPhysicsObjects.Length; i++)
        {
            syncPhysicsObjects[i].UpdateJointFromAnimation();
        }

        // GRAB (ADDED): обновляем логику рук/захвата
        if (handGrabHandlers != null)
        {
            foreach (HandGrabHandler handGrabHandler in handGrabHandlers)
                handGrabHandler.UpdateState();
        }
    }

    // =========================
    // RAGDOLL METHODS
    // =========================

    void MakeRagdoll()
    {
        if (!isActiveRagdoll)
            return;

        lastTimeBecameRagdoll = Time.time;

        if (mainJoint != null)
        {
            JointDrive drive = mainJoint.slerpDrive;
            drive.positionSpring = ragdollSpring;
            mainJoint.slerpDrive = drive;
        }

        if (syncPhysicsObjects != null)
        {
            for (int i = 0; i < syncPhysicsObjects.Length; i++)
                syncPhysicsObjects[i].MakeRagdoll();
        }

        if (animator != null)
            animator.enabled = false;

        isActiveRagdoll = false;

        // GRAB (ADDED): отключаем grab в ragdoll
        isGrabbingActive = false;
    }

    void MakeActiveRagdoll()
    {
        if (isActiveRagdoll)
            return;

        if (mainJoint != null)
        {
            JointDrive drive = mainJoint.slerpDrive;
            drive.positionSpring = startSlerpPositionSpring;
            mainJoint.slerpDrive = drive;
        }

        if (syncPhysicsObjects != null)
        {
            for (int i = 0; i < syncPhysicsObjects.Length; i++)
                syncPhysicsObjects[i].MakeActiveRagdoll();
        }

        if (animator != null)
            animator.enabled = true;

        isActiveRagdoll = true;

        // GRAB (ADDED): при вставании grab выключен, включится снова при зажатом G
        isGrabbingActive = false;
    }

    public void OnPlayerBodyPartHit()
    {
        if (!isActiveRagdoll)
            return;

        MakeRagdoll();
    }
}