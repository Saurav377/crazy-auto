using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class CustomerScript : MonoBehaviour
{
    public Transform autoRickshaw;
    AutoRickshawScript autoRickshawScript;
    public CapsuleCollider bodyCollider;
    public bool entered = false;
    public float rotationSpeed = 5f;
    public Animator anim;
    public bool autoNear;

    public Transform[] dropOffLocations;
    private Transform targetDropOff;
    public ArrowScript arrow;
    public int fare;

    public bool tripFinished;

    public float minimumDropOffDistance = 20f; // Minimum required distance for drop-off
    CustomerManager customerManager;
    MoneyManager moneyManager;
    public GameObject arrowCustomer;

    void Start()
    {
        autoRickshaw = FindAnyObjectByType<AutoRickshawScript>().transform;
        autoRickshawScript = autoRickshaw.GetComponent<AutoRickshawScript>();
        customerManager= FindAnyObjectByType<CustomerManager>();
        moneyManager = FindAnyObjectByType<MoneyManager>();
        arrow = FindAnyObjectByType<ArrowScript>();
        GameObject[] dropOffObjects = GameObject.FindGameObjectsWithTag("DropOff");
        dropOffLocations = new Transform[dropOffObjects.Length];

        for (int i = 0; i < dropOffObjects.Length; i++)
        {
            dropOffLocations[i] = dropOffObjects[i].transform;
        }
        
    }

    void Update()
    {
        if (!entered && autoRickshaw != null && autoRickshawScript.forHire && !tripFinished)
        {
            Vector3 direction = autoRickshaw.position - transform.position;
            direction.y = 0f;

            if (direction != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
        }

        if (autoNear && autoRickshawScript.notMoving && !entered)
        {
            EnterAuto();
            entered = true;
        }

        // Check for reaching drop-off
        if (entered && targetDropOff != null && !tripFinished)
        {
            float distance = Vector3.Distance(autoRickshaw.position, targetDropOff.position);
            if (distance < 5f && autoRickshawScript.notMoving)
            {
                StartCoroutine(Exit());
            }
            else
            {
                arrow.LookAtTarget(targetDropOff);
            }
        }

        anim.SetBool("forHire", autoRickshawScript.forHire && !tripFinished);
        arrowCustomer.SetActive(autoRickshawScript.forHire && !tripFinished);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!entered && other.CompareTag("Player") && autoRickshawScript.forHire)
        {
            autoNear = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (!entered && other.CompareTag("Player") && autoRickshawScript.forHire)
        {
            autoNear = false;
        }
    }

    public void EnterAuto()
    {
        autoRickshawScript.cantMove = true;
        autoRickshawScript.forHire = false;
        Camera.main.GetComponent<CameraScript>().EntryCam();
        bodyCollider.enabled = false;

        Transform enterPos = autoRickshaw.Find("EnterPosition");
        if (enterPos != null)
        {
            transform.position = enterPos.position;
            transform.rotation = enterPos.rotation;
        }
        else
        {
            Debug.LogError("No EnterPosition");
        }

        // Choose a drop-off location that is far enough
        if (dropOffLocations != null && dropOffLocations.Length > 0)
        {
            int attempts = 50;
            targetDropOff = null;

            for (int i = 0; i < attempts; i++)
            {
                Transform potentialDropOff = dropOffLocations[Random.Range(0, dropOffLocations.Length)];
                float distance = Vector3.Distance(autoRickshaw.position, potentialDropOff.position);

                if (distance >= minimumDropOffDistance)
                {
                    targetDropOff = potentialDropOff;
                    Debug.Log($"Selected drop-off '{targetDropOff.name}' with distance: {distance:F2} units.");
                    fare = (int)(50 + ((distance - 120) / 10 * 15));
                    if (distance > 200)
                    {
                        moneyManager.IncreaseTime(30f);
                    }
                    else
                    {
                        moneyManager.IncreaseTime(20f);
                    }
                    break;
                }
            }

            // If none meet the distance criteria, fallback to any available one
            if (targetDropOff == null)
            {
                targetDropOff = dropOffLocations[Random.Range(0, dropOffLocations.Length)];
                float fallbackDistance = Vector3.Distance(autoRickshaw.position, targetDropOff.position);
                Debug.LogWarning($"Fallback drop-off '{targetDropOff.name}' with distance: {fallbackDistance:F2} units.");
                fare = (int)(50 + ((fallbackDistance - 120) / 10 * 15));
                if (fallbackDistance > 160)
                {
                    moneyManager.IncreaseTime(40f);
                }
                else
                {
                    moneyManager.IncreaseTime(30f);
                }
            }
            targetDropOff.GetComponent<MeshRenderer>().enabled = true;
            targetDropOff.GetComponent <Animator>().enabled = true;
        }
        else
        {
            Debug.LogWarning("No drop-off locations assigned.");
        }

        StartCoroutine(Entering());
    }


    IEnumerator Entering()
    {
        anim.SetTrigger("enter");
        moneyManager.gameplay = false;
        autoRickshaw.GetComponent<Rigidbody>().isKinematic = true;
        yield return new WaitForSeconds(2f);
        moneyManager.gameplay = true;
        autoRickshaw.GetComponent<Rigidbody>().isKinematic = false;
        arrow.Ride();
        transform.SetParent(autoRickshaw);
        autoRickshawScript.cantMove = false;
    }

    IEnumerator Exit()
    {
        moneyManager.gameplay = false;
        autoRickshaw.transform.Find("driver").GetComponent<Animator>().SetTrigger("thank");
        autoRickshawScript.cantMove = true;
        autoRickshawScript.forHire = true;
        Camera.main.GetComponent<CameraScript>().EntryCam();
        tripFinished = true;
        arrow.Ride();
        Debug.Log("Reached");
        anim.SetTrigger("exit");
        transform.SetParent(null);
        bodyCollider.enabled = true;
        autoRickshaw.GetComponent<Rigidbody>().isKinematic = true;
        targetDropOff.GetComponent<MeshRenderer>().enabled = false;
        targetDropOff.GetComponent<Animator>().enabled = false;
        yield return new WaitForSeconds(2f);
        autoRickshaw.GetComponent<Rigidbody>().isKinematic = false;
        autoRickshawScript.cantMove = false;
        moneyManager.IncreaseMoney(fare);
        customerManager.FareEnded(this.gameObject);
        moneyManager.gameplay = true;

    }
}
