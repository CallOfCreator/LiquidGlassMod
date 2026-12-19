using TMPro;
using UnityEngine;

namespace LiquidGlassMod.Components;

public sealed class TabLens(IntPtr ptr) : MonoBehaviour(ptr)
{
    public SpriteRenderer track = null!;
    public SpriteRenderer lens = null!;
    public Vector3 target;
    public Vector3 velocity;

    public static void Group(ICollection<PassiveButton> buttons, bool vertical = false, Transform? container = null)
    {
        var controls = new List<GlassControl>(buttons.Count);
        foreach (var button in buttons)
        {
            if (!button.gameObject.activeSelf || !button.TryGetComponent(out GlassControl control))
                continue;

            controls.Add(control);
            control.glass.SetFloat(Utilities.Opacity, 0f);
            if (control.tabContent != null)
                continue;

            control.selection = button;
            var label = button.GetComponentInChildren<TextMeshPro>(true);
            if (vertical)
            {
                label.transform.localPosition += Vector3.back * 0.12f;
                label.color = Color.white;
            }
            else
                Utilities.CenterLabel(label, control.face);

            Utilities.WhiteButtonText(button);
        }

        if (controls.Count == 0)
            return;

        var first = controls[0];
        var root = container ?? first.transform.parent;
        var group = root.gameObject.AddComponent<TabLens>();
        var bounds = group.Measure(first);
        first.tabs = group;
        for (var i = 1; i < controls.Count; i++)
        {
            controls[i].tabs = group;
            bounds.Encapsulate(group.Measure(controls[i]));
        }

        var layer = first.gameObject.layer;
        group.track = group.Surface("Tab Bar", layer, vertical, new Color(0.055f, 0.09f, 0.14f), 0.58f);
        group.track.enabled = vertical;
        group.track.size = (Vector2)bounds.size + Vector2.one * 0.12f;
        group.track.transform.localPosition = bounds.center + Vector3.forward * 0.12f;
        var accent = vertical ? new Color(0.16f, 0.35f, 0.48f) : new Color(0.16f, 0.61f, 0.95f);
        group.lens = group.Surface("Tab Lens", layer, vertical, accent, 0.52f);
        group.lens.enabled = false;
        group.enabled = false;
    }

    public Bounds Measure(GlassControl control)
    {
        var root = transform;
        var center = Vector3.zero;
        var size = (Vector3)control.face.size;
        for (var node = control.face.transform; node != root; node = node.parent)
        {
            var scale = node.localScale;
            center = node.localPosition + Vector3.Scale(center, scale);
            size = Vector3.Scale(size, scale);
        }

        return new Bounds(center, size);
    }

    public SpriteRenderer Surface(string title, int layer, bool vertical, Color tint, float frost)
    {
        var face = Utilities.CreateRenderer(transform, title, layer);
        face.drawMode = SpriteDrawMode.Sliced;
        face.sprite = Utilities.Quad;
        var glass = Utilities.CreateGlass(2f);
        glass.SetColor(Utilities.SolidTint, tint);
        glass.SetFloat(Utilities.Readability, vertical ? 1f : frost);
        glass.SetFloat(Utilities.CornerRadius, vertical ? 32f : 256f);
        face.sharedMaterial = glass;
        return face;
    }

    public void Select(GlassControl control)
    {
        var rect = Measure(control);
        target = rect.center + Vector3.forward * 0.05f;
        lens.size = rect.size;
        if (!lens.enabled)
        {
            lens.transform.localPosition = target;
            track.enabled = true;
            lens.enabled = true;
            return;
        }

        enabled = lens.transform.localPosition != target || velocity != Vector3.zero;
    }

    public void LateUpdate()
    {
        var node = lens.transform;
        var position = Vector3.SmoothDamp(node.localPosition, target, ref velocity,
            0.085f, Mathf.Infinity, Time.unscaledDeltaTime);
        if ((position - target).sqrMagnitude < 0.000001f)
        {
            position = target;
            velocity = Vector3.zero;
            enabled = false;
        }

        var x = Mathf.Min(0.12f, Mathf.Abs(velocity.x) * 0.012f);
        var y = Mathf.Min(0.12f, Mathf.Abs(velocity.y) * 0.024f);
        node.localPosition = position;
        node.localScale = new Vector3(1f + x - y * 0.3f, 1f + y - x * 0.3f, 1f);
    }

    public void OnDestroy()
    {
        Destroy(track.sharedMaterial);
        Destroy(lens.sharedMaterial);
    }
}
