using UnityEngine;

public class MobileInput : MonoBehaviour
{
    public static float horizontal = 0f;
    public static bool jumpPressed = false;

    public void LeftDown()  { horizontal = -1f; }
    public void LeftUp()    { horizontal = 0f; }

    public void RightDown() { horizontal = 1f; }
    public void RightUp()   { horizontal = 0f; }

    public void JumpButton() { jumpPressed = true; }
}
