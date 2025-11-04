using UnityEngine;

public class ArrowScript : MonoBehaviour
{
    public Transform cameraParent;
    public bool riding;
    public MeshRenderer arrowMesh;

    void Update()
    {

    }

    public void LookAtTarget(Transform target)
    {
        if (target == null || cameraParent == null) return;

        // Get direction from this object to target in world space
        Vector3 direction = target.position - transform.position;

        // Flatten direction to horizontal plane
        direction.y = 0;

        if (direction.sqrMagnitude > 0.001f)
        {
            // Calculate target rotation in world space
            Quaternion targetWorldRotation = Quaternion.LookRotation(direction);

            // Convert world rotation to local relative to camera parent
            Quaternion localRotation = Quaternion.Inverse(cameraParent.rotation) * targetWorldRotation;

            // Extract only the Y-axis angle from local rotation
            Vector3 localEuler = localRotation.eulerAngles;
            localEuler.x = 0;
            localEuler.z = 0;

            // Apply as local rotation (relative to camera)
            transform.localRotation = Quaternion.Euler(localEuler);
        }
    }

    public void Ride()
    {
        if(riding)
        {
            riding = false;
            arrowMesh.enabled = false;
        }
        else
        {
            riding=true;
            arrowMesh.enabled = true;
        }
    }
}
