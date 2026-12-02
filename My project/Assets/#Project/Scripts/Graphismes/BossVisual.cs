using UnityEngine;

// Le boss a 2 visages dans la scène : normal (en colère) et touché (il a mal).
// Quand il prend un coup, on montre le visage "touché" pendant 0.3 seconde.
public class BossVisual : MonoBehaviour
{
    public GameObject visageNormal;
    public GameObject visageTouche;

    // A appeler quand le boss est touché
    public void TakeHit()
    {
        visageNormal.SetActive(false);
        visageTouche.SetActive(true);

        CancelInvoke();
        Invoke("RevenirNormal", 0.3f);
    }

    void RevenirNormal()
    {
        visageNormal.SetActive(true);
        visageTouche.SetActive(false);
    }
}
