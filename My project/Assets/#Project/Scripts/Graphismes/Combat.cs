using UnityEngine;
using UnityEngine.SceneManagement;

// Le combat d'un niveau : relie le cadran aux graphismes.
//   flèche réussie   -> feedback visuel seulement
//   3 flèches réussies -> le boss perd des PV (+ bonus si Perfect au 1er tour)
//   séquence ratée   -> le joueur perd 1 vie
//   boss à 0         -> niveau gagné, retour à la carte
//   joueur à 0       -> niveau perdu, retour à la carte
public class Combat : MonoBehaviour
{
    public static int niveau = 1;     // le niveau choisi sur la carte

    public DialMechanic cadran;
    public PlayerVisual joueur;
    public BossVisual boss;
    public HealthBar vieBoss;
    public HealthBar vieJoueur;

    [Header("Durée et équilibrage du combat")]
    [SerializeField] int viesJoueurMax = 5;
    [SerializeField] int pvBossBase = 12;         // PV fixes + pvBossParNiveau * niveau
    [SerializeField] int pvBossParNiveau = 6;     // ex: niv.1=18, niv.2=24, niv.3=30
    [SerializeField] int degatsSequence = 3;      // dégâts infligés quand les 3 flèches sont réussies
    [SerializeField] int bonusDegatsPerfect = 1;  // dégâts bonus si les 3 flèches sont faites au 1er tour

    [Header("Audio du combat")]
    [SerializeField] AudioClip musiqueCombat;     // jouée en boucle pendant le combat
    [SerializeField, Range(0f, 1f)] float volumeCombat = 0.2f;
    [SerializeField] AudioClip musiqueVictoire;   // jouée quand le boss est vaincu
    [SerializeField] AudioClip musiqueDefaite;    // optionnelle : jouée si le joueur perd
    [SerializeField, Range(0f, 1f)] float volumeFin = 1f;
    [SerializeField] float delaiRetourCarte = 3f; // temps avant de revenir sur la carte
    [SerializeField] bool attendreFinMusique = false;

    AudioSource audioSource;
    AudioSource combatAudioSource;
    int viesJoueur;
    int pvBossMax;
    int pvBoss;

    void Start()
    {
        viesJoueur = viesJoueurMax;
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }

        if (musiqueCombat != null)
        {
            combatAudioSource = gameObject.AddComponent<AudioSource>();
            combatAudioSource.clip = musiqueCombat;
            combatAudioSource.loop = true;
            combatAudioSource.volume = volumeCombat;
            combatAudioSource.Play();
        }

        pvBossMax = pvBossBase + pvBossParNiveau * niveau;
        pvBoss = pvBossMax;

        // Le cadran nous prévient quand il se passe quelque chose
        cadran.OnStepAdvanced += FlecheReussie;
        cadran.OnDialCompleted += SequenceTerminee;
    }

    // Une flèche intermédiaire de la séquence est réussie (pas encore de dégâts au boss)
    void FlecheReussie()
    {
        joueur.ShowResult(Resultat.Super);
    }

    // La séquence est finie : réussie en entier, ou ratée
    void SequenceTerminee(bool reussie)
    {
        if (reussie)
        {
            if (cadran.AllFirstTry)
            {
                joueur.ShowResult(Resultat.Perfect);
                FrapperBoss(degatsSequence + bonusDegatsPerfect);
            }
            else
            {
                joueur.ShowResult(Resultat.Good);
                FrapperBoss(degatsSequence);
            }
        }
        else
        {
            joueur.ShowResult(Resultat.Failed);
            viesJoueur -= 1;
            vieJoueur.SetHealth(viesJoueur, viesJoueurMax);
            if (viesJoueur <= 0) FinDuNiveau(false);
        }
    }

    void FrapperBoss(int degats = 1)
    {
        pvBoss = Mathf.Max(0, pvBoss - degats);
        vieBoss.SetHealth(pvBoss, pvBossMax);
        boss.TakeHit();

        if (pvBoss <= 0)
        {
            GameProgress.CompleteLevel(niveau);   // débloque le niveau suivant
            FinDuNiveau(true);
        }
    }

    void FinDuNiveau(bool victoire)
    {
        cadran.gameObject.SetActive(false);   // on arrête le cadran

        if (combatAudioSource != null)
        {
            combatAudioSource.Stop();
        }

        AudioClip clip = victoire ? musiqueVictoire : musiqueDefaite;
        float delai = delaiRetourCarte;

        if (clip != null)
        {
            audioSource.PlayOneShot(clip, volumeFin);
            if (attendreFinMusique)
            {
                delai = Mathf.Max(delai, clip.length);
            }
        }

        Invoke("RetourCarte", delai);         // retour à la carte après le délai
    }

    void RetourCarte()
    {
        SceneManager.LoadScene("Map");
    }
}
