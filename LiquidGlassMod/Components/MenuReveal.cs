using UnityEngine;

namespace LiquidGlassMod.Components;

public sealed class MenuReveal(IntPtr ptr) : MonoBehaviour(ptr)
{
    public Vector3 Scale;
    public float Progress;

    public void OnEnable()
    {
        Scale = transform.localScale;
        Progress = 0f;
        transform.localScale = Scale * 0.94f;
    }

    public void LateUpdate()
    {
        if (Progress == 1f)
            return;

        Progress = Mathf.Min(1f, Progress + Time.unscaledDeltaTime / 0.22f);
        transform.localScale = Scale * Mathf.Lerp(0.94f, 1f, Utilities.EaseOutCubic(Progress));
    }

    public void OnDisable() => transform.localScale = Scale;
}
