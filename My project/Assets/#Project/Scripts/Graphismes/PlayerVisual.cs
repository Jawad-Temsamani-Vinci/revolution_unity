using UnityEngine;

// Les 4 résultats possibles d'un coup
public enum Resultat { Perfect, Super, Good, Failed }

// Le personnage a 5 expressions déjà prêtes dans la scène (visage + mains + texte).
// Ce script en affiche UNE seule à la fois.
public class PlayerVisual : MonoBehaviour
{
    public GameObject neutre;
    public GameObject perfect;
    public GameObject super;
    public GameObject good;
    public GameObject failed;

    // A appeler quand le joueur frappe : ShowResult(Resultat.Perfect)
    public void ShowResult(Resultat r)
    {
        ToutCacher();
        if (r == Resultat.Perfect) perfect.SetActive(true);
        if (r == Resultat.Super)   super.SetActive(true);
        if (r == Resultat.Good)    good.SetActive(true);
        if (r == Resultat.Failed)  failed.SetActive(true);

        CancelInvoke();                    // on annule l'ancien retour au neutre
        Invoke("RevenirAuNeutre", 1f);     // retour au neutre dans 1 seconde
    }

    void RevenirAuNeutre()
    {
        ToutCacher();
        neutre.SetActive(true);
    }

    void ToutCacher()
    {
        neutre.SetActive(false);
        perfect.SetActive(false);
        super.SetActive(false);
        good.SetActive(false);
        failed.SetActive(false);
    }
}
