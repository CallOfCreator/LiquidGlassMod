using System.Reflection;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using LiquidGlassMod.Extensions;
using UnityEngine;

namespace LiquidGlassMod;

public static class AssetLoader
{
    public static AssetBundle? Bundle { get; private set; } 
    public static Shader? LiquidGlassShader { get; private set; } 
    public static Sprite? Nebula { get; private set; }
    
    public static void LoadAssets(string bundleName)
    {
        if (Bundle != null) return;
        string suffix = OperatingSystem.IsAndroid() ? "android" : "win";
        suffix = OperatingSystem.IsIOS() ? "ios" : suffix;
        string fileName = $"{bundleName}-{suffix}.bundle";
        
        Assembly assembly = Assembly.GetExecutingAssembly();
        
        string? resource = assembly.GetManifestResourceNames()
                               .FirstOrDefault(n => n.Equals(fileName, StringComparison.OrdinalIgnoreCase))
                           ?? assembly.GetManifestResourceNames()
                               .FirstOrDefault(n => n.EndsWith("." + fileName, StringComparison.OrdinalIgnoreCase));
        
        using Stream stream = assembly.GetManifestResourceStream(resource)!;
        using var ms = new MemoryStream();
        stream.CopyTo(ms);
        byte[] data = ms.ToArray();

        AssetBundle? bundle = AssetBundle.LoadFromMemory((Il2CppStructArray<byte>) data);
        LiquidGlassShader = bundle.LoadAsset<Shader>("LiquidGlass.shader")?.DontUnload();
        Nebula =  bundle.LoadAsset<Sprite>("Nebula.png")?.DontUnload();
        Bundle = bundle;
    }
}
