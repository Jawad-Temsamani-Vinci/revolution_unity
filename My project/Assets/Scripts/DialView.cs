using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// L'affichage du cadran : il lit les valeurs de DialMechanic et les montre à l'écran.
public class DialView : MonoBehaviour
{
    [SerializeField] DialMechanic mechanic;
    [SerializeField] GameObject visualRoot;            // tout le cadran
    [SerializeField] RectTransform needlePivot;        // l'aiguille
    [SerializeField] Image successZoneImage;           // le masque qui découpe la zone rouge
    [SerializeField] RectTransform successZoneVisual;  // l'image rouge dans le masque

    [Header("Pancarte (les flèches de la séquence)")]
    [SerializeField] Image[] inputSlots;
    [SerializeField] Sprite arrowSprite;
    [SerializeField] Sprite validatedSprite;
    [SerializeField] float activeSlotScale = 1.15f;

    [Header("Timer de l'input")]
    [SerializeField] TMP_Text timerText;               // optionnel : ex. "2.4s"
    [SerializeField] Image timerBarFill;               // optionnel : barre Filled (0..1)

    void Start()
    {
        // On s'abonne aux événements du cadran
        mechanic.OnDialStarted += Refresh;
        mechanic.OnStepAdvanced += Refresh;
        mechanic.OnDialCompleted += SequenceFinie;
        visualRoot.SetActive(false);   // caché tant qu'aucune séquence n'a commencé
    }

    void Update()
    {
        // L'aiguille suit l'angle calculé par DialMechanic
        needlePivot.localEulerAngles = new Vector3(0, 0, -mechanic.CurrentAngle);
        UpdateTimerUI();
    }

    void UpdateTimerUI()
    {
        if (timerText != null)
        {
            timerText.text = mechanic.IsActive ? $"{mechanic.RemainingTime:0.0}s" : "0.0s";
        }

        if (timerBarFill != null)
        {
            timerBarFill.fillAmount = mechanic.TimerNormalized;
        }
    }

    void SequenceFinie(bool reussie)
    {
        RefreshSlots();
    }

    void Refresh()
    {
        visualRoot.SetActive(true);

        // La zone rouge : on règle sa taille et on la tourne au bon endroit
        successZoneImage.fillAmount = mechanic.ZoneSize;
        successZoneImage.rectTransform.localEulerAngles = new Vector3(0, 0, -mechanic.TargetStartAngle);
        // l'image dans le masque tourne dans l'autre sens pour rester droite
        successZoneVisual.localEulerAngles = new Vector3(0, 0, mechanic.TargetStartAngle);

        RefreshSlots();
    }

    // Met à jour les flèches de la pancarte
    void RefreshSlots()
    {
        for (int i = 0; i < inputSlots.Length; i++)
        {
            Image slot = inputSlots[i];
            slot.preserveAspect = true;

            bool utilise = i < mechanic.Sequence.Count;
            slot.gameObject.SetActive(utilise);
            if (!utilise) continue;

            bool validee = i < mechanic.CurrentStep || mechanic.Succeeded;
            bool enCours = mechanic.IsActive && i == mechanic.CurrentStep;

            if (validee)
            {
                slot.sprite = validatedSprite;
                slot.rectTransform.localEulerAngles = Vector3.zero;
                slot.rectTransform.localScale = Vector3.one;
            }
            else
            {
                slot.sprite = arrowSprite;
                slot.rectTransform.localEulerAngles = new Vector3(0, 0, AngleDeLaFleche(mechanic.Sequence[i]));
                slot.rectTransform.localScale = enCours ? Vector3.one * activeSlotScale : Vector3.one;
            }
        }
    }

    // L'image de la flèche pointe vers le haut : on la tourne selon la touche
    float AngleDeLaFleche(Key touche)
    {
        if (touche == Key.RightArrow) return -90;
        if (touche == Key.DownArrow) return 180;
        if (touche == Key.LeftArrow) return 90;
        return 0;
    }
}
