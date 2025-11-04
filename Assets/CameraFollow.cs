using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;           // Assign the autorickshaw here
    public Vector3 offset = new Vector3(0f, 4f, -6f); // Position behind and above the rickshaw
    public float smoothSpeed = 5f;     // How quickly the camera follows
    public float rotateSpeed = 5f;     // For rotating with the auto

    void Update()
    {
        if (!target) return;

        // Desired camera position
        Vector3 desiredPosition = target.position + target.TransformDirection(offset);
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

        // Look at the auto
        Quaternion desiredRotation = Quaternion.LookRotation(target.position - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, rotateSpeed * Time.deltaTime);
    }
}
