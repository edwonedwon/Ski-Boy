using UnityEngine;

public class PlayerCameraControl : MonoBehaviour
{
    public Transform target;               // The target the camera follows
    public Vector3 offset = new Vector3(0, 5, -10); // Offset from the target
    public float positionSmoothTime = 0.3f; // Smoothing time for position
    public float rotationSmoothTime = 0.1f; // Smoothing time for rotation

    private Vector3 velocity = Vector3.zero; // Velocity used by SmoothDamp

    void LateUpdate()
    {
        if (target == null) return;

        // Smoothly move to the target's position + offset
        Vector3 targetPosition = target.position + target.rotation * offset;
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, positionSmoothTime);

        // Smoothly rotate to match the target's rotation
        Quaternion targetRotation = Quaternion.LookRotation(target.position - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime / rotationSmoothTime);
    }
}