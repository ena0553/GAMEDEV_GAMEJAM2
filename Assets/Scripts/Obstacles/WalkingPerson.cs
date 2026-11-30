using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Rigidbody))]
public class WalkingPerson : MonoBehaviour
{
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private float turnSpeed = 180f; // degrees per second
    [SerializeField] private List<Transform> pointsToMoveTo;

    private Animator animator;
    private Rigidbody rb;
    private Transform currentDestination;
    private int currentDestinationIndex = 0;
    private bool isDead = false;

    private static bool personKilled = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
        currentDestination = pointsToMoveTo[0];
    }

    void Update()
    {
        if (isDead) return;

        // Rotate toward destination
        Vector3 direction = currentDestination.position - transform.position;
        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                turnSpeed * Time.deltaTime
            );
        }

        // Move toward destination
        transform.position = Vector3.MoveTowards(
            transform.position,
            currentDestination.position,
            walkSpeed * Time.deltaTime
        );

        if (transform.position == currentDestination.position)
        {
            print("Reached");
            currentDestinationIndex += 1;
            currentDestinationIndex %= pointsToMoveTo.Count;
            currentDestination = pointsToMoveTo[currentDestinationIndex];
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player") && !isDead)
        {
            isDead = true;
            animator.SetBool("IsDead", true);
            rb.isKinematic = false;

            if (!personKilled)
            {
                personKilled = true;
                EventManager.TriggerPersonKilledEvent();
            }
        }
    }
}
