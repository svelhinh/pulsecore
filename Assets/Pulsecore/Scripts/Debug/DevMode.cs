using UnityEngine;
using UnityEngine.InputSystem;

public class DevMode : MonoBehaviour
{
    public static bool Enabled { get; private set; }

    private void Awake()
    {
        Enabled = false;
    }

#if DEBUG
    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.f8Key.wasPressedThisFrame)
        {
            Enabled = !Enabled;

            Debug.Log($"Dev Mode: {(Enabled ? "ON" : "OFF")}");
        }
    }
#endif
}