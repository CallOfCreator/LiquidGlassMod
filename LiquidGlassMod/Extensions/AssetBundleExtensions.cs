using Il2CppInterop.Runtime;
using UnityEngine;

namespace LiquidGlassMod.Extensions;

public static class AssetBundleExtensions
{
    public static T? LoadAsset<T>(this AssetBundle bundle, string name) where T : UnityEngine.Object
    {
        UnityEngine.Object? obj = bundle.LoadAsset(name, Il2CppType.Of<T>());
        return obj == null ? null : obj.TryCast<T>();
    }
}