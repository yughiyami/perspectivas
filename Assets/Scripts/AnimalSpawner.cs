using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

public class AnimalSpawner : MonoBehaviour
{
    public List<GameObject> animalPrefabs;
    public int spawnCount = 10;
    public float spawnRadius = 30f;

    void Start()
    {
        SpawnAnimals();
    }

    public void SpawnAnimals()
    {
        if (animalPrefabs == null || animalPrefabs.Count == 0) return;

        for (int i = 0; i < spawnCount; i++)
        {
            Vector3 randomPos = GetRandomNavMeshPosition();
            GameObject prefab = animalPrefabs[Random.Range(0, animalPrefabs.Count)];
            GameObject animal = Instantiate(prefab, randomPos, Quaternion.Euler(0, Random.Range(0, 360), 0));
            
            SetupAnimal(animal);
        }
    }

    Vector3 GetRandomNavMeshPosition()
    {
        Vector3 randomPos = transform.position + Random.insideUnitSphere * spawnRadius;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomPos, out hit, spawnRadius, NavMesh.AllAreas))
        {
            return hit.position;
        }
        return transform.position;
    }

    void SetupAnimal(GameObject animal)
    {
        animal.tag = "Animal";
        
        // Remove conflicting ithappy player control scripts if present
        var ithInput = animal.GetComponent("MovePlayerInput");
        if (ithInput) DestroyImmediate(ithInput);
        
        var ithMover = animal.GetComponent("CreatureMover");
        if (ithMover) DestroyImmediate(ithMover);
        
        var charCtrl = animal.GetComponent<CharacterController>();
        float height = 1f;
        float radius = 0.5f;
        if (charCtrl) 
        {
            height = charCtrl.height;
            radius = charCtrl.radius;
            DestroyImmediate(charCtrl);
        }

        // Add a CapsuleCollider so the player can pick them up (Raycast needs a collider)
        var collider = animal.GetComponent<CapsuleCollider>();
        if (collider == null)
        {
            collider = animal.AddComponent<CapsuleCollider>();
            collider.height = height;
            collider.radius = radius;
            collider.center = new Vector3(0, height / 2f, 0);
        }

        // Add required scripts if missing
        if (!animal.GetComponent<AnimalData>()) animal.AddComponent<AnimalData>();
        
        // Setup NavMeshAgent
        NavMeshAgent agent = animal.GetComponent<NavMeshAgent>();
        if (agent == null)
        {
            agent = animal.AddComponent<NavMeshAgent>();
            agent.speed = 2f;
            agent.acceleration = 8f;
            agent.radius = 0.3f;
        }

        // Add Rigidbody for falling support
        Rigidbody rb = animal.GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = animal.AddComponent<Rigidbody>();
            rb.isKinematic = true; // Stay kinematic for NavMesh
            rb.useGravity = true;
            rb.collisionDetectionMode = CollisionDetectionMode.Discrete;
        }

        // Add Wander
        if (!animal.GetComponent<AnimalWander>()) animal.AddComponent<AnimalWander>();
        
        // Rarity is randomized
        AnimalData data = animal.GetComponent<AnimalData>();
        data.speciesName = animal.name.Replace("(Clone)", "");
        data.rarity = (AnimalRarity)Random.Range(0, 3);
    }
}
