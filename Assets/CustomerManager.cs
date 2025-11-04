using UnityEngine;
using System.Collections.Generic;

public class CustomerManager : MonoBehaviour
{
    public GameObject[] customerPrefab;           // Prefab of the customer to spawn
    public Transform player;                    // Reference to the player

    private Transform[] spawnPoints;            // Spawn points from children
    private List<GameObject> activeCustomers = new List<GameObject>();
    private List<GameObject> customersWaitingToBeDestroyed = new List<GameObject>();

    private const float MAX_DISTANCE = 100f;
    public int MAX_CUSTOMERS = 5;

    void Start()
    {
        // Get all child transforms of this object (excluding itself)
        List<Transform> points = new List<Transform>();
        foreach (Transform child in transform)
        {
            points.Add(child);
        }
        spawnPoints = points.ToArray();

        // Spawn initial customers
        for (int i = 0; i < MAX_CUSTOMERS; i++)
        {
            SpawnInitialCustomers();
        }
    }

    void Update()
    {
        // Check and remove customers whose fare has ended and are far from the player
        for (int i = customersWaitingToBeDestroyed.Count - 1; i >= 0; i--)
        {
            GameObject customer = customersWaitingToBeDestroyed[i];
            if (Vector3.Distance(player.position, customer.transform.position) > MAX_DISTANCE)
            {
                customersWaitingToBeDestroyed.RemoveAt(i);
                activeCustomers.Remove(customer);
                Destroy(customer);

                // Spawn a replacement customer
                SpawnCustomer();
            }
        }
    }

    public void FareEnded(GameObject customer)
    {
        if (activeCustomers.Contains(customer) && !customersWaitingToBeDestroyed.Contains(customer))
        {
            customersWaitingToBeDestroyed.Add(customer);
        }
    }

    void SpawnCustomer()
    {
        if (activeCustomers.Count >= MAX_CUSTOMERS || spawnPoints.Length == 0) return;

        // Get spawn points that are far from player and not already occupied
        List<Transform> validPoints = new List<Transform>();

        foreach (Transform point in spawnPoints)
        {
            bool occupied = false;

            foreach (GameObject customer in activeCustomers)
            {
                // Consider same position within a small margin (to avoid floating point errors)
                if (Vector3.Distance(customer.transform.position, point.position) < 1f)
                {
                    occupied = true;
                    break;
                }
            }

            if (!occupied && Vector3.Distance(player.position, point.position) > MAX_DISTANCE)
            {
                validPoints.Add(point);
            }
        }

        // If no valid points available, skip
        if (validPoints.Count == 0) return;

        Transform spawnPoint = validPoints[Random.Range(0, validPoints.Count)];
        GameObject newCustomer = Instantiate(customerPrefab[Random.Range(0,customerPrefab.Length)], spawnPoint.position, Quaternion.identity);
        activeCustomers.Add(newCustomer);
    }

    void SpawnInitialCustomers()
    {
        // Get spawn points that are far from player and not already occupied
        List<Transform> validPoints = new List<Transform>();

        foreach (Transform point in spawnPoints)
        {
            bool occupied = false;

            foreach (GameObject customer in activeCustomers)
            {
                // Consider same position within a small margin (to avoid floating point errors)
                if (Vector3.Distance(customer.transform.position, point.position) < 1f)
                {
                    occupied = true;
                    break;
                }
            }

            if (!occupied)
            {
                validPoints.Add(point);
            }
        }

        // If no valid points available, skip
        if (validPoints.Count == 0) return;

        Transform spawnPoint = validPoints[Random.Range(0, validPoints.Count)];
        GameObject newCustomer = Instantiate(customerPrefab[Random.Range(0, customerPrefab.Length)], spawnPoint.position, Quaternion.identity);
        activeCustomers.Add(newCustomer);
    }

}
