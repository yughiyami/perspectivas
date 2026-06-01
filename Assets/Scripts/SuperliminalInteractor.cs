using UnityEngine;
using UnityEngine.InputSystem;

public class SuperliminalInteractor : MonoBehaviour
{
    public float pickupRange = 10f;
    public LayerMask environmentMask;
    public Transform playerCamera;

    private GameObject grabbedObject;
    private float originalDistance;
    private Vector3 originalScale;
    private Rigidbody grabbedRb;
    private int originalLayer;

    private InputAction interactAction;

    void Start()
    {
        interactAction = InputSystem.actions.FindAction("Interact");
    }

    void Update()
    {
        if (interactAction.WasPressedThisFrame())
        {
            if (grabbedObject == null)
            {
                TryPickup();
            }
            else
            {
                Drop();
            }
        }

        if (grabbedObject != null)
        {
            UpdateObjectPositionAndScale();
        }
    }

    void TryPickup()
    {
        RaycastHit hit;
        if (Physics.Raycast(playerCamera.position, playerCamera.forward, out hit, pickupRange))
        {
            if (hit.collider.GetComponent<PerspectiveObject>())
            {
                grabbedObject = hit.collider.gameObject;
                grabbedRb = grabbedObject.GetComponent<Rigidbody>();
                
                if (grabbedRb)
                {
                    grabbedRb.isKinematic = true;
                    grabbedRb.useGravity = false;
                }

                originalScale = grabbedObject.transform.localScale;
                originalDistance = Vector3.Distance(playerCamera.position, grabbedObject.transform.position);
                
                originalLayer = grabbedObject.layer;
                grabbedObject.layer = 2; // Ignore Raycast layer
            }
        }
    }

    void UpdateObjectPositionAndScale()
    {
        RaycastHit hit;
        float targetDistance = 20f; 
        
        // Raycast forward, ignoring the held object (layer 2)
        if (Physics.Raycast(playerCamera.position, playerCamera.forward, out hit, 100f, environmentMask))
        {
            // Calculate an offset so the object doesn't clip into the wall
            // We can use the object's bounds. For simplicity, we'll just use a small offset.
            targetDistance = hit.distance;
        }

        // Calculate new scale to maintain visual size
        float scaleFactor = targetDistance / originalDistance;
        grabbedObject.transform.localScale = originalScale * scaleFactor;
        
        // Position it at the target distance
        grabbedObject.transform.position = playerCamera.position + playerCamera.forward * targetDistance;
    }

    void Drop()
    {
        if (grabbedRb)
        {
            grabbedRb.isKinematic = false;
            grabbedRb.useGravity = true;
        }
        grabbedObject.layer = originalLayer;
        grabbedObject = null;
    }
}

