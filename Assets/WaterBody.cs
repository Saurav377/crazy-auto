using UnityEngine;
using System.Collections;

public class WaterBody : MonoBehaviour
{
    public Transform respawnPoint, auto;
    public GameObject mainCamera;
    public GameObject waterText;

    private Rigidbody autoRb;

    void Start()
    {
        autoRb = auto.GetComponent<Rigidbody>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            mainCamera.GetComponent<CameraScript>().enabled = false;
            StartCoroutine(Respawn());
        }
    }

    IEnumerator Respawn()
    {
        yield return new WaitForSeconds(2f);

        Debug.Log("Respawning...");

        // Stop physics simulation temporarily
        autoRb.isKinematic = true;

        // Move and rotate manually
        auto.position = respawnPoint.position;
        auto.rotation = Quaternion.identity;

        // Re-enable physics
        autoRb.isKinematic = false;

        // NOW it's safe to reset velocities
        autoRb.linearVelocity = Vector3.zero;
        autoRb.angularVelocity = Vector3.zero;
        autoRb.WakeUp();

        yield return new WaitForSeconds(0.5f);
        mainCamera.GetComponent<CameraScript>().enabled = true;
        waterText.SetActive(true);
        yield return new WaitForSeconds(2f);
        waterText.SetActive(false);
    }


}
