using UnityEngine;
using System;

public class DialMechanic : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 250f;
    [Range(0.05f,0.5f)]
    [SerializeField] private float successZoneSize = 0.15f;

    public bool IsActive { get; private set; }
    public float CurrentAngle { get; private set; }
    public float TargetStartAngle { get; private set; }
    public float TargetEndAngle { get; private set; }
    public float ZoneSizeNormalized => successZoneSize;
    public KeyCode RequiredKey { get; private set; }

    public event Action OnDialStarted;
    public event Action<bool> OnDialCompleted;

    private void Update()
    {
        if (!IsActive) return;

        CurrentAngle += rotationSpeed * Time.deltaTime;

        if (Input.GetKeyDown(RequiredKey))
        {
            bool isSuccess = CurrentAngle >= TargetStartAngle && CurrentAngle <= TargetEndAngle;
            FinishDial(isSuccess);
            return;
        }

        if (CurrentAngle > TargetEndAngle)
        {
            FinishDial(false);
        }
    }

    public void StartDial(KeyCode keyToPress)
    {
        RequiredKey = keyToPress;
        CurrentAngle = 0f;

        float zoneAngleSpan = successZoneSize * 360f;
        TargetStartAngle = UnityEngine.Random.Range(90f, 340f - zoneAngleSpan);
        TargetEndAngle = TargetStartAngle + zoneAngleSpan;

        IsActive = true;
        OnDialStarted?.Invoke();
    }

    private void FinishDial(bool success)
    {
        IsActive = false;
        OnDialCompleted?.Invoke(success);
    }
}
