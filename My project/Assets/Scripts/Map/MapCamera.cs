using UnityEngine;

// La caméra de la carte : elle suit le joueur en douceur, sans montrer l'extérieur de la carte.
public class MapCamera : MonoBehaviour
{
    [SerializeField] Transform target;       // le joueur
    [SerializeField] float smoothness = 6f;  // plus c'est grand, plus la caméra suit vite

    [Header("Limites de la carte (coin bas-gauche / haut-droit)")]
    [SerializeField] Vector2 minBounds = new Vector2(-20f, -12f);
    [SerializeField] Vector2 maxBounds = new Vector2(20f, 12f);

    void Start()
    {
        transform.position = PositionVoulue();   // au départ, directement sur le joueur
    }

    void LateUpdate()
    {
        // La caméra se rapproche un peu de la position voulue à chaque image
        transform.position = Vector3.Lerp(transform.position, PositionVoulue(), smoothness * Time.deltaTime);
    }

    // La position du joueur, limitée pour que la caméra reste dans la carte
    Vector3 PositionVoulue()
    {
        Camera cam = GetComponent<Camera>();
        float demiHauteur = cam.orthographicSize;        // moitié de la hauteur visible
        float demiLargeur = demiHauteur * cam.aspect;    // moitié de la largeur visible

        float x = Mathf.Clamp(target.position.x, minBounds.x + demiLargeur, maxBounds.x - demiLargeur);
        float y = Mathf.Clamp(target.position.y, minBounds.y + demiHauteur, maxBounds.y - demiHauteur);
        return new Vector3(x, y, transform.position.z);
    }
}
