using System.Runtime.CompilerServices;
using LiquidGlassMod.Components;
using LiquidGlassMod.Extensions;
using Reactor.Patches;
using TMPro;
using UnityEngine;

namespace LiquidGlassMod;

public static class Utilities
{
    public const float PopupFrost = 0.84f;
    public const float PopupLabelFrost = 0.64f;

    public static readonly int Opacity = Shader.PropertyToID("_Opacity");
    public static readonly int SolidTint = Shader.PropertyToID("_SolidTint");
    public static readonly int Switch = Shader.PropertyToID("_Switch");
    public static readonly int Readability = Shader.PropertyToID("_Readability");
    public static readonly int CornerRadius = Shader.PropertyToID("_CornerRadius");
    public static readonly int ShadowPadding = Shader.PropertyToID("_ShadowPadding");
    public static readonly int Highlight = Shader.PropertyToID("_Highlight");
    public static readonly int Pointer = Shader.PropertyToID("_PointerUV");
    public static readonly int Interaction = Shader.PropertyToID("_Interaction");
    public static readonly int Press = Shader.PropertyToID("_Press");
    public static readonly int Motion = Shader.PropertyToID("_Motion");
    public static readonly int Stretch = Shader.PropertyToID("_Stretch");
    public static readonly Vector2 Center = new(0.5f, 0.5f);
    public static readonly Sprite Quad = CreateQuad();

    public static TextMeshPro? hiddenCredits;
    public static Behaviour? creditsOwner;

    // Code from Pix
    public static float EaseOutCubic(float x)
    {
        var t = 1f - x;
        return 1f - t * t * t;
    }

    public static float EaseOutBack(float x)
    {
        const float overshoot = 1.7f;
        var t = x - 1f;
        return 1f + t * t * ((overshoot + 1f) * t + overshoot);
    }

    public static float EaseInOutBack(float x)
    {
        const float overshoot = 1.7f * 1.5f;
        var t = 2f * Mathf.Min(x, 1f - x);
        var y = 0.5f * t * t * ((overshoot + 1f) * t - overshoot);
        return x < 0.5f ? y : 1f - y;
    }

    public static float EaseInOutElastic(float x)
    {
        if (x is 0f or 1f)
            return x;

        const float phase = 2f * Mathf.PI / 4.5f;
        var t = 20f * Mathf.Min(x, 1f - x) - 10f;
        var y = -0.5f * Mathf.Pow(2f, t) * Mathf.Sin((t - 1.125f) * phase);
        return x < 0.5f ? y : 1f - y;
    }

    public static Sprite CreateQuad()
    {
        var white = Texture2D.whiteTexture;
        return Sprite.Create(white, new Rect(0, 0, white.width, white.height),
            Center, white.width, 0, SpriteMeshType.FullRect).DontUnload();
    }

    public static SpriteRenderer CreateRenderer(Transform parent, string title, int layer)
    {
        var child = new GameObject(title) { layer = layer };
        child.transform.SetParent(parent, false);
        return child.AddComponent<SpriteRenderer>();
    }

    public static Material CreateGlass(float padding, float bevel = 14f, float depth = 32f)
    {
        var glass = new Material(AssetLoader.LiquidGlassShader);
        glass.SetFloat(ShadowPadding, padding);
        glass.SetFloat("_TintStrength", 0f);
        glass.SetFloat("_BevelWidth", bevel);
        glass.SetFloat("_LensDepth", depth);
        glass.SetFloat("_Dispersion", 0.035f);
        glass.SetFloat(Highlight, 1.15f);
        return glass;
    }

    public static bool IsPressed(PassiveUiElement input, Collider2D contact)
    {
        if (!contact)
            return false;

        var colliders = input.Colliders;
        for (var i = 0; i < colliders.Length; i++)
        {
            if (colliders[i] == contact)
                return true;
        }

        return false;
    }

    public static Vector2 PointerUV(SpriteRenderer face, Vector2 point)
    {
        var local = face.transform.InverseTransformPoint(point);
        var size = face.size;
        return new Vector2(Mathf.Clamp01(0.5f + local.x / size.x), Mathf.Clamp01(0.5f + local.y / size.y));
    }

    public static void Animate(GlassControl control, Vector2 pointer, float hoverTarget, bool pressed)
    {
        var dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
        control.checkbox?.Animate(dt);

        var target = new Vector2(hoverTarget, pressed ? 1f : 0f);
        var state = control.IsOn ? 1f : 0f;
        if (control.response == target && control.on == state && control.pointer == pointer)
            return;

        control.response = Vector2.SmoothDamp(control.response, target, ref control.velocity,
            pressed ? 0.042f : 0.075f, Mathf.Infinity, dt);

        if (control.on != state)
            SetSelection(control, state, dt);

        var glass = control.glass;
        if (control.pointer != pointer)
        {
            control.pointer = Vector2.Lerp(control.pointer, pointer, 1f - Mathf.Exp(-32f * dt));
            glass.SetVector(Pointer, control.pointer);
        }

        var hover = control.response.x;
        var press = Mathf.Max(control.response.y, 4f * control.on * (1f - control.on));
        if (control.tabs != null)
            glass.SetFloat(Opacity, hover * 0.24f);
        else if (control.highlightOnHover)
            glass.SetFloat(Readability, hover * 0.28f);
        else if (control.idleTint.a > 0f)
            glass.SetColor(SolidTint, Color.Lerp(control.idleTint, new Color(0.065f, 0.4f, 0.59f), hover - press * 0.55f));

        glass.SetFloat(Interaction, hover);
        glass.SetFloat(Press, press);
        glass.SetVector(Motion, (control.pointer - Center) * (0.04f * hover));
        glass.SetVector(Stretch, new Vector4(0.018f * hover - 0.028f * press, 0.04f * hover - 0.085f * press, 0, 0));
    }

    public static void SetSelection(GlassControl control, float target, float dt = 0f)
    {
        if (control.tabs != null)
        {
            control.on = target;
            if (target == 1f)
                control.tabs.Select(control);
            return;
        }

        control.on = dt > 0f
            ? Mathf.SmoothDamp(control.on, target, ref control.selectionVelocity, 0.075f, Mathf.Infinity, dt)
            : target;
        if (Mathf.Abs(target - control.on) < 0.001f)
        {
            control.on = target;
            control.selectionVelocity = 0f;
        }

        if (control.checkbox == null)
            control.glass.SetFloat(Readability, control.on * 0.36f);
    }

    public static void StyleSwitch(ToggleOption option)
    {
        var check = option.CheckMark;
        var button = check.transform.parent.GetComponent<PassiveButton>();
        if (button.TryGetComponent<GlassControl>(out _))
            return;

        var idle = button.inactiveSprites.GetComponent<SpriteRenderer>();
        var hover = button.activeSprites.GetComponent<SpriteRenderer>();
        var control = GlassControl.Attach(button, idle);
        ApplyGlass(hover, control.glass);
        check.forceRenderingOff = true;
        control.checkbox = new BoolConfigOption(check, control.glass);
        control.glass.SetFloat(ShadowPadding, 2f);
        control.glass.SetFloat(Opacity, 1f);
        idle.size = hover.size = BoolConfigOption.Size;
        button.GetComponent<BoxCollider2D>().size = BoolConfigOption.Size * 0.5f;
    }

    public static void StyleOptions(OptionBehaviour option)
    {
        foreach (var face in option.GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (face.drawMode == SpriteDrawMode.Sliced && face.size.x > face.size.y &&
                face.color == Color.white && face.sharedMaterial.HasProperty(PlayerMaterial.MaskLayer))
                GlassPanel.Attach(face, frost: 1f);
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void HideCredits(Behaviour menu)
    {
        var credits = ReactorVersionShower.Text;
        if (menu.isActiveAndEnabled && credits != null && credits.enabled)
        {
            creditsOwner = menu;
            hiddenCredits = credits;
            credits.enabled = false;
        }
    }

    public static void RestoreCredits(Behaviour menu)
    {
        if (menu != creditsOwner)
            return;

        if (hiddenCredits != null)
            hiddenCredits.enabled = true;

        creditsOwner = null;
        hiddenCredits = null;
    }

    public static void StyleMainMenu(MainMenuManager menu)
    {
        var rightPanel = menu.screenMask.transform.parent;
        rightPanel.GetComponent<SpriteRenderer>().enabled = false;
        menu.screenTint.forceRenderingOff = true;
        foreach (var asset in menu.mainMenuUI.GetComponentsInChildren<AspectScaledAsset>(true))
        {
            if (asset.TryGetComponent(out SpriteRenderer background) &&
                background.maskInteraction == SpriteMaskInteraction.VisibleOutsideMask)
                background.enabled = false;
        }

        for (var i = 0; i < rightPanel.childCount; i++)
        {
            if (rightPanel.GetChild(i).TryGetComponent(out SpriteRenderer child) &&
                child.maskInteraction != SpriteMaskInteraction.None)
                child.enabled = false;
        }

        if (menu.playButton.transform.parent.parent.TryGetComponent(out SpriteRenderer leftPanel))
        {
            GlassPanel.Attach(leftPanel, frost: 0.28f);
            var version = leftPanel.GetComponentInChildren<VersionShower>(true);
            version.text.transform.localPosition += Vector3.up * 0.20f;
        }
    }

    public static void AddNebula()
    {
        var camera = Camera.main;
        var background = CreateRenderer(camera.transform, "Nebula", 0);
        background.transform.localPosition = Vector3.forward * 70f;
        background.transform.localScale = Vector3.one * (2f * camera.orthographicSize * Mathf.Max(1f, camera.aspect));
        background.sprite = AssetLoader.Nebula;
        background.color = new Color(0.68f, 0.76f, 0.86f);
        background.sortingOrder = -100;
    }

    public static void StyleRequest(GameObject banner, float frost)
    {
        var face = banner.GetComponentInChildren<SpriteRenderer>(true);
        RemoveShine(face);
        var glass = GlassPanel.Attach(face, frost: frost);
        glass.SetColor(SolidTint, new Color(0.02f, 0.52f, 0.48f));
    }

    public static void StyleScrollbars(Transform root)
    {
        foreach (var bar in root.GetComponentsInChildren<Scrollbar>(true))
        {
            var track = bar.trackGraphic;
            if (track)
                GlassPanel.Attach(track, frost: 0.55f).SetFloat(ShadowPadding, 0f);

            var face = bar.graphic;
            var simple = face.drawMode == SpriteDrawMode.Simple;
            var thumb = GlassControl.Attach(bar, face);
            if (simple)
            {
                var scale = face.transform.localScale;
                face.size = new Vector2(0.08f / scale.x, 0.48f / scale.y);
            }

            thumb.glass.SetFloat(Readability, 0.7f);
            thumb.glass.SetFloat(ShadowPadding, 1f);
            thumb.glass.SetColor(SolidTint, new Color(0.64f, 0.86f, 1f));
        }
    }

    public const float FriendTabWidth = 1.08f;
    public const float FriendIconHeight = 0.52f;

    public static void StyleFriendTabs(FriendsListUI ui)
    {
        var center = (ui.glyphL.transform.localPosition + ui.glyphR.transform.localPosition) * 0.5f;
        var buttons = new List<PassiveButton>(4);
        foreach (var tab in ui.Tabs)
        {
            if (tab.selectedSprites is not { Count: > 0 } selectedSprites)
                continue;

            var button = selectedSprites[0].GetComponent<PassiveButton>();
            var position = center + Vector3.right * ((buttons.Count - 1.5f) * FriendTabWidth);
            StyleFriendTab(button, tab.tabObject, position);
            buttons.Add(button);
        }

        var inactive = ui.LobbyPlayersInactiveTab.transform;
        var lobby = ui.LobbyPlayersTab.transform;
        inactive.localPosition = new Vector3(lobby.localPosition.x, center.y, inactive.localPosition.z);
        inactive.localScale = Vector3.one * (FriendIconHeight / inactive.GetComponent<SpriteRenderer>().sprite.bounds.size.y);
        TabLens.Group(buttons, container: lobby.parent);
    }

    public static void StyleFriendTab(PassiveButton button, GameObject content, Vector3 position)
    {
        foreach (var layer in button.GetComponentsInChildren<SpriteRenderer>(true))
            layer.forceRenderingOff = true;

        var holder = button.transform.parent;
        var slot = holder.parent;
        slot.localPosition = new Vector3(position.x, position.y, slot.localPosition.z);
        holder.localPosition = Vector3.forward * holder.localPosition.z;
        var icon = holder.GetComponentInChildren<SpriteRenderer>(true);
        icon.transform.localScale = Vector3.one * (FriendIconHeight / (icon.sprite.bounds.size.y * slot.localScale.y));

        var box = button.GetComponent<BoxCollider2D>();
        box.offset = Vector2.zero;
        box.size = new Vector2(FriendTabWidth, 0.78f) / slot.localScale.x;

        var plate = CreateRenderer(button.transform, "Tab", button.gameObject.layer);
        plate.transform.localPosition = Vector3.forward * 2f;
        plate.sprite = Quad;
        var control = GlassControl.Attach(button, plate);
        plate.size = box.size;
        control.tabContent = content;
    }

    public static void StylePhone(Transform menu)
    {
        var shell = menu.GetComponentsInChildren<SpriteRenderer>(true)
            .Where(face => face.drawMode == SpriteDrawMode.Sliced && face.transform.parent.parent == menu)
            .MaxBy(SpriteArea);

        if (shell == null)
            return;

        foreach (var layer in shell.transform.parent.GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (layer != shell && (layer.drawMode == SpriteDrawMode.Sliced || SpriteArea(layer) > 6f))
                layer.enabled = false;
        }

        GlassPanel.Attach(shell, frost: 0.8f);
    }

    public static void StyleFilterPage(Transform page)
    {
        StyleBackdrop(page, 0.72f);
        for (var i = 0; i < page.childCount; i++)
        {
            if (page.GetChild(i).TryGetComponent(out SpriteRenderer fade) &&
                fade.drawMode == SpriteDrawMode.Sliced && fade.sprite != Quad)
                fade.color = fade.color.SetAlpha(0.24f);
        }
    }

    public static void StyleConfirmation(ConfirmCreatePopUp popup)
    {
        var root = popup.createGameOptions.containerConfirm;
        var frame = root.Find("Background");
        var background = frame.GetComponent<SpriteRenderer>();
        if (!background.enabled)
            return;

        CreatePopupPanel(background, root.GetComponent<BoxCollider2D>());
        StylePopupButtons(root);
        root.localScale = new Vector3(0.84f, 0.84f, 1f);
        frame.localPosition = Vector3.forward * 0.75f;
        frame.Find("BlackSquare")?.gameObject.SetActive(false);

        var values = new[] { popup.serverText, popup.chatText, popup.langText, popup.capacityText, popup.tagText };
        foreach (var value in values)
        {
            var caption = value.transform.parent.GetComponentInChildren<SpriteRenderer>(true);
            GlassPanel.Attach(caption, frost: PopupLabelFrost);
            BringForward(caption.GetComponentInChildren<TextMeshPro>(true));
        }
    }

    public static void StyleLobby(LobbyInfoPane pane)
    {
        var view = pane.LobbyViewSettingsPane;
        var viewRoot = view.transform;
        StyleButtons(pane.transform, removeShine: true);
        BringForward(pane.CopyCodeText.GetComponentInChildren<TextMeshPro>(true));
        GlassPanel.Attach(pane.InfoPaneBackground, frost: 0.78f);
        pane.InfoPaneActive = pane.InfoPaneInactive = Quad;
        foreach (var face in pane.GetComponentsInChildren<SpriteRenderer>(true))
        {
            var node = face.transform;
            if (face.drawMode == SpriteDrawMode.Simple && node.parent == viewRoot &&
                node.localPosition.z < 0f && face.sprite.bounds.size.y >= 1f)
                face.forceRenderingOff = true;
            else if (!node.IsChildOf(viewRoot) && IsPanel(face))
                GlassPanel.Attach(face, frost: 0.9f);
        }

        StyleBackdrop(viewRoot, 0.96f);
        view.gameObject.AddComponent<MenuReveal>();
        TabLens.Group([view.taskTabButton, view.rolesTabButton]);

        StyleBackArrow(view);
    }

    public static void StyleBackArrow(LobbyViewSettingsPane view)
    {
        var back = view.backButton;
        var idle = back.inactiveSprites.GetComponentInChildren<SpriteRenderer>(true);
        var hover = back.activeSprites.GetComponentInChildren<SpriteRenderer>(true);
        var control = GlassControl.Attach(back, idle);
        ApplyGlass(hover, control.glass);
        hover.transform.localPosition = idle.transform.localPosition;
        var arrow = UnityEngine.Object.Instantiate(view.gameModeText, back.transform);
        arrow.transform.localPosition = new Vector3(idle.transform.localPosition.x, 0f, -0.1f);
        arrow.transform.localScale = Vector3.one;
        arrow.alignment = TextAlignmentOptions.Center;
        arrow.enableAutoSizing = false;
        arrow.fontSize = 3f;
        arrow.text = ">";
    }

    public static void WhiteButtonText(PassiveButton button, Color? disabled = null)
    {
        button.activeTextColor = button.inactiveTextColor = Color.white;
        button.selectedTextColor = button.selectedInactiveTextColor = Color.white;
        if (disabled is not Color color)
            return;

        button.disabledTextColor = color;
        var label = button.buttonText;
        if (label)
            label.color = button.enabled ? Color.white : color;
    }

    public static void CenterLabel(TextMeshPro label, SpriteRenderer face)
    {
        label.alignment = TextAlignmentOptions.Center;
        var center = face.transform.localPosition;
        var node = label.transform;
        var pos = node.localPosition;
        node.localPosition = new Vector3(center.x, pos.y, Mathf.Min(center.z - 0.12f, pos.z));
        label.color = Color.white;
    }

    public static void StyleButtons(Transform root, bool removeShine = false)
    {
        foreach (var button in root.GetComponentsInChildren<PassiveButton>(true))
            StyleButton(button, removeShine);
    }

    public static GlassControl? StyleButton(PassiveButton button, bool removeShine = false)
    {
        if (button.TryGetComponent(out GlassControl existing))
            return existing;

        var idle = ButtonFace(button.inactiveSprites);
        var hover = ButtonFace(button.activeSprites);
        if (idle is null || hover is null)
            return null;

        var control = GlassControl.Attach(button, idle);
        var selected = button.selectedSprites;
        var selectedIdle = button.selectedInactiveSprites;
        if (selected || selectedIdle)
            control.selection = button;

        var text = button.inactiveTextColor;
        var darkLabel = text.a > 0f && text.grayscale < 0.5f;
        if (darkLabel)
            WhiteButtonText(button, new Color(1f, 1f, 1f, 0.45f));

        var hideShine = removeShine || (darkLabel && control.selection == null);
        if (hideShine)
            RemoveShine(idle);

        ApplyGlass(hover, control.glass, hideShine);
        ApplyGlass(ButtonFace(button.disabledSprites), control.glass, hideShine);
        ApplyGlass(ButtonFace(selected), control.glass, hideShine);
        ApplyGlass(ButtonFace(selectedIdle), control.glass, hideShine);
        return control;
    }

    public static void StyleOnlineLabels(Transform root)
    {
        foreach (var label in root.GetComponentsInChildren<TextMeshPro>(true))
        {
            var node = label.transform;
            if (node.localPosition.z < 0f)
                continue;

            var parent = node.parent;
            var owner = parent.GetComponent<SpriteRenderer>()?.sprite == Quad ? parent.parent : parent;
            if (!owner.TryGetComponent(out GlassControl control) || control.input is not PassiveButton button)
                continue;

            BringForward(label);
            if (label == button.buttonText)
                WhiteButtonText(button);

            if (button.disabledSprites == parent.gameObject)
                label.alpha = 0.45f;
        }
    }

    public static void BringForward(TextMeshPro label)
    {
        label.transform.SetLocalZ(-0.12f);
        label.color = Color.white;
    }

    public static void StyleListing(GameContainer listing)
    {
        var rollover = listing.GetComponent<ButtonRolloverHandler>();
        var border = rollover.Target;
        var control = GlassControl.Attach(listing.GetComponent<PassiveButton>(), border);
        control.glass.SetFloat(CornerRadius, 18f);
        control.glass.SetFloat(Opacity, 0.48f);
        control.highlightOnHover = true;
        border.transform.localPosition += Vector3.back * 0.2f;

        StyleRows(listing.transform);
    }

    public static void LayoutRegions(ServerDropdown menu)
    {
        const float columnWidth = 4.2f;
        const float spacing = 0.55f;
        const float headerHeight = 0.68f;
        var options = menu.ButtonPool.activeChildren;
        var count = options.Count;
        var columns = count > 1 ? 2 : 1;
        var rows = (count + 1) / 2;
        var width = columns * columnWidth;
        var height = headerHeight + rows * spacing;

        var root = menu.transform;
        var camera = Camera.main;
        var min = root.InverseTransformPoint(camera.ViewportToWorldPoint(new Vector3(0.02f, 0.03f, 0f)));
        var max = root.InverseTransformPoint(camera.ViewportToWorldPoint(new Vector3(0.98f, 0.97f, 0f)));
        var scale = Mathf.Min(1f, Mathf.Min((max.x - min.x) / width, (max.y - min.y) / height));
        var size = new Vector2(width, height) * scale;
        var x = Mathf.Clamp(0f, min.x + size.x * 0.5f, max.x - size.x * 0.5f);
        var top = Mathf.Clamp(menu.initialYPos + 0.6f, min.y + size.y, max.y);
        var background = menu.background;
        GlassPanel.Attach(background, root, 0.8f);
        background.size = size;
        background.transform.localPosition = new Vector3(x, top - size.y * 0.5f, 0f);

        var header = menu.firstOption.transform;
        var itemScale = new Vector3(scale, scale, 1f);
        var offset = header.GetComponent<BoxCollider2D>().offset.y;
        var y = top - (headerHeight * 0.5f + offset) * scale;
        header.localPosition = new Vector3(x, y, -1f);
        header.localScale = itemScale;

        for (var i = 0; i < count; i++)
        {
            var item = options[i].transform;
            var column = i / rows - (columns - 1) * 0.5f;
            var row = i % rows + 1;
            item.localPosition = new Vector3(x + column * columnWidth * scale, y - row * spacing * scale, -1f);
            item.localScale = itemScale;
        }
    }

    public static void StyleField(PassiveButton field)
    {
        var box = field.GetComponent<TextBoxTMP>();
        GlassControl.Attach(field, box.Background);
        box.outputText.color = Color.white;
        if (box.placeholderText)
            box.placeholderText.color = new Color(1f, 1f, 1f, 0.65f);
    }

    public static void StyleRows(Transform root)
    {
        foreach (var rollover in root.GetComponentsInChildren<ButtonRolloverHandler>(true))
        {
            if (rollover.Target is { drawMode: SpriteDrawMode.Sliced } target && target.sprite != Quad)
                StyleRow(rollover);
        }
    }

    public static GlassControl StyleRow(ButtonRolloverHandler rollover)
    {
        rollover.OverColor = Color.white;
        var control = GlassControl.Attach(rollover.GetComponent<PassiveButton>(), rollover.Target);
        control.glass.SetFloat(Opacity, 0.88f);
        var label = rollover.GetComponentInChildren<TextMeshPro>(true);
        label.transform.localPosition += Vector3.back * 0.12f;
        return control;
    }

    public static void StyleRole(HowToPlayRoleButton role)
    {
        if (role.TryGetComponent(out GlassControl existing))
        {
            existing.glass = role.border.sharedMaterial;
            return;
        }

        var control = StyleRow(role.GetComponent<ButtonRolloverHandler>());
        control.highlightOnHover = true;
        control.glass.SetFloat("_ContactGlow", 1f);
        role.background.enabled = false;

        var box = role.GetComponent<BoxCollider2D>();
        var size = box.size;
        var center = box.offset;
        role.border.size = size;
        role.border.transform.localPosition = new Vector3(center.x, center.y, 0.05f);

        var iconX = center.x - (size.x - size.y) * 0.5f;
        var icon = role.roleIcon;
        var bounds = icon.sprite.bounds;
        var scale = size.y * 0.58f / Mathf.Max(bounds.size.x, bounds.size.y);
        icon.transform.localScale = Vector3.one * scale;
        icon.transform.localPosition = new Vector3(iconX, center.y, -0.2f) - bounds.center * scale;

        var label = role.roleName;
        var width = size.x - size.y - 0.22f;
        label.rectTransform.sizeDelta = new Vector2(width, size.y);
        label.rectTransform.anchoredPosition = center + Vector2.right * (size.y * 0.5f - 0.11f);
        label.alignment = TextAlignmentOptions.Center;
        label.fontSizeMax = label.fontSize;
        label.enableAutoSizing = true;
        label.enableWordWrapping = false;
    }

    public static void StylePopup(Transform root, SpriteRenderer background)
    {
        if (background.sprite == Quad)
            return;

        GlassPanel.Attach(background, frost: PopupFrost);
        StylePopupButtons(root);
        root.gameObject.AddComponent<MenuReveal>();
    }

    public static void StyleAlert(Transform root)
    {
        var frame = root.Find("Background");
        var background = frame.GetComponent<SpriteRenderer>();
        if (!background.enabled)
            return;

        CreatePopupPanel(background, frame.GetComponent<BoxCollider2D>());
        StylePopupButtons(root);
        root.GetComponent<TransitionOpen>().duration = 0.18f;
    }

    public static void CreatePopupPanel(SpriteRenderer background, BoxCollider2D box)
    {
        background.enabled = false;
        var panel = CreateRenderer(background.transform, "Glass", background.gameObject.layer);
        panel.drawMode = SpriteDrawMode.Sliced;
        panel.size = box.size;
        panel.transform.localPosition = box.offset;
        GlassPanel.Attach(panel, frost: PopupFrost);
    }

    public static void StylePopupButtons(Transform root)
    {
        StyleRows(root);
        foreach (var button in root.GetComponentsInChildren<PassiveButton>(true))
        {
            var control = StyleButton(button);
            if (control is null)
                continue;

            CenterLabel(button.GetComponentInChildren<TextMeshPro>(true), control.face);
            WhiteButtonText(button);
        }
    }

    public static SpriteRenderer? ButtonFace(GameObject? state)
    {
        if (state == null)
            return null;

        if (state.TryGetComponent(out SpriteRenderer face))
            return face.drawMode == SpriteDrawMode.Sliced ? face : null;

        return state.GetComponentsInChildren<SpriteRenderer>(true)
            .FirstOrDefault(child => child.drawMode == SpriteDrawMode.Sliced);
    }

    public static void SoftenBackdrop(Transform root)
    {
        for (var i = 0; i < root.childCount; i++)
        {
            if (!root.GetChild(i).TryGetComponent(out SpriteRenderer backdrop) || backdrop.color.a is <= 0f or >= 1f)
                continue;

            var color = backdrop.color;
            color.a *= 0.65f;
            backdrop.color = color;
        }
    }

    public static bool IsPanel(SpriteRenderer face)
    {
        if (face.drawMode != SpriteDrawMode.Sliced || face.sprite == Quad)
            return false;

        for (var node = face.transform; node; node = node.parent)
        {
            if (node.TryGetComponent<PassiveButton>(out _))
                return false;
        }

        return true;
    }

    public static void StyleBackdrop(Transform root, float frost = 0.91f)
    {
        var background = Enumerable.Range(0, root.childCount)
            .Select(i => root.GetChild(i).GetComponent<SpriteRenderer>())
            .Where(layer => layer && layer.sprite && layer.color.a > 0f)
            .MaxBy(SpriteArea);

        if (background != null)
            GlassPanel.Attach(background, frost: frost);
    }

    public static float SpriteArea(SpriteRenderer layer)
    {
        var size = layer.drawMode == SpriteDrawMode.Sliced ? layer.size : (Vector2)layer.sprite.bounds.size;
        return size.x * size.y;
    }

    public static void ApplyGlass(SpriteRenderer? face, Material glass, bool removeShine = false)
    {
        if (face == null)
            return;

        var material = face.sharedMaterial;
        if (material.HasProperty(PlayerMaterial.MaskLayer))
            SetMask(glass, material.GetFloat(PlayerMaterial.MaskLayer));

        var size = face.drawMode == SpriteDrawMode.Simple ? (Vector2)face.sprite.bounds.size : face.size;
        face.drawMode = SpriteDrawMode.Sliced;
        face.sprite = Quad;
        face.size = size;
        face.sharedMaterial = glass;
        if (removeShine)
            RemoveShine(face);
    }

    public static void SetMask(Material glass, float layer)
    {
        glass.SetFloat("_Stencil", layer);
        glass.SetInt("_StencilComp", (int)UnityEngine.Rendering.CompareFunction.Equal);
    }

    public static void RemoveShine(SpriteRenderer face)
    {
        foreach (var layer in face.GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (layer != face && layer.drawMode == SpriteDrawMode.Simple && !layer.TryGetComponent<AspectPosition>(out _))
                layer.forceRenderingOff = true;
        }
    }
}
