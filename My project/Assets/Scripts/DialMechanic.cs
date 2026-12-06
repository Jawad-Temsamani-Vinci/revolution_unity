using UnityEngine;
using System;
using System.Collections.Generic;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class DialMechanic : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 120f;
    [Range(0.05f, 0.5f)]
    [SerializeField] private float successZoneSize = 0.2f;
    [SerializeField] private bool infiniteTries = true;
    [SerializeField] private bool resetNeedleOnStart = false;

    public bool IsActive { get; private set; }
    public float CurrentAngle { get; private set; }
    public float TargetStartAngle { get; private set; }
    public float TargetEndAngle { get; private set; }
    public float ZoneSizeNormalized => successZoneSize;

    public int SequenceCount => sequenceKeys.Count;
    public int CurrentStepIndex { get; private set; }
    public bool LastSequenceSucceeded { get; private set; }
    public KeyCode RequiredKey =>
        CurrentStepIndex >= 0 && CurrentStepIndex < sequenceKeys.Count
            ? sequenceKeys[CurrentStepIndex]
            : KeyCode.None;

    public event Action OnDialStarted;
    public event Action OnStepAdvanced;
    public event Action<bool> OnDialCompleted;

    private readonly List<KeyCode> sequenceKeys = new List<KeyCode>();
    private float angleTraveled;
    private float failAngleThreshold;

    public KeyCode GetSequenceKey(int index)
    {
        return index >= 0 && index < sequenceKeys.Count ? sequenceKeys[index] : KeyCode.None;
    }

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

            if (isSuccess)
            {
                CurrentStepIndex++;
                if (CurrentStepIndex >= sequenceKeys.Count)
                {
                    FinishDial(true);
                }
                else
                {
                    PickNextTargetZone();
                    OnStepAdvanced?.Invoke();
                }
                return;
            }

            if (!infiniteTries)
            {
                FinishDial(false);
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
        StartSequence(new[] { keyToPress });
    }

    public void StartSequence(IReadOnlyList<KeyCode> keys)
    {
        if (keys == null || keys.Count == 0) return;

        sequenceKeys.Clear();
        for (int i = 0; i < keys.Count; i++)
        {
            sequenceKeys.Add(keys[i]);
        }

        CurrentStepIndex = 0;
        LastSequenceSucceeded = false;

        if (resetNeedleOnStart)
        {
            CurrentAngle = 0f;
        }

        PickNextTargetZone();

        IsActive = true;
        OnDialStarted?.Invoke();
    }

    private void PickNextTargetZone()
    {
        float zoneAngleSpan = successZoneSize * 360f;
        float minLead = 90f;
        float maxLead = Mathf.Max(minLead, 340f - zoneAngleSpan);
        float leadAngle = UnityEngine.Random.Range(minLead, maxLead);

        TargetStartAngle = (CurrentAngle + leadAngle) % 360f;
        TargetEndAngle = (TargetStartAngle + zoneAngleSpan) % 360f;
        angleTraveled = 0f;
        failAngleThreshold = leadAngle + zoneAngleSpan;
    }

    private void FinishDial(bool success)
    {
        IsActive = false;
        LastSequenceSucceeded = success;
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
