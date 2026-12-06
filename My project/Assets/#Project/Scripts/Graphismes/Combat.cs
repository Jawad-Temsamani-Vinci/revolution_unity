using UnityEngine;
using UnityEngine.SceneManagement;

// Le combat d'un niveau : relie le cadran aux graphismes.
//   flèche réussie  -> le boss perd 1 point de vie
//   séquence ratée  -> le joueur perd 1 vie
//   boss à 0        -> niveau gagné, retour à la carte
//   joueur à 0      -> niveau perdu, retour à la carte
public class Combat : MonoBehaviour
{
    public static int niveau = 1;     // le niveau choisi sur la carte

    public DialMechanic cadran;
    public PlayerVisual joueur;
    public BossVisual boss;
    public HealthBar vieBoss;
    public HealthBar vieJoueur;

    int viesJoueur = 5;
    int pvBossMax;
    int pvBoss;

    void Start()
    {
        pvBossMax = 6 + 3 * niveau;   // niveau 1 = 9, niveau 2 = 12, niveau 3 = 15
        pvBoss = pvBossMax;

        // Le cadran nous prévient quand il se passe quelque chose
        cadran.OnStepAdvanced += FlecheReussie;
        cadran.OnDialCompleted += SequenceTerminee;
    }

    // Une flèche de la séquence est réussie
    void FlecheReussie()
    {
        joueur.ShowResult(Resultat.Super);
        FrapperBoss();
    }

    // La séquence est finie : réussie en entier, ou ratée
    void SequenceTerminee(bool reussie)
    {
        if (reussie)
        {
            joueur.ShowResult(Resultat.Perfect);
            FrapperBoss();
        }
        else
        {
            joueur.ShowResult(Resultat.Failed);
            viesJoueur -= 1;
            vieJoueur.SetHealth(viesJoueur, 5);
            if (viesJoueur <= 0) FinDuNiveau();
        }
    }

    void FrapperBoss()
    {
        pvBoss -= 1;
        vieBoss.SetHealth(pvBoss, pvBossMax);
        boss.TakeHit();

        if (pvBoss <= 0)
        {
            GameProgress.CompleteLevel(niveau);   // débloque le niveau suivant
            FinDuNiveau();
        }
    }

    void FinDuNiveau()
    {
        cadran.gameObject.SetActive(false);   // on arrête le cadran
        Invoke("RetourCarte", 1.5f);          // retour à la carte dans 1,5 seconde
    }

    void RetourCarte()
    {
        SceneManager.LoadScene("Map");
    }
}
