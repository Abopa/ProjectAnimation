using UnityEngine;
using UnityEngine.AI;

public class BotLocomotion : MonoBehaviour
{
    public NavMeshAgent agent;
    public Rigidbody hips;
    public Transform target;

    public float moveForce = 40f;
    public float maxSpeed = 4f;

    void Start()
    {
        agent.updatePosition = false;
        agent.updateRotation = false;
    }

    void FixedUpdate()
    {
        if (target == null) return;

        agent.SetDestination(target.position);

        Vector3 desired = agent.desiredVelocity;
        desired.y = 0f;

        Vector3 currentVel = hips.linearVelocity;
        Vector3 planarVel = new Vector3(currentVel.x, 0f, currentVel.z);

        Vector3 force = (desired - planarVel) * moveForce;

        if (planarVel.magnitude < maxSpeed)
            hips.AddForce(force, ForceMode.Acceleration);
    }

    void LateUpdate()
    {
        agent.nextPosition = hips.position;
    }
}