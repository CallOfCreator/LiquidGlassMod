using Il2CppInterop.Runtime.InteropTypes.Arrays;
using TMPro;
using UnityEngine;

namespace LiquidGlassMod.Components;

public sealed class GlassPanel(IntPtr ptr) : MonoBehaviour(ptr)
{
    public Material Glass = null!;
    public Transform Dropdown = null!;
    public Vector3 FullScale;
    public Vector3 Origin;
    public Il2CppArrayBase<TextMeshPro> Labels = null!;
    public float Top;
    public float Progress;
    public float Velocity;

    public static Material Attach(SpriteRenderer background, Transform? dropdown = null, float frost = 0.42f)
    {
        if (background.sprite == Utilities.Quad)
            return background.sharedMaterial;

        var panel = background.gameObject.AddComponent<GlassPanel>();
        var glass = panel.Glass = Utilities.CreateGlass(2f);
        glass.SetColor(Utilities.SolidTint, new Color(0.04f, 0.075f, 0.11f));
        glass.SetFloat(Utilities.Readability, frost);
        glass.SetFloat(Utilities.CornerRadius, 24f);
        glass.SetFloat("_Blur", 10f);
        Utilities.ApplyGlass(background, glass);

        if (dropdown != null)
            panel.Dropdown = dropdown;
        else
            panel.enabled = false;

        return glass;
    }

    public void LateUpdate()
    {
        if (Progress == 1f)
            return;

        if (Progress == 0f)
        {
            FullScale = Dropdown.localScale;
            Origin = Dropdown.localPosition;
            Top = GetComponent<SpriteRenderer>().size.y * 0.5f;
            if (transform != Dropdown)
                Top += transform.localPosition.y;

            Labels = Dropdown.GetComponentsInChildren<TextMeshPro>();
        }

        Progress = Mathf.SmoothDamp(Progress, 1f, ref Velocity, 0.095f, Mathf.Infinity, Time.unscaledDeltaTime);
        if (Progress > 0.999f)
            Progress = 1f;

        SetProgress(Progress);
    }

    public void SetProgress(float progress)
    {
        var height = Mathf.Lerp(0.32f, 1f, progress);
        Dropdown.localScale = Vector3.Scale(FullScale, new Vector3(1f, height, 1f));
        Dropdown.localPosition = Origin + Vector3.up * (Top * FullScale.y * (1f - height));
        Glass.SetFloat(Utilities.CornerRadius, Mathf.Lerp(70f, 24f, progress));
        var fade = Utilities.EaseOutCubic(Mathf.InverseLerp(0.58f, 1f, progress));
        for (var i = 0; i < Labels.Length; i++)
            Labels[i].alpha = fade;
    }

    public void OnDisable()
    {
        if (Progress is > 0f and < 1f)
            SetProgress(1f);

        Progress = Velocity = 0f;
    }

    public void OnDestroy() => Destroy(Glass);
}
