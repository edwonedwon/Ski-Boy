using UnityEngine;

public class SkiPointController : MonoBehaviour
{
    public Transform bottomPoint;
    public Transform raycastPoint;
    public float raycastPointHeight = 2f;

    public float moveSpeed = 5f;              // Base speed of movement
    public float turnSpeed = 2f;             // Speed of turning left and right
    public float groundCheckDistance = 5f;  // Distance to check for the ground
    public LayerMask groundLayer;            // Layer mask to identify the ground
    public float slopeFriction = 0.9f;       // Friction factor, lower values = less sliding

    Vector3 moveDirection = Vector3.forward; // Direction of movement
    Vector3 slopeDirection = Vector3.zero;   // Direction along the slope

    void Update()
    {
        HandleInput();
        AdjustToGround();
        MoveAlongSlope();
    }

    private void HandleInput()
    {
        // Get player input for turning
        float horizontalInput = Input.GetAxis("Horizontal");

        // Rotate the move direction based on player input
        if (horizontalInput != 0)
        {
            Quaternion rotation = Quaternion.Euler(0, horizontalInput * turnSpeed, 0);
            // moveDirection = transform.forward;
            moveDirection = rotation * moveDirection;
            moveDirection.Normalize();
        }
    }

    private void AdjustToGround()
    {
        raycastPoint.position = bottomPoint.position + Vector3.up * raycastPointHeight;

        // Raycast to detect the ground
        if (Physics.Raycast(raycastPoint.position, Vector3.down, out RaycastHit hit, groundCheckDistance, groundLayer))
        {
            // Position the object on the ground plus the offset
            Vector3 bottomPointOffset = transform.position - bottomPoint.position;
            transform.position = hit.point + bottomPointOffset;

            // Calculate the slope direction based on the ground's normal
            Vector3 groundNormal = hit.normal;
            slopeDirection = Vector3.Cross(Vector3.Cross(groundNormal, Vector3.down), groundNormal).normalized;
            transform.rotation = Quaternion.LookRotation(slopeDirection);
        }
    }

    private void MoveAlongSlope()
    {
        // Combine player input direction and slope direction
        Vector3 slopeAdjustedDirection = Vector3.Lerp(moveDirection, slopeDirection, 1 - slopeFriction);
        Vector3 totalMovement = slopeAdjustedDirection * moveSpeed * Time.deltaTime;

        // Move the object along the calculated direction
        transform.position += totalMovement;
    }

    private void OnDrawGizmos()
    {
        // Visualize the ground raycast in the scene view
        Gizmos.color = Color.red;
        Gizmos.DrawLine(raycastPoint.position, raycastPoint.position + Vector3.down * groundCheckDistance);
    }
}