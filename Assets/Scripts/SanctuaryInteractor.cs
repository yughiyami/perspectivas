using UnityEngine;
using UnityEngine.InputSystem;

public class SanctuaryInteractor : MonoBehaviour
{
    [Header("Settings")]
    public float pickupRange = 20f;
    public float focusSpeed = 5f;
    public float focusScaleMultiplier = 1.2f;
    public LayerMask environmentMask;
    public Transform playerCamera;

    [Header("State")]
    private GameObject grabbedObject;
    private AnimalData grabbedData;
    private float originalDistance;
    private Vector3 originalScale;
    private Rigidbody grabbedRb;

    private GameObject focusedObject;
    private Vector3 baseScale;

    private InputAction interactAction;
    private SanctuaryUI ui;

    void Start()
    {
        interactAction = InputSystem.actions.FindAction("Interact");
        ui = Object.FindAnyObjectByType<SanctuaryUI>();
    }

    void Update()
    {
        if (grabbedObject == null)
        {
            HandleFocus();
        }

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

    void HandleFocus()
    {
        RaycastHit hit;
        if (Physics.Raycast(playerCamera.position, playerCamera.forward, out hit, pickupRange))
        {
            GameObject hitObj = hit.collider.gameObject;
            if (hitObj.GetComponent<AnimalData>())
            {
                if (focusedObject != hitObj)
                {
                    ResetFocusedObject();
                    focusedObject = hitObj;
                    baseScale = focusedObject.transform.localScale;
                }
                
                // Paso 2: El animal empieza a crecer suavemente mientras más centrado esté en pantalla
                float centeringFactor = Vector3.Dot(playerCamera.forward, (focusedObject.transform.position - playerCamera.position).normalized);
                centeringFactor = Mathf.Clamp01((centeringFactor - 0.98f) / 0.02f); // Sharp curve for "centered"
                
                Vector3 targetScale = baseScale * (1f + (focusScaleMultiplier - 1f) * centeringFactor);
                focusedObject.transform.localScale = Vector3.Lerp(focusedObject.transform.localScale, targetScale, Time.deltaTime * focusSpeed);
                
                if (ui != null && centeringFactor > 0.5f)
                {
                    ui.focusCircle.SetActive(true);
                }
                return;
            }
        }
        
        ResetFocusedObject();
        if (ui != null) ui.focusCircle.SetActive(false);
    }

    void ResetFocusedObject()
    {
        if (focusedObject != null)
        {
            focusedObject.transform.localScale = Vector3.Lerp(focusedObject.transform.localScale, baseScale, Time.deltaTime * focusSpeed);
            if (Vector3.Distance(focusedObject.transform.localScale, baseScale) < 0.01f)
            {
                focusedObject.transform.localScale = baseScale;
                focusedObject = null;
            }
        }
    }

    void TryPickup()
    {
        RaycastHit hit;
        if (Physics.Raycast(playerCamera.position, playerCamera.forward, out hit, pickupRange))
        {
            if (hit.collider.GetComponent<AnimalData>())
            {
                grabbedObject = hit.collider.gameObject;
                grabbedData = grabbedObject.GetComponent<AnimalData>();
                grabbedRb = grabbedObject.GetComponent<Rigidbody>();
                
                if (grabbedRb)
                {
                    grabbedRb.isKinematic = true;
                }

                originalScale = grabbedObject.transform.localScale;
                originalDistance = Vector3.Distance(playerCamera.position, grabbedObject.transform.position);
                
                grabbedObject.layer = 2; // Ignore Raycast
                focusedObject = null;
            }
        }
    }

    void UpdateObjectPositionAndScale()
    {
        RaycastHit hit;
        float targetDistance = 50f; // Max distance
        
        if (Physics.Raycast(playerCamera.position, playerCamera.forward, out hit, 100f, environmentMask))
        {
            targetDistance = hit.distance;
        }

        // Perspective Scaling
        float scaleFactor = targetDistance / originalDistance;
        grabbedObject.transform.localScale = originalScale * scaleFactor;
        
        grabbedObject.transform.position = playerCamera.position + playerCamera.forward * targetDistance;
    }

    void Drop()
    {
        if (grabbedObject != null)
        {
            grabbedObject.layer = 0;
            if (grabbedRb)
            {
                grabbedRb.isKinematic = false;
            }
            grabbedObject = null;
            grabbedData = null;
        }
    }
}

