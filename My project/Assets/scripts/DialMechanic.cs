using UnityEngine;
using System;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class DialMechanic : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 120f;
    [Range(0.05f,0.5f)]
    [SerializeField] private float successZoneSize = 0.2f;
    [SerializeField] private bool infiniteTries = true;
    [SerializeField] private bool resetNeedleOnStart = false;

    public bool IsActive { get; private set; }
    public float CurrentAngle { get; private set; }
    public float TargetStartAngle { get; private set; }
    public float TargetEndAngle { get; private set; }
    public float ZoneSizeNormalized => successZoneSize;
    public KeyCode RequiredKey { get; private set; }

    public event Action OnDialStarted;
    public event Action<bool> OnDialCompleted;

    private float angleTraveled;
    private float failAngleThreshold;

    private void Update()
    {
        if (!IsActive) return;

        float delta = rotationSpeed * Time.deltaTime;
        CurrentAngle = (CurrentAngle + delta) % 360f;
        angleTraveled += delta;

        if (WasKeyPressedThisFrame(RequiredKey))
        {
            float zoneAngleSpan = successZoneSize * 360f;
            float offsetFromStart = (CurrentAngle - TargetStartAngle + 360f) % 360f;
            bool isSuccess = offsetFromStart <= zoneAngleSpan;

            if (isSuccess || !infiniteTries)
            {
                FinishDial(isSuccess);
                return;
            }
        }

        if (!infiniteTries && angleTraveled > failAngleThreshold)
        {
            FinishDial(false);
        }
    }

    public void StartDial(KeyCode keyToPress)
    {
        RequiredKey = keyToPress;
        if (resetNeedleOnStart)
        {
            CurrentAngle = 0f;
        }

        float zoneAngleSpan = successZoneSize * 360f;
        float minLead = 90f;
        float maxLead = Mathf.Max(minLead, 340f - zoneAngleSpan);
        float leadAngle = UnityEngine.Random.Range(minLead, maxLead);

        TargetStartAngle = (CurrentAngle + leadAngle) % 360f;
        TargetEndAngle = (TargetStartAngle + zoneAngleSpan) % 360f;
        angleTraveled = 0f;
        failAngleThreshold = leadAngle + zoneAngleSpan;

        IsActive = true;
        OnDialStarted?.Invoke();
    }

    private void FinishDial(bool success)
    {
        IsActive = false;
        OnDialCompleted?.Invoke(success);
    }

    private static bool WasKeyPressedThisFrame(KeyCode key)
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current == null) return false;
        return key switch
        {
            KeyCode.UpArrow => Keyboard.current.upArrowKey.wasPressedThisFrame,
            KeyCode.DownArrow => Keyboard.current.downArrowKey.wasPressedThisFrame,
            KeyCode.LeftArrow => Keyboard.current.leftArrowKey.wasPressedThisFrame,
            KeyCode.RightArrow => Keyboard.current.rightArrowKey.wasPressedThisFrame,
            KeyCode.Space => Keyboard.current.spaceKey.wasPressedThisFrame,
            _ => false
        };
#else
        return Input.GetKeyDown(key);
#endif
    }
}
