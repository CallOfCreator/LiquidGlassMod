using HarmonyLib;
using LiquidGlassMod.Components;
using UnityEngine;

namespace LiquidGlassMod.Patches;

[HarmonyPatch]
public static class OptionsPatches
{
    [HarmonyPrefix]
    [HarmonyPatch(typeof(OptionsMenuBehaviour), nameof(OptionsMenuBehaviour.Open))]
    public static void OptionsMenuBehaviourOpenPrefix(OptionsMenuBehaviour __instance) =>
        __instance.GetComponent<TransitionOpen>().duration = 0.14f;

    [HarmonyPostfix]
    [HarmonyPatch(typeof(OptionsMenuBehaviour), nameof(OptionsMenuBehaviour.Open))]
    public static void OptionsMenuBehaviourOpenPostfix(OptionsMenuBehaviour __instance)
    {
        if (LiquidGlassModPlugin.IsReactorLoaded) Utilities.HideCredits(__instance);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(OptionsMenuBehaviour), nameof(OptionsMenuBehaviour.OnDisable))]
    public static void OptionsMenuBehaviourOnDisablePostfix(OptionsMenuBehaviour __instance) 
    {
        if (LiquidGlassModPlugin.IsReactorLoaded) Utilities.RestoreCredits(__instance);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(CreateGameOptions), nameof(CreateGameOptions.Show))]
    public static void CreateGameOptionsShowPostfix(CreateGameOptions __instance) 
    {
        if (LiquidGlassModPlugin.IsReactorLoaded) Utilities.HideCredits(__instance);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(CreateGameOptions), nameof(CreateGameOptions.OnDisable))]
    public static void CreateGameOptionsOnDisablePostfix(CreateGameOptions __instance) 
    {
            if (LiquidGlassModPlugin.IsReactorLoaded) Utilities.RestoreCredits(__instance);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(HudManager), nameof(HudManager.Start))]
    public static void HudManagerStartPostfix(HudManager __instance)
    {
        if (__instance.GetComponentInChildren<LobbyInfoPane>(true) is LobbyInfoPane pane)
            Utilities.StyleLobby(pane);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(GameSettingMenu), nameof(GameSettingMenu.Start))]
    public static void GameSettingMenuStartPostfix(GameSettingMenu __instance)
    {
        var menu = __instance.transform;
        Utilities.StyleButtons(menu);
        Utilities.StyleBackdrop(menu);
        TabLens.Group([__instance.GamePresetsButton, __instance.GameSettingsButton, __instance.RoleSettingsButton], vertical: true);
        if (Utilities.ButtonFace(__instance.MenuDescriptionText.transform.parent.gameObject) is SpriteRenderer description)
            GlassPanel.Attach(description);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(OptionBehaviour), nameof(OptionBehaviour.SetUpFromData))]
    public static void OptionBehaviourSetUpFromDataPostfix(OptionBehaviour __instance)
    {
        Utilities.StyleOptions(__instance);
        if (__instance.TryCast<ToggleOption>() is ToggleOption toggle)
            Utilities.StyleSwitch(toggle);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(RoleOptionSetting), nameof(RoleOptionSetting.SetRole))]
    public static void RoleOptionSettingSetRolePostfix(RoleOptionSetting __instance) =>
        Utilities.StyleOptions(__instance);

    [HarmonyPostfix]
    [HarmonyPatch(typeof(ViewSettingsInfoPanel), nameof(ViewSettingsInfoPanel.SetMaskLayer))]
    public static void ViewSettingsInfoPanelSetMaskLayerPostfix(ViewSettingsInfoPanel __instance)
    {
        var label = __instance.labelBackground;
        if (label.color == Color.white)
            GlassPanel.Attach(label, frost: 1f);
        GlassPanel.Attach(__instance.background, frost: 1f);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(ViewSettingsInfoPanelRoleVariant), nameof(ViewSettingsInfoPanelRoleVariant.SetMaskLayer))]
    public static void ViewSettingsInfoPanelRoleVariantSetMaskLayerPostfix(
        ViewSettingsInfoPanelRoleVariant __instance) =>
        GlassPanel.Attach(__instance.chanceBackground, frost: 1f);

    [HarmonyPostfix]
    [HarmonyPatch(typeof(ViewSettingsInfoPanel), nameof(ViewSettingsInfoPanel.SetInfoCheckbox))]
    public static void ViewSettingsInfoPanelSetInfoCheckboxPostfix(ViewSettingsInfoPanel __instance, bool isOn)
    {
        __instance.checkMark.forceRenderingOff = true;
        __instance.checkMarkOff.forceRenderingOff = true;
        var track = __instance.background;
        track.size = BoolConfigOption.Size;
        BoolConfigOption.Draw(track.sharedMaterial, isOn ? 1f : 0f);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(LanguagePicker), nameof(LanguagePicker.SetupLanguageButtons))]
    public static void LanguagePickerSetupLanguageButtonsPostfix(LanguagePicker __instance)
    {
        foreach (var option in __instance.GetLangButtons())
            Utilities.StyleButton(option.Button);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(LanguageSetter), nameof(LanguageSetter.Start))]
    public static void LanguageSetterStartPostfix(LanguageSetter __instance)
    {
        var list = __instance.ButtonParent;
        Utilities.SoftenBackdrop(__instance.transform);
        GlassPanel.Attach(list.GetComponent<SpriteRenderer>(), list.transform);
        foreach (var row in __instance.AllButtons)
            Utilities.StyleRow(row.Button.GetComponent<ButtonRolloverHandler>());
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(OptionsMenuBehaviour), nameof(OptionsMenuBehaviour.Start))]
    public static void OptionsMenuBehaviourStartPostfix(OptionsMenuBehaviour __instance)
    {
        Utilities.SoftenBackdrop(__instance.transform);
        GlassPanel.Attach(__instance.Background, frost: 0.54f);

        var joystick = __instance.JoystickButton;
        var touch = __instance.TouchButton;
        var joystickParent = joystick.transform.parent;
        var touchParent = touch.transform.parent;
        var buttonSprite = joystick.sprite;
        foreach (var rollover in __instance.GetComponentsInChildren<ButtonRolloverHandler>(true))
        {
            var target = rollover.Target;
            if (!target || target.sprite != buttonSprite || target.size.x <= target.size.y)
                continue;

            var button = rollover.GetComponent<PassiveButton>();
            var node = button.transform;
            var face = button.TryGetComponent(out ToggleButtonBehaviour toggle) ? toggle.Background : target;
            if (node == joystickParent)
                face = joystick;
            else if (node == touchParent)
                face = touch;

            if (target != face)
                target.enabled = false;

            rollover.OverColor = Color.white;
            var control = GlassControl.Attach(button, face);
            control.toggle = toggle;
            control.modeButton = face == joystick || face == touch;
        }

        var tabs = new List<PassiveButton>();
        foreach (var tab in __instance.Tabs)
        {
            if (!tab.TryGetComponent(out GlassControl control))
                continue;

            control.tabContent = tab.Content;
            tabs.Add(tab.GetComponent<PassiveButton>());
        }

        TabLens.Group(tabs);
        foreach (var slider in __instance.GetComponentsInChildren<SlideBar>(true))
        {
            slider.GetComponent<ButtonRolloverHandler>().OverColor = Color.white;
            GlassControl.Attach(slider, slider.Dot);
        }
    }
}
