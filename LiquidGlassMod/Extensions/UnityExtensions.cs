using UnityEngine;
using Object = UnityEngine.Object;

namespace LiquidGlassMod.Extensions;

public static class UnityExtensions
{
    public static T DontUnload<T>(this T obj) where T : Object
    {
        obj.hideFlags |= HideFlags.DontUnloadUnusedAsset;
        return obj;
    }
}