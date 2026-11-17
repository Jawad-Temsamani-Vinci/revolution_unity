using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialView : MonoBehaviour
{
    [SerializeField] private DialMechanic mechanic; // Référence vers votre script
    [SerializeField] private GameObject visualRoot;
    [SerializeField] private RectTransform needlePivot;
    [SerializeField] private Image successZoneImage;
    [SerializeField] private TextMeshProUGUI keyText;

    private void Start()
    {
        mechanic.OnDialStarted += ShowDial;
        mechanic.OnDialCompleted += HideDial;
        visualRoot.SetActive(false);
    }

    private void OnDestroy()
    {
        mechanic.OnDialStarted -= ShowDial;
        mechanic.OnDialCompleted -= HideDial;
    }

    private void ShowDial()
    {
        keyText.text = mechanic.RequiredKey.ToString();
        successZoneImage.fillAmount = mechanic.ZoneSizeNormalized;
        successZoneImage.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -mechanic.TargetStartAngle);
        visualRoot.SetActive(true);
    }

    private void Update()
    {
        if (!mechanic.IsActive) return;
        needlePivot.localRotation = Quaternion.Euler(0f, 0f, -mechanic.CurrentAngle);
    }

    private void HideDial(bool success)
    {
        // Ici il pourra jouer une animation verte/rouge avant de cacher le panneau
        visualRoot.SetActive(false);
    }
}