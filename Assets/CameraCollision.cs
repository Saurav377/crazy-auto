using UnityEngine;

public class CameraCollision : MonoBehaviour
{
    public Transform target;                 // The target the camera should follow (e.g., the car)
    public float minDistance = 1.0f;         // Minimum camera distance from the target
    public float maxDistance = 4.0f;         // Maximum camera distance from the target
    public float smooth = 10.0f;             // How smoothly the camera moves
    private Vector3 dollyDir;                // Initial direction of the camera from the target
    public Vector3 dollyDirAdjusted;         // Adjusted direction based on collisions
    public float distance;                   // Current distance of the camera

    void Awake()
    {
        if (target == null)
        {
            Debug.LogError("CameraCollision: Target is not assigned!");
            enabled = false;
            return;
        }

        // Calculate direction and starting distance from the target
        dollyDir = (transform.position - target.position).normalized;
        distance = Vector3.Distance(transform.position, target.position);
    }

    void LateUpdate()
    {
        if (target == null) return;

        // Calculate the desired camera position
        Vector3 desiredCameraPos = target.position + dollyDir * maxDistance;
        RaycastHit hit;

        // Check if there's an obstacle between the target and the desired camera position
        if (Physics.Linecast(target.position, desiredCameraPos, out hit))
        {
            distance = Mathf.Clamp(hit.distance * 0.9f, minDistance, maxDistance);
        }
        else
        {
            distance = maxDistance;
        }

        // Smoothly move the camera to the new position
        Vector3 newCameraPos = target.position + dollyDir * distance;
        transform.position = Vector3.Lerp(transform.position, newCameraPos, Time.deltaTime * smooth);
    }
}
