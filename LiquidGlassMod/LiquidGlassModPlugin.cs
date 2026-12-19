using System.Runtime.CompilerServices;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using LiquidGlassMod.Components;
using Reactor;
using Reactor.Utilities;

namespace LiquidGlassMod;

[BepInAutoPlugin("com.callofcreator.liquidglass", "Liquid Glass Mod", "1.0.0")]
[BepInProcess("Among Us.exe")]
[BepInDependency(ReactorPlugin.Id, BepInDependency.DependencyFlags.SoftDependency)]
public partial class LiquidGlassModPlugin : BasePlugin
{
    public Harmony Harmony { get; } = new(Id);
    public static bool IsReactorLoaded { get; private set; }

    public override void Load()
    {
        ClassInjector.RegisterTypeInIl2Cpp<BubbleReveal>();
        ClassInjector.RegisterTypeInIl2Cpp<GlassControl>();
        ClassInjector.RegisterTypeInIl2Cpp<GlassPanel>();
        ClassInjector.RegisterTypeInIl2Cpp<MenuReveal>();
        ClassInjector.RegisterTypeInIl2Cpp<TabLens>();
        
        Harmony.PatchAll();
        IsReactorLoaded = IL2CPPChainloader.Instance.Plugins.ContainsKey("gg.reactor.api");
        if (IsReactorLoaded) RegisterReactorCredits();
        AssetLoader.LoadAssets("liquidglass");
    }

    public override bool Unload()
    {
        Harmony.UnpatchSelf();
        return base.Unload();
    }
    
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void RegisterReactorCredits()
    {
        ReactorCredits.Register<LiquidGlassModPlugin>(ReactorCredits.AlwaysShow);
    }
}
