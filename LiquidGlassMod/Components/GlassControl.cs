using UnityEngine;

namespace LiquidGlassMod.Components;

public sealed class GlassControl(IntPtr ptr) : MonoBehaviour(ptr)
{
    public static PassiveButtonManager buttons = null!;

    public PassiveUiElement input = null!;
    public ToggleButtonBehaviour? toggle;
    public BoolConfigOption? checkbox;
    public TabLens? tabs;
    public GameObject? tabContent;
    public bool modeButton;
    public bool highlightOnHover;
    public Color idleTint;
    public Collider2D? hoverArea;
    public SpriteRenderer face = null!;
    public Material glass = null!;
    public PassiveButton? selection;
    public Vector2 response;
    public Vector2 velocity;
    public Vector2 pointer = Utilities.Center;
    public float on;
    public float selectionVelocity;

    public bool IsOn => tabContent is { activeSelf: true } || toggle is { onState: true } ||
                        selection is { selected: true } || (modeButton && face.color == Palette.AcceptedGreen);

    public static GlassControl Attach(PassiveUiElement input, SpriteRenderer face)
    {
        var control = input.gameObject.AddComponent<GlassControl>();
        control.input = input;
        control.face = face;

        var slider = input is SlideBar;
        control.glass = slider ? Utilities.CreateGlass(4f, bevel: 9f, depth: 18f) : Utilities.CreateGlass(6f);
        control.glass.EnableKeyword("_GLASS_CLEAR");
        control.glass.SetColor(Utilities.SolidTint, new Color(0.24f, 0.66f, 1f));
        control.glass.SetFloat(Utilities.Opacity, slider ? 0.86f : 0.72f);
        Utilities.ApplyGlass(face, control.glass);
        if (slider)
            face.size = new Vector2(1.65f, 1.05f);

        return control;
    }

    public void Start()
    {
        if (!buttons)
            buttons = FindObjectOfType<PassiveButtonManager>();

        checkbox?.Initialize();
        if (IsOn)
            Utilities.SetSelection(this, 1f);
    }

    public void LateUpdate()
    {
        var controller = buttons.controller;
        if (hoverArea != null && !input.enabled)
        {
            var over = controller.CheckHover(hoverArea);
            var hoverPoint = over ? Utilities.PointerUV(face, controller.HoverPosition) : pointer;
            Utilities.Animate(this, hoverPoint, over ? 0.32f : 0f, false);
            return;
        }

        var selected = ActiveInputManager.currentControlType == ActiveInputManager.InputType.Joystick &&
                       ControllerManager.Instance.CurrentUiState?.CurrentSelection == input;
        var pressed = (selected && ControllerManager.Instance.IsButtonHeld) || Utilities.IsPressed(input, controller.amTouching);
        var active = selected || pressed || buttons.currentOver == input;

        var point = pointer;
        if (selected)
            point = Utilities.Center;
        else if (active)
            point = Utilities.PointerUV(face, pressed ? controller.DragPosition : controller.GetTouch(0).Position);

        Utilities.Animate(this, point, active ? 1f : 0f, pressed);
    }

    public void OnDestroy() => Destroy(glass);
}
