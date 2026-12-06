using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Joueur de la carte du monde (vue du dessus) : se déplace dans les 4 directions.
/// Contrôles : ZQSD / WASD / flèches, ou stick gauche d'une manette.
/// Le joueur a le tag "Player" pour que les boules de niveau (LevelNode) le détectent.
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class MapPlayer : MonoBehaviour
{
    [SerializeField] float moveSpeed = 5f;

    [Tooltip("Optionnel : le sprite se retourne quand on va à gauche.")]
    [SerializeField] SpriteRenderer spriteRenderer;

    Rigidbody2D body;
    Vector2 input;

    /// <summary>Permet aux autres scripts de bloquer le joueur (ex : pendant un menu).</summary>
    public bool CanMove { get; set; } = true;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        body.gravityScale = 0f;
        body.freezeRotation = true;
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    void Update()
    {
        input = CanMove ? ReadInput() : Vector2.zero;

        if (spriteRenderer != null && Mathf.Abs(input.x) > 0.01f)
            spriteRenderer.flipX = input.x < 0f;
    }

    void FixedUpdate()
    {
        body.linearVelocity = input * moveSpeed;
    }

    static Vector2 ReadInput()
    {
        Vector2 dir = Vector2.zero;

        var kb = Keyboard.current;
        if (kb != null)
        {
            // Les touches physiques : W = Z et A = Q sur un clavier AZERTY.
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) dir.y += 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) dir.y -= 1f;
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) dir.x -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) dir.x += 1f;
        }

        var pad = Gamepad.current;
        if (pad != null && dir == Vector2.zero)
            dir = pad.leftStick.ReadValue();

        return Vector2.ClampMagnitude(dir, 1f); // pas plus rapide en diagonale
    }
}
