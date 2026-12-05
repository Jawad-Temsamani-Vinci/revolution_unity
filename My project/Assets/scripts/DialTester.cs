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
    [SerializeField] private int sequenceLength = 3;
    [SerializeField] private float delayBetweenSequences = 0.6f;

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
        TriggerRandomSequence();
    }

    private void Update()
    {
        if (mechanic == null || mechanic.IsActive) return;

        if (WasSpacePressedThisFrame())
        {
            TriggerRandomSequence();
        }
    }

    public void TriggerRandomSequence()
    {
        if (mechanic == null) return;

        int count = Mathf.Max(1, sequenceLength);
        KeyCode[] sequence = new KeyCode[count];
        for (int i = 0; i < count; i++)
        {
            sequence[i] = ArrowKeys[Random.Range(0, ArrowKeys.Length)];
        }

        mechanic.StartSequence(sequence);
    }

    private void HandleDialCompleted(bool success)
    {
        Debug.Log(success ? "Séquence de 3 QTE réussie !" : "QTE Raté !");

        if (repeatInfinitely && gameObject.activeInHierarchy)
        {
            if (nextDialCoroutine != null)
            {
                StopCoroutine(nextDialCoroutine);
                nextDialCoroutine = null;
            }

            if (delayBetweenSequences <= 0f)
            {
                TriggerRandomSequence();
            }
            else
            {
                nextDialCoroutine = StartCoroutine(TriggerNextAfterDelay());
            }
        }
    }

    private IEnumerator TriggerNextAfterDelay()
    {
        yield return new WaitForSeconds(delayBetweenSequences);
        nextDialCoroutine = null;
        if (mechanic != null && !mechanic.IsActive)
        {
            TriggerRandomSequence();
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
