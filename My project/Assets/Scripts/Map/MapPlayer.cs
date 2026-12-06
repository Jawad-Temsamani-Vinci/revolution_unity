using UnityEngine;
using UnityEngine.InputSystem;

// Le joueur sur la carte (vue du dessus) : il se déplace dans les 4 directions.
// Contrôles : ZQSD ou flèches, ou le stick gauche d'une manette.
// Il a le tag "Player" pour que les boules de niveau (LevelNode) le détectent.
public class MapPlayer : MonoBehaviour
{
    public static Vector3? savedReturnPosition;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetReturnPosition()
    {
        savedReturnPosition = null;
    }

    [SerializeField] float moveSpeed = 5f;
    [SerializeField] SpriteRenderer spriteRenderer;

    Rigidbody2D body;
    Vector2 direction;

    void Awake()
    {
        if (savedReturnPosition.HasValue)
        {
            transform.position = savedReturnPosition.Value;
        }
    }

    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    void Update()
    {
        direction = Vector2.zero;

        // Touches physiques : W = Z et A = Q sur un clavier AZERTY
        Keyboard clavier = Keyboard.current;
        if (clavier.wKey.isPressed || clavier.upArrowKey.isPressed)    direction.y += 1;
        if (clavier.sKey.isPressed || clavier.downArrowKey.isPressed)  direction.y -= 1;
        if (clavier.aKey.isPressed || clavier.leftArrowKey.isPressed)  direction.x -= 1;
        if (clavier.dKey.isPressed || clavier.rightArrowKey.isPressed) direction.x += 1;

        // Manette : seulement si le clavier ne fait rien
        if (Gamepad.current != null && direction == Vector2.zero)
        {
            direction = Gamepad.current.leftStick.ReadValue();
        }

        // Pas plus rapide en diagonale
        direction = Vector2.ClampMagnitude(direction, 1);

        // Le sprite se retourne quand on va à gauche
        if (direction.x > 0) spriteRenderer.flipX = false;
        if (direction.x < 0) spriteRenderer.flipX = true;
    }

    // Les déplacements avec la physique se font dans FixedUpdate
    void FixedUpdate()
    {
        body.linearVelocity = direction * moveSpeed;
    }
}
