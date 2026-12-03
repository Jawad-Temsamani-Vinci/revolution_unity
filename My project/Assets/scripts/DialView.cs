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

    private void Start()
    {
        mechanic.OnDialStarted += ShowDial;
        mechanic.OnDialCompleted += HideDial;
        visualRoot.SetActive(false);
    }

    private void OnDestroy()
    {
        // Toujours se désabonner des événements pour éviter les fuites de mémoire
        if (mechanic != null)
        {
            mechanic.OnDialStarted -= ShowDial;
            mechanic.OnDialCompleted -= HideDial;
        }
    }

    private void ShowDial()
    {
        // On utilise la nouvelle méthode pour afficher la flèche
        keyText.text = GetArrowSymbol(mechanic.RequiredKey);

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

        needlePivot.localRotation = Quaternion.Euler(0f, 0f, -mechanic.CurrentAngle);
        visualRoot.SetActive(true);
    }

    private void Update()
    {
        if (!mechanic.IsActive) return;
        needlePivot.localRotation = Quaternion.Euler(0f, 0f, -mechanic.CurrentAngle);
    }

    private void HideDial(bool success)
    {
        if (hideOnComplete)
        {
            visualRoot.SetActive(false);
        }
    }

    // La méthode est bien placée à l'intérieur de la classe DialView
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
