using SeLib.API;

namespace SeLib.Core;

internal static class RoR2PluginManager
{
    public static void Register<T>(BaseRoR2Plugin<T> plugin) where T : BaseRoR2Plugin<T>
    {
    }
}