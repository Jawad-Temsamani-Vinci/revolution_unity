using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialView : MonoBehaviour
{
    [SerializeField] private DialMechanic mechanic; // Référence vers votre script
    [SerializeField] private GameObject visualRoot;
    [SerializeField] private RectTransform needlePivot;
    [SerializeField] private Image successZoneImage;
    [SerializeField] private RectTransform successZoneVisual;
    [SerializeField] private TextMeshProUGUI keyText;
    [SerializeField] private bool hideOnComplete = false;

    [Header("Pancarte (séquence d'inputs)")]
    [SerializeField] private Image[] inputSlots;
    [SerializeField] private Sprite arrowSprite;
    [SerializeField] private Sprite validatedSprite;
    [SerializeField] private float activeSlotScale = 1.15f;

    private void Start()
    {
        mechanic.OnDialStarted += RefreshDial;
        mechanic.OnStepAdvanced += RefreshDial;
        mechanic.OnDialCompleted += HandleDialCompleted;
        visualRoot.SetActive(false);
    }

    private void OnDestroy()
    {
        // Toujours se désabonner des événements pour éviter les fuites de mémoire
        if (mechanic != null)
        {
            mechanic.OnDialStarted -= RefreshDial;
            mechanic.OnStepAdvanced -= RefreshDial;
            mechanic.OnDialCompleted -= HandleDialCompleted;
        }
    }

    private void RefreshDial()
    {
        if (keyText != null)
        {
            keyText.text = GetArrowSymbol(mechanic.RequiredKey);
        }

        successZoneImage.fillAmount = mechanic.ZoneSizeNormalized;
        successZoneImage.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -mechanic.TargetStartAngle);

        // Si successZoneImage sert de Mask, on contre-pivote le visuel enfant pour qu'il reste calé sur le contour
        RectTransform visual = successZoneVisual != null
            ? successZoneVisual
            : (successZoneImage.GetComponent<Mask>() != null && successZoneImage.transform.childCount > 0
                ? successZoneImage.transform.GetChild(0) as RectTransform
                : null);

        if (visual != null)
        {
            visual.localRotation = Quaternion.Euler(0f, 0f, mechanic.TargetStartAngle);
        }

        RefreshInputSlots();

        needlePivot.localRotation = Quaternion.Euler(0f, 0f, -mechanic.CurrentAngle);
        visualRoot.SetActive(true);
    }

    private void RefreshInputSlots()
    {
        if (inputSlots == null || inputSlots.Length == 0) return;

        for (int i = 0; i < inputSlots.Length; i++)
        {
            Image slot = inputSlots[i];
            if (slot == null) continue;

            if (i >= mechanic.SequenceCount)
            {
                slot.gameObject.SetActive(false);
                continue;
            }

            slot.gameObject.SetActive(true);
            slot.preserveAspect = true;

            bool isValidated = i < mechanic.CurrentStepIndex || (!mechanic.IsActive && mechanic.LastSequenceSucceeded);
            if (isValidated && validatedSprite != null)
            {
                slot.sprite = validatedSprite;
                slot.rectTransform.localRotation = Quaternion.identity;
                slot.rectTransform.localScale = Vector3.one;
            }
            else if (arrowSprite != null)
            {
                slot.sprite = arrowSprite;
                slot.rectTransform.localRotation = Quaternion.Euler(0f, 0f, GetArrowRotationZ(mechanic.GetSequenceKey(i)));
                bool isCurrent = mechanic.IsActive && i == mechanic.CurrentStepIndex;
                slot.rectTransform.localScale = isCurrent ? Vector3.one * activeSlotScale : Vector3.one;
            }
        }
    }

    private void Update()
    {
        if (!mechanic.IsActive) return;
        needlePivot.localRotation = Quaternion.Euler(0f, 0f, -mechanic.CurrentAngle);
    }

    private void HandleDialCompleted(bool success)
    {
        RefreshInputSlots();

        if (hideOnComplete)
        {
            visualRoot.SetActive(false);
        }
    }

    private static float GetArrowRotationZ(KeyCode key)
    {
        switch (key)
        {
            case KeyCode.UpArrow: return 0f;
            case KeyCode.RightArrow: return -90f;
            case KeyCode.DownArrow: return 180f;
            case KeyCode.LeftArrow: return 90f;
            default: return 0f;
        }
    }

    private string GetArrowSymbol(KeyCode key)
    {
        switch (key)
        {
            case KeyCode.UpArrow: return "↑";
            case KeyCode.DownArrow: return "↓";
            case KeyCode.LeftArrow: return "←";
            case KeyCode.RightArrow: return "→";
            default: return key.ToString();
        }
    }
}
