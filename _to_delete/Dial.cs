using UnityEngine;

// Le cadran au milieu : l'aiguille tourne et la flèche montre la touche à frapper.
public class Dial : MonoBehaviour
{
    public RectTransform aiguille;
    public RectTransform fleche;      // l'image pointe vers la droite au départ
    public float vitesse = 180f;      // degrés par seconde

    void Update()
    {
        // On tourne l'aiguille un peu à chaque image (négatif = sens des aiguilles d'une montre)
        aiguille.Rotate(0, 0, -vitesse * Time.deltaTime);
    }

    // Change la touche affichée : "droite", "haut", "gauche" ou "bas"
    public void SetTouche(string direction)
    {
        float angle = 0;
        if (direction == "haut")   angle = 90;
        if (direction == "gauche") angle = 180;
        if (direction == "bas")    angle = 270;
        fleche.localEulerAngles = new Vector3(0, 0, angle);
    }
}
