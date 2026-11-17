using UnityEngine;

/// <summary>
/// Caméra de la carte : suit le joueur en douceur sans montrer l'extérieur de la map.
/// À mettre sur la Main Camera (orthographique).
/// </summary>
[RequireComponent(typeof(Camera))]
public class MapCamera : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] float smoothness = 6f;

    [Header("Limites de la map (coin bas-gauche / haut-droit)")]
    [SerializeField] Vector2 minBounds = new Vector2(-20f, -12f);
    [SerializeField] Vector2 maxBounds = new Vector2(20f, 12f);

    Camera cam;

    void Awake() => cam = GetComponent<Camera>();

    void Start()
    {
        if (target != null) transform.position = Clamp(target.position);
    }

    void LateUpdate()
    {
        if (target == null) return;
        Vector3 wanted = Clamp(target.position);
        transform.position = Vector3.Lerp(transform.position, wanted, 1f - Mathf.Exp(-smoothness * Time.deltaTime));
    }

    Vector3 Clamp(Vector3 p)
    {
        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;

        float x = ClampAxis(p.x, minBounds.x + halfW, maxBounds.x - halfW);
        float y = ClampAxis(p.y, minBounds.y + halfH, maxBounds.y - halfH);
        return new Vector3(x, y, transform.position.z);
    }

    // Si la map est plus petite que l'écran sur un axe, on centre.
    static float ClampAxis(float v, float min, float max) => min > max ? (min + max) / 2f : Mathf.Clamp(v, min, max);

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 center = (minBounds + maxBounds) / 2f;
        Gizmos.DrawWireCube(center, maxBounds - minBounds);
    }
}
