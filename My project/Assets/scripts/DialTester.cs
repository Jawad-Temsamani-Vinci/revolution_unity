using System.Collections;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class DialTester : MonoBehaviour
{
    [SerializeField] private DialMechanic mechanic;
    [SerializeField] private bool startOnPlay = true;
    [SerializeField] private bool repeatInfinitely = true;
    [SerializeField] private float delayBetweenQTEs = 0f;

    private Coroutine nextDialCoroutine;

    private static readonly KeyCode[] ArrowKeys =
    {
        KeyCode.UpArrow,
        KeyCode.DownArrow,
        KeyCode.LeftArrow,
        KeyCode.RightArrow
    };

    private void Awake()
    {
        if (mechanic == null)
        {
            mechanic = GetComponent<DialMechanic>();
        }
    }

    private void OnEnable()
    {
        if (mechanic != null)
        {
            mechanic.OnDialCompleted += HandleDialCompleted;
        }
    }

    private void OnDisable()
    {
        if (mechanic != null)
        {
            mechanic.OnDialCompleted -= HandleDialCompleted;
        }

        if (nextDialCoroutine != null)
        {
            StopCoroutine(nextDialCoroutine);
            nextDialCoroutine = null;
        }
    }

    private IEnumerator Start()
    {
        if (!startOnPlay) yield break;

        // Attend une frame pour laisser DialView.Start() initialiser et cacher le panneau.
        yield return null;
        TriggerRandomDial();
    }

    private void Update()
    {
        if (mechanic == null || mechanic.IsActive) return;

        if (WasSpacePressedThisFrame())
        {
            TriggerRandomDial();
        }
    }

    public void TriggerRandomDial()
    {
        if (mechanic == null) return;
        KeyCode randomArrow = ArrowKeys[Random.Range(0, ArrowKeys.Length)];
        mechanic.StartDial(randomArrow);
    }

    private void HandleDialCompleted(bool success)
    {
        Debug.Log(success ? "QTE Réussi !" : "QTE Raté !");

        if (repeatInfinitely && gameObject.activeInHierarchy)
        {
            if (nextDialCoroutine != null)
            {
                StopCoroutine(nextDialCoroutine);
                nextDialCoroutine = null;
            }

            if (delayBetweenQTEs <= 0f)
            {
                TriggerRandomDial();
            }
            else
            {
                nextDialCoroutine = StartCoroutine(TriggerNextAfterDelay());
            }
        }
    }

    private IEnumerator TriggerNextAfterDelay()
    {
        yield return new WaitForSeconds(delayBetweenQTEs);
        nextDialCoroutine = null;
        if (mechanic != null && !mechanic.IsActive)
        {
            TriggerRandomDial();
        }
    }

    private static bool WasSpacePressedThisFrame()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Space);
#endif
    }
}
