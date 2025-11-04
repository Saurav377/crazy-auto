using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

public class CameraScript : MonoBehaviour
{
    public Transform car;
    public float distance = 5f;
    public float height = 2f;
    public float rotationSpeed = 5f;
    public float followSpeed = 10f;

    public float autoCenterDelay = 2f;
    public float autoCenterSpeed = 3f;

    public Vector3 centerOffset = new Vector3(0, 2f, -5f);
    private Vector3 defaultCenterOffset;

    public bool isManuallyControlled = false;
    private Vector3 offset;
    private float yaw;
    private float pitch;
    private float idleTime = 0f;

    public float minPitch = -20f;
    public float maxPitch = 60f;
    public Transform[] entryCams;
    public bool entryCamEnabled;
    public Transform defaultPos;

    // Collision-related fields
    public float minDistance = 1f;
    public float maxDistance = 4f;
    public float collisionSmooth = 10f;

    private void Start()
    {
        offset = centerOffset;
        defaultCenterOffset = centerOffset;
    }

    public void SetCar(GameObject nearcar)
    {
        car = nearcar.GetComponent<Transform>();
    }

    private void LateUpdate()
    {
        if (car == null) return;

        if (!entryCamEnabled)
        {
            HandleMouseRotation();
            FollowCarWithCollision();
            AutoCenterCamera();
        }
    }

    private void HandleMouseRotation()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        if (Mathf.Abs(mouseX) > 0.1f || Mathf.Abs(mouseY) > 0.1f)
        {
            isManuallyControlled = true;
            idleTime = 0f;
            yaw += mouseX * rotationSpeed;
            pitch -= mouseY * rotationSpeed;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }
        else
        {
            idleTime += Time.deltaTime;
        }
    }

    private void FollowCarWithCollision()
    {
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        Vector3 desiredCameraOffset = rotation * centerOffset;
        Vector3 desiredCameraPos = car.position + desiredCameraOffset;

        RaycastHit hit;
        float targetDistance = desiredCameraOffset.magnitude;

        if (Physics.Linecast(car.position, desiredCameraPos, out hit, ~0, QueryTriggerInteraction.Ignore))
        {
            targetDistance = Mathf.Clamp(hit.distance * 0.9f, minDistance, maxDistance);
        }
        else
        {
            targetDistance = maxDistance;
        }


        Vector3 adjustedPos = car.position + desiredCameraOffset.normalized * targetDistance;
        transform.position = Vector3.Lerp(transform.position, adjustedPos, Time.deltaTime * collisionSmooth);
        transform.LookAt(car.position + Vector3.up * 1f);
    }

    private void AutoCenterCamera()
    {
        if (idleTime > autoCenterDelay)
        {
            isManuallyControlled = false;
            yaw = Mathf.LerpAngle(yaw, car.eulerAngles.y, autoCenterSpeed * Time.deltaTime);
            pitch = Mathf.Lerp(pitch, 0, autoCenterSpeed * Time.deltaTime);

            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
            Vector3 desiredCameraOffset = rotation * centerOffset;
            Vector3 desiredCameraPos = car.position + desiredCameraOffset;

            RaycastHit hit;
            float targetDistance = desiredCameraOffset.magnitude;

            if (Physics.Linecast(car.position, desiredCameraPos, out hit, ~0, QueryTriggerInteraction.Ignore))
            {
                targetDistance = Mathf.Clamp(hit.distance * 0.9f, minDistance, maxDistance);
            }
            else
            {
                targetDistance = maxDistance;
            }


            Vector3 adjustedPos = car.position + desiredCameraOffset.normalized * targetDistance;
            transform.position = Vector3.Lerp(transform.position, adjustedPos, Time.deltaTime * collisionSmooth);
            transform.LookAt(car.position + Vector3.up * 1f);
        }
    }

    public void EntryCam()
    {
        StartCoroutine(SwitchCam());
    }

    IEnumerator SwitchCam()
    {
        entryCamEnabled = true;
        Transform entryCam = entryCams[Random.Range(0, entryCams.Length)];
        transform.position = entryCam.position;
        transform.rotation = entryCam.rotation;
        yield return new WaitForSeconds(2f);
        transform.position = defaultPos.position;
        transform.rotation = defaultPos.rotation;
        entryCamEnabled = false;
    }
}
