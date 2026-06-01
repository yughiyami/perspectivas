using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class AnimalNFTCard : MonoBehaviour
{
    [Header("UI References")]
    public GameObject cardPanel;
    public TextMeshProUGUI animalNameText;
    public Image rarityBadge;
    public TextMeshProUGUI rarityText;
    public TextMeshProUGUI scaleText;
    public UnityEngine.UI.Button mintButton;
    public UnityEngine.UI.Button releaseButton;
    public RawImage animalLivePreview; // Live preview from RT

    [Header("Rarity Colors")]
    public Color commonColor = Color.white;
    public Color rareColor = new Color(0.2f, 0.6f, 1f); 
    public Color epicColor = new Color(1f, 0.84f, 0f); 

    [Header("Animation Settings")]
    public float animationDuration = 0.3f;

    private System.Action onReleaseCallback;
    private string currentAnimalName;
    private string currentRarity;
    private float currentScale;
    private Camera previewCamera;
    private RenderTexture previewRT;

    void Awake()
    {
        cardPanel.SetActive(false);
        mintButton.onClick.AddListener(OnMintClicked);
        releaseButton.onClick.AddListener(OnReleaseClicked);
        SetupPreviewSystem();
    }

    void SetupPreviewSystem()
    {
        if (previewCamera == null)
        {
            GameObject camObj = new GameObject("AnimalPreviewCamera");
            previewCamera = camObj.AddComponent<Camera>();
            previewCamera.clearFlags = CameraClearFlags.SolidColor;
            previewCamera.backgroundColor = new Color(0.05f, 0.05f, 0.05f, 1f);
            previewCamera.cullingMask = ~0; 
            previewCamera.enabled = false;
        }

        if (previewRT == null)
        {
            previewRT = new RenderTexture(512, 512, 16);
            previewRT.Create();
            previewCamera.targetTexture = previewRT;
        }
        
        if (animalLivePreview != null) animalLivePreview.texture = previewRT;
    }

    public void Show(GameObject animal, float scaleFactor, System.Action onRelease)
    {
        if (animal == null) return;
        
        // Ensure preview system is ready
        SetupPreviewSystem();

        currentAnimalName = animal.name.Replace("(Clone)", "");
        currentScale = scaleFactor;
        onReleaseCallback = onRelease;

        // ... rest of the logic

        // Rarity based on scale factor achieved
        Color badgeColor;
        if (scaleFactor < 1.5f) { currentRarity = "COMÚN"; badgeColor = commonColor; }
        else if (scaleFactor < 3f) { currentRarity = "RARO"; badgeColor = rareColor; }
        else { currentRarity = "ÉPICO"; badgeColor = epicColor; }

        animalNameText.text = currentAnimalName.ToUpper();
        rarityText.text = currentRarity;
        rarityBadge.color = badgeColor;
        scaleText.text = "Mult. Genético: " + scaleFactor.ToString("F2") + "x";

        // Position camera to look at animal
        previewCamera.transform.position = animal.transform.position + animal.transform.forward * 3f + Vector3.up * 1f;
        previewCamera.transform.LookAt(animal.transform.position + Vector3.up * 0.5f);
        previewCamera.enabled = true;

        cardPanel.SetActive(true);
        CanvasGroup cg = cardPanel.GetComponent<CanvasGroup>();
        if (cg == null) cg = cardPanel.AddComponent<CanvasGroup>();
        StartCoroutine(AnimateEntrance(cg));

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void OnMintClicked()
    {
        Debug.Log($"<color=gold>[BLOCKCHAIN]</color> NFT Minteado: {currentAnimalName} | {currentRarity} | {currentScale:F2}x");
        OnReleaseClicked();
    }

    private void OnReleaseClicked()
    {
        previewCamera.enabled = false;
        CanvasGroup cg = cardPanel.GetComponent<CanvasGroup>();
        StartCoroutine(AnimateExit(cg));
    }

    private IEnumerator AnimateEntrance(CanvasGroup cg)
    {
        float elapsed = 0;
        cardPanel.transform.localScale = Vector3.one * 0.9f;
        cg.alpha = 0;
        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / animationDuration;
            cardPanel.transform.localScale = Vector3.Lerp(Vector3.one * 0.9f, Vector3.one, t);
            cg.alpha = t;
            yield return null;
        }
    }

    private IEnumerator AnimateExit(CanvasGroup cg)
    {
        float elapsed = 0;
        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;
            cg.alpha = 1 - (elapsed / animationDuration);
            yield return null;
        }
        cardPanel.SetActive(false);
        onReleaseCallback?.Invoke();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}

