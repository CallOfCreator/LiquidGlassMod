using HarmonyLib;
using LiquidGlassMod.Components;
using TMPro;
using UnityEngine;

namespace LiquidGlassMod.Patches;

[HarmonyPatch]
public static class MainMenuPatches
{
    [HarmonyPostfix]
    [HarmonyPatch(typeof(MainMenuManager), nameof(MainMenuManager.Start))]
    public static void MainMenuManagerStartPostfix(MainMenuManager __instance)
    {
        Utilities.AddNebula();
        Utilities.StyleMainMenu(__instance);
        Utilities.StyleButtons(__instance.mainMenuUI.transform);
        var create = __instance.createGameScreen;
        Utilities.StyleOnlineLabels(create.transform);
        TabLens.Group(create.tabButtons);
        Utilities.StyleField(__instance.entercodeField);
        Utilities.StyleField(__instance.redeemcodeField);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(ConfirmCreatePopUp), nameof(ConfirmCreatePopUp.OnEnable))]
    public static void ConfirmCreatePopUpOnEnablePostfix(ConfirmCreatePopUp __instance) =>
        Utilities.StyleConfirmation(__instance);

    [HarmonyPostfix]
    [HarmonyPatch(typeof(StatsPopup), nameof(StatsPopup.OnEnable))]
    public static void StatsPopupOnEnablePostfix(StatsPopup __instance)
    {
        Utilities.StyleRows(__instance.transform);
        foreach (var face in __instance.GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (face.drawMode == SpriteDrawMode.Sliced && face.TryGetComponent<PassiveButton>(out _))
                GlassPanel.Attach(face, frost: 0.82f);
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(HowToPlayScene), nameof(HowToPlayScene.Start))]
    public static void HowToPlaySceneStartPostfix(HowToPlayScene __instance)
    {
        Utilities.AddNebula();
        Utilities.StyleRows(__instance.startPage.transform);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(HowToPlayScene), nameof(HowToPlayScene.OpenRolesSelectionMenu))]
    public static void HowToPlaySceneOpenRolesSelectionMenuPostfix(HowToPlayScene __instance)
    {
        foreach (var role in __instance.roleButtons)
            Utilities.StyleRole(role);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(DisconnectPopup), nameof(DisconnectPopup.SetText))]
    public static void DisconnectPopupSetTextPostfix(DisconnectPopup __instance)
    {
        if (LiquidGlassModPlugin.IsReactorLoaded) Utilities.HideCredits(__instance);
        Utilities.StyleAlert(__instance.transform);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(DisconnectPopup), nameof(DisconnectPopup.OnDisable))]
    public static void DisconnectPopupOnDisablePostfix(DisconnectPopup __instance) 
    {
            if (LiquidGlassModPlugin.IsReactorLoaded) Utilities.RestoreCredits(__instance);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(GenericPopup), nameof(GenericPopup.Show))]
    public static void GenericPopupShowPostfix(GenericPopup __instance)
    {
        var root = __instance.transform;
        var frame = root.Find("Background");
        frame.localScale = Vector3.one;
        Utilities.StylePopup(root, frame.GetComponent<SpriteRenderer>());
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(DialogueBox), nameof(DialogueBox.Show))]
    public static void DialogueBoxShowPostfix(DialogueBox __instance) =>
        Utilities.StylePopup(__instance.transform, __instance.GetComponentInChildren<SpriteRenderer>(true));

    [HarmonyPostfix]
    [HarmonyPatch(typeof(PopupDialog), nameof(PopupDialog.Start))]
    public static void PopupDialogStartPostfix(PopupDialog __instance)
    {
        __instance.GetComponentInChildren<PassiveButton>().transform.localPosition += Vector3.forward;
        foreach (var label in __instance.GetComponentsInChildren<TextMeshPro>())
            label.transform.localPosition += Vector3.back * 0.12f;
        Utilities.StylePopup(__instance.transform, __instance.GetComponent<SpriteRenderer>());
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(WaitForHostPopup), nameof(WaitForHostPopup.Show))]
    public static void WaitForHostPopupShowPostfix(WaitForHostPopup __instance)
    {
        var content = __instance.Content;
        if (content.TryGetComponent(out SpriteRenderer background))
            Utilities.StylePopup(content.transform, background);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(ServerDropdown), nameof(ServerDropdown.FillServerOptions))]
    public static void ServerDropdownFillServerOptionsPostfix(ServerDropdown __instance) =>
        Utilities.LayoutRegions(__instance);

    [HarmonyPostfix]
    [HarmonyPatch(typeof(GameDiscovery), nameof(GameDiscovery.Start))]
    public static void GameDiscoveryStartPostfix(GameDiscovery __instance)
    {
        Utilities.AddNebula();
        GlassPanel.Attach(__instance.GetComponentInChildren<SpriteRenderer>(), frost: 0.35f);
        __instance.gameObject.AddComponent<MenuReveal>();
        var scene = __instance.gameObject.scene;
        foreach (var link in UnityEngine.Object.FindObjectsOfType<SceneChanger>(true))
        {
            if (link.gameObject.scene != scene || !link.TryGetComponent(out ButtonRolloverHandler rollover))
                continue;

            Utilities.StyleRow(rollover);

            if (link.TryGetComponent(out AspectPosition back))
            {
                back.DistanceFromEdge += Vector3.up * 0.2f;
                back.AdjustPosition();
            }
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(JoinGameButton), nameof(JoinGameButton.Start))]
    public static void JoinGameButtonStartPostfix(JoinGameButton __instance)
    {
        if (__instance.TryGetComponent(out ButtonRolloverHandler rollover))
            Utilities.StyleRow(rollover);
    }
}
