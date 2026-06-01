using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using TMPro;

public class PerspectiveScaling : MonoBehaviour
{
    [Header("Settings")]
    public float pickupRange = 25f;
    public float heldDistance = 0.8f; // Ultra-close for maximum "Subliminal" feel
    public LayerMask environmentMask;
    public Transform playerCamera;

    [Header("UI References")]
    public AnimalNFTCard nftCard;
    public GameObject selectionRing;

    [Header("Scaling Polish")]
    public float scaleSmoothing = 20f; 
    public float positionSmoothing = 20f;
    public float minHeldDistance = 0.4f;
    public float wallOffset = 0.15f; 

    private GameObject heldAnimal;
    private float originalDistance;
    private Vector3 originalScale;
    private Transform selectionRingInstance;

    private float currentScaleFactor = 1f;

    private InputAction fireAction; 
    private InputAction interactAction;

    void Start()
    {
        fireAction = InputSystem.actions.FindAction("Attack"); 
        interactAction = InputSystem.actions.FindAction("Interact");
        
        if (selectionRing != null)
        {
            selectionRingInstance = Instantiate(selectionRing).transform;
            selectionRingInstance.gameObject.SetActive(false);
        }

        if (nftCard == null) nftCard = Object.FindAnyObjectByType<AnimalNFTCard>();
    }

    void Update()
    {
        if (heldAnimal == null)
        {
            HandleSelection();
            
            bool pickupPressed = false;
            if (fireAction != null && fireAction.WasPressedThisFrame()) pickupPressed = true;
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) pickupPressed = true;

            if (pickupPressed) TryPickup();
        }
        else
        {
            UpdateScalingAndPosition();
            
            bool releasePressed = false;
            if (interactAction != null && interactAction.WasPressedThisFrame()) releasePressed = true;
            if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame) releasePressed = true;

            if (releasePressed)
            {
                TryRelease();
            }
        }
    }

    void HandleSelection()
    {
        RaycastHit hit;
        if (Physics.Raycast(playerCamera.position, playerCamera.forward, out hit, pickupRange))
        {
            if (hit.collider.CompareTag("Animal"))
            {
                if (selectionRingInstance != null)
                {
                    selectionRingInstance.gameObject.SetActive(true);
                    selectionRingInstance.position = hit.collider.transform.position + Vector3.up * 0.05f;
                    
                    float boundsSize = Mathf.Max(hit.collider.bounds.size.x, hit.collider.bounds.size.z);
                    selectionRingInstance.localScale = new Vector3(boundsSize * 1.5f, 0.01f, boundsSize * 1.5f);
                }
                return;
            }
        }
        if (selectionRingInstance != null) selectionRingInstance.gameObject.SetActive(false);
    }

    void TryPickup()
    {
        RaycastHit hit;
        if (Physics.Raycast(playerCamera.position, playerCamera.forward, out hit, pickupRange))
        {
            if (hit.collider.CompareTag("Animal"))
            {
                heldAnimal = hit.collider.gameObject;
                originalScale = heldAnimal.transform.localScale;
                originalDistance = Vector3.Distance(playerCamera.position, heldAnimal.transform.position);

                currentScaleFactor = 1f;

                if (heldAnimal.TryGetComponent<Rigidbody>(out var rb)) 
                {
                    rb.isKinematic = true;
                    rb.useGravity = false;
                }
                if (heldAnimal.TryGetComponent<AnimalWander>(out var wander)) wander.isHeld = true;

                if (selectionRingInstance != null) selectionRingInstance.gameObject.SetActive(false);
            }
        }
    }

    void UpdateScalingAndPosition()
    {
        RaycastHit hit;
        float distToWall = 20f; 
        int oldLayer = heldAnimal.layer;
        heldAnimal.layer = 2; // Ignore Raycast layer

        if (Physics.Raycast(playerCamera.position, playerCamera.forward, out hit, 100f, environmentMask))
        {
            distToWall = hit.distance;
        }
        else
        {
            distToWall = 20f;
        }

        heldAnimal.layer = oldLayer;

        // 1. Perspective Scaling: The scale is ALWAYS based on the environmental distance
        float targetScaleFactor = distToWall / originalDistance;

        // 2. Position: Pull it VERY close to the camera (1 meter)
        // If the wall is closer than 1m, we push it back slightly to avoid clipping
        float targetDistance = Mathf.Min(heldDistance, distToWall - wallOffset);
        targetDistance = Mathf.Max(targetDistance, minHeldDistance);

        Vector3 targetPos = playerCamera.position + playerCamera.forward * targetDistance;

        // 3. Smooth but rapid transitions
        float lerpDelta = Time.deltaTime * positionSmoothing;
        
        currentScaleFactor = Mathf.Lerp(currentScaleFactor, targetScaleFactor, lerpDelta);
        heldAnimal.transform.localScale = originalScale * currentScaleFactor;
        heldAnimal.transform.position = Vector3.Lerp(heldAnimal.transform.position, targetPos, lerpDelta);
    }

    void TryRelease()
    {
        RaycastHit hit;
        bool lookingAtPedestal = false;
        Vector3 finalPos = playerCamera.position + playerCamera.forward * 5f; // Default release point

        // Check for pedestal or ground
        if (Physics.Raycast(playerCamera.position, playerCamera.forward, out hit, 100f, environmentMask))
        {
            finalPos = hit.point;
            if (hit.collider.CompareTag("Pedestal"))
            {
                lookingAtPedestal = true;
                finalPos = hit.collider.transform.position + Vector3.up * 0.1f;
            }
        }

        if (lookingAtPedestal)
        {
            StartCoroutine(SmoothAdoption(heldAnimal, finalPos, currentScaleFactor));
        }
        else
        {
            StartCoroutine(SmoothDrop(heldAnimal, finalPos));
        }

        heldAnimal = null;
    }

    IEnumerator SmoothAdoption(GameObject animal, Vector3 targetPos, float scaleFactor)
    {
        float elapsed = 0;
        float duration = 0.5f;
        Vector3 startPos = animal.transform.position;
        Vector3 startScale = animal.transform.localScale;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            t = Mathf.SmoothStep(0, 1, t);
            animal.transform.position = Vector3.Lerp(startPos, targetPos, t);
            animal.transform.localScale = Vector3.Lerp(startScale, originalScale, t);
            yield return null;
        }

        if (nftCard != null) nftCard.Show(animal, scaleFactor, () => {
             FinishRelease(animal);
        });
    }

    IEnumerator SmoothDrop(GameObject animal, Vector3 targetPos)
    {
        float elapsed = 0;
        float duration = 0.3f;
        Vector3 startPos = animal.transform.position;
        Vector3 startScale = animal.transform.localScale;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            animal.transform.position = Vector3.Lerp(startPos, targetPos, t);
            animal.transform.localScale = Vector3.Lerp(startScale, originalScale, t);
            yield return null;
        }

        // Try to find the floor even if we were released in the sky
        if (Physics.Raycast(targetPos + Vector3.up, Vector3.down, out RaycastHit hit, 50f, environmentMask))
        {
            animal.transform.position = hit.point;
        }

        FinishRelease(animal);
    }

    void FinishRelease(GameObject animal)
    {
        if (animal == null) return;
        if (animal.TryGetComponent<Rigidbody>(out var rb)) 
        {
            rb.isKinematic = false;
            rb.useGravity = true;
        }
        if (animal.TryGetComponent<AnimalWander>(out var wander)) wander.isHeld = false;
    }
}



