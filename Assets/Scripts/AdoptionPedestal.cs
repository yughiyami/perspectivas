using UnityEngine;
using System;

public class AdoptionPedestal : MonoBehaviour
{
    public static event Action<AnimalData> OnAnimalAdopted;

    private void OnTriggerEnter(Collider other)
    {
        AnimalData data = other.GetComponentInParent<AnimalData>();
        if (data != null)
        {
            // Optional: check if the animal is being held. 
            // If it has a Rigidbody and it's not kinematic, it's dropped.
            Rigidbody rb = data.GetComponent<Rigidbody>();
            if (rb != null && !rb.isKinematic)
            {
                OnAnimalAdopted?.Invoke(data);
            }
        }
    }
}
