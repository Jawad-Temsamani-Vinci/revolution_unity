using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Une boule de niveau sur la carte. Quand le joueur est dessus et que le niveau
// est débloqué, on entre avec E, Entrée ou un clic sur la boule.
public class LevelNode : MonoBehaviour
{
    [SerializeField] int levelNumber;
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] TextMesh promptText;        // "Enter" ou "Verrouillé"
    [SerializeField] TextMesh levelNumberText;   // le numéro sur la boule

    bool joueurDessus = false;
    Transform joueurTransform;
    Vector3 tailleDepart;

    void Start()
    {
        tailleDepart = transform.localScale;
        RefreshVisuals();
    }

    void Update()
    {
        bool peutEntrer = joueurDessus && GameProgress.IsUnlocked(levelNumber);

        // La boule grossit un peu quand on peut entrer
        Vector3 tailleVoulue = peutEntrer ? tailleDepart * 1.08f : tailleDepart;
        transform.localScale = Vector3.Lerp(transform.localScale, tailleVoulue, 8 * Time.deltaTime);

        if (peutEntrer && (ToucheEntrer() || ClicSurLaBoule()))
        {
            MapPlayer.savedReturnPosition = joueurTransform != null
                ? joueurTransform.position
                : transform.position;
            Combat.niveau = levelNumber;          // le combat saura quel niveau jouer
            SceneManager.LoadScene("interface");  // la scène de combat
        }
    }

    // Le joueur (tag "Player") arrive sur la boule
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            joueurDessus = true;
            joueurTransform = other.transform;
            RefreshVisuals();
        }
    }

    // Le joueur quitte la boule
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            joueurDessus = false;
            RefreshVisuals();
        }
    }

    bool ToucheEntrer()
    {
        Keyboard clavier = Keyboard.current;
        return clavier.eKey.wasPressedThisFrame
            || clavier.enterKey.wasPressedThisFrame
            || clavier.numpadEnterKey.wasPressedThisFrame;
    }

    bool ClicSurLaBoule()
    {
        if (!Mouse.current.leftButton.wasPressedThisFrame) return false;

        // On transforme la position de la souris (écran) en position dans le monde
        Vector2 souris = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        return GetComponent<CircleCollider2D>().OverlapPoint(souris);
    }

    // Couleur de la boule + textes
    public void RefreshVisuals()
    {
        levelNumberText.text = levelNumber.ToString();

        if (GameProgress.IsCompleted(levelNumber))     spriteRenderer.color = Color.green;                 // terminé
        else if (GameProgress.IsUnlocked(levelNumber)) spriteRenderer.color = new Color(1f, 0.65f, 0.1f);  // orange : jouable
        else                                           spriteRenderer.color = Color.gray;                  // verrouillé

        promptText.gameObject.SetActive(joueurDessus);
        promptText.text = GameProgress.IsUnlocked(levelNumber) ? "Enter" : "Verrouillé";
    }
}
