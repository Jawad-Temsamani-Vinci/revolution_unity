using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class ProgressDebug : MonoBehaviour
{
    [SerializeField] private LevelNode[] levelNodes;

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        if (keyboard.rKey.wasPressedThisFrame)
        {
            GameProgress.ResetProgress();
            RefreshNodes();
            return;
        }

        if (WasNumberPressed(keyboard.digit1Key, keyboard.numpad1Key))
        {
            GameProgress.CompleteLevel(1);
            RefreshNodes();
        }

        if (WasNumberPressed(keyboard.digit2Key, keyboard.numpad2Key))
        {
            GameProgress.CompleteLevel(2);
            RefreshNodes();
        }

        if (WasNumberPressed(keyboard.digit3Key, keyboard.numpad3Key))
        {
            GameProgress.CompleteLevel(3);
            RefreshNodes();
        }
    }

    private void RefreshNodes()
    {
        if (levelNodes == null)
        {
            return;
        }

        foreach (LevelNode node in levelNodes)
        {
            if (node != null)
            {
                node.RefreshVisuals();
            }
        }
    }

    private static bool WasNumberPressed(KeyControl digit, KeyControl numpadDigit)
    {
        return digit.wasPressedThisFrame || numpadDigit.wasPressedThisFrame;
    }
}
