using UnityEngine;
using UnityEngine.InputSystem;

public class DefaultPlayerInput : IPlayerInput
{
    public Vector2Int GetMoveDirectionPressed()
    {
        Keyboard keyboard = Keyboard.current;
        Gamepad gamepad = Gamepad.current;

        if (Pressed(keyboard?.wKey, keyboard?.upArrowKey, gamepad?.dpad.up, gamepad?.leftStick.up))
        {
            return Vector2Int.up;
        }

        if (Pressed(keyboard?.sKey, keyboard?.downArrowKey, gamepad?.dpad.down, gamepad?.leftStick.down))
        {
            return Vector2Int.down;
        }

        if (Pressed(keyboard?.aKey, keyboard?.leftArrowKey, gamepad?.dpad.left, gamepad?.leftStick.left))
        {
            return Vector2Int.left;
        }

        if (Pressed(keyboard?.dKey, keyboard?.rightArrowKey, gamepad?.dpad.right, gamepad?.leftStick.right))
        {
            return Vector2Int.right;
        }

        return Vector2Int.zero;
    }

    private static bool Pressed(params UnityEngine.InputSystem.Controls.ButtonControl[] buttons)
    {
        foreach (var button in buttons)
        {
            if (button != null && button.wasPressedThisFrame)
            {
                return true;
            }
        }

        return false;
    }
}