using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class SanctuaryUI : MonoBehaviour
{
    [Header("Info Card")]
    public GameObject infoCardPanel;
    public TextMeshProUGUI speciesText;
    public TextMeshProUGUI rarityText;
    public TextMeshProUGUI scaleText;
    public Button adoptButton;

    [Header("Reticle")]
    public Image crosshair;
    public GameObject focusCircle;

    void Start()
    {
        infoCardPanel.SetActive(false);
        focusCircle.SetActive(false);
        AdoptionPedestal.OnAnimalAdopted += ShowAnimalCard;
        adoptButton.onClick.AddListener(CloseCard);
    }

    void OnDestroy()
    {
        AdoptionPedestal.OnAnimalAdopted -= ShowAnimalCard;
    }

    void ShowAnimalCard(AnimalData data)
    {
        infoCardPanel.SetActive(true);
        speciesText.text = data.speciesName.ToUpper();
        rarityText.text = "Rareza: " + data.rarity.ToString();
        scaleText.text = "Tamaño: " + data.GetCurrentScaleMultiplier().ToString("F2") + "x";
        
        // Show cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void CloseCard()
    {
        infoCardPanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
