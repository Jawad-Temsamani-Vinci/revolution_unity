using UnityEngine;
using UnityEngine.UI;

// Barre de vie : un fond ROUGE + une image VERTE par-dessus.
// On change juste "fillAmount" de l'image verte (0 = vide, 1 = pleine).
public class HealthBar : MonoBehaviour
{
    public Image remplissage;   // l'image verte (Image Type = Filled, Horizontal)

    // Exemple : SetHealth(70, 100) -> la barre est remplie à 70 %
    public void SetHealth(float vie, float vieMax)
    {
        remplissage.fillAmount = vie / vieMax;
    }
}
