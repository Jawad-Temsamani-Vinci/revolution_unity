using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CircleCollider2D))]
public class LevelNode : MonoBehaviour
{
    [SerializeField, Range(1, GameProgress.LevelCount)] private int levelNumber;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private TextMesh promptText;
    [SerializeField] private TextMesh levelNumberText;

    private static readonly Color LockedColor = Color.gray;
    private static readonly Color UnlockedColor = new Color(1f, 0.65f, 0.1f);
    private static readonly Color CompletedColor = Color.green;
    private const float ActiveScaleMultiplier = 1.08f;
    private const float ScaleAnimationSpeed = 8f;

    private readonly HashSet<Collider2D> playerColliders = new HashSet<Collider2D>();
    private CircleCollider2D circleCollider;
    private Vector3 initialScale;

    private bool IsPlayerInside => playerColliders.Count > 0;
    private bool IsLevelUnlocked => GameProgress.IsUnlocked(levelNumber);

    private void Awake()
    {
        if (!TryGetComponent(out circleCollider))
        {
            Debug.LogError("LevelNode requires a CircleCollider2D component.", this);
            enabled = false;
            return;
        }

        circleCollider.isTrigger = true;
        initialScale = transform.localScale;
        RefreshVisuals();
    }

    private void Update()
    {
        bool canEnter = IsPlayerInside && IsLevelUnlocked;
        Vector3 targetScale = canEnter ? initialScale * ActiveScaleMultiplier : initialScale;
        float interpolation = 1f - Mathf.Exp(-ScaleAnimationSpeed * Time.deltaTime);
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, interpolation);

        UpdateVisuals();
        UpdatePrompt();

        if (!canEnter)
        {
            return;
        }

        if (WasLaunchKeyPressed() || WasNodeClicked())
        {
            LoadLevel();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerColliders.Add(other);
            UpdatePrompt();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerColliders.Remove(other);
            UpdatePrompt();
        }
    }

    private void OnDisable()
    {
        playerColliders.Clear();
        UpdatePrompt();
    }

    private bool WasLaunchKeyPressed()
    {
        Keyboard keyboard = Keyboard.current;
        return keyboard != null &&
            (keyboard.eKey.wasPressedThisFrame ||
             keyboard.enterKey.wasPressedThisFrame ||
             keyboard.numpadEnterKey.wasPressedThisFrame);
    }

    private bool WasNodeClicked()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null || !mouse.leftButton.wasPressedThisFrame)
        {
            return false;
        }

        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogWarning("Cannot detect a LevelNode click because there is no MainCamera.", this);
            return false;
        }

        Vector3 mouseScreenPosition = mouse.position.ReadValue();
        mouseScreenPosition.z = Mathf.Abs(mainCamera.transform.position.z - transform.position.z);
        Vector3 mouseWorldPosition = mainCamera.ScreenToWorldPoint(mouseScreenPosition);
        return circleCollider.OverlapPoint(mouseWorldPosition);
    }

    private void LoadLevel()
    {
        Combat.niveau = levelNumber;          // le combat saura quel niveau jouer
        string sceneName = "interface";       // la scène de combat
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"The scene '{sceneName}' is not available to load.", this);
            return;
        }

        SceneManager.LoadScene(sceneName);
    }

    private void UpdateVisuals()
    {
        if (spriteRenderer == null)
        {
            return;
        }

        if (GameProgress.IsCompleted(levelNumber))
        {
            spriteRenderer.color = CompletedColor;
        }
        else if (IsLevelUnlocked)
        {
            spriteRenderer.color = UnlockedColor;
        }
        else
        {
            spriteRenderer.color = LockedColor;
        }
    }

    public void RefreshVisuals()
    {
        if (levelNumberText != null)
        {
            levelNumberText.text = levelNumber.ToString();
        }

        UpdateVisuals();
        UpdatePrompt();
    }

    private void UpdatePrompt()
    {
        if (promptText == null)
        {
            return;
        }

        promptText.gameObject.SetActive(IsPlayerInside);
        if (IsPlayerInside)
        {
            promptText.text = IsLevelUnlocked ? "Enter" : "Verrouillé";
        }
    }
}
