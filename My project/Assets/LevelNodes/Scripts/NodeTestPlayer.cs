using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class NodeTestPlayer : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    private Rigidbody2D body;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        float horizontal = GetAxis(keyboard.dKey.isPressed, keyboard.rightArrowKey.isPressed,
            keyboard.aKey.isPressed, keyboard.qKey.isPressed, keyboard.leftArrowKey.isPressed);
        float vertical = GetAxis(keyboard.wKey.isPressed, keyboard.upArrowKey.isPressed,
            keyboard.sKey.isPressed, false, keyboard.downArrowKey.isPressed);

        Vector2 movement = new Vector2(horizontal, vertical).normalized;
        body.MovePosition(body.position + movement * moveSpeed * Time.fixedDeltaTime);
    }

    private static float GetAxis(bool positiveKey, bool positiveArrow, bool negativeKey,
        bool alternateNegativeKey, bool negativeArrow)
    {
        bool positive = positiveKey || positiveArrow;
        bool negative = negativeKey || alternateNegativeKey || negativeArrow;
        return (positive ? 1f : 0f) - (negative ? 1f : 0f);
    }
}
