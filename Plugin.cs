using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

[BepInPlugin(PluginGUID, PluginName, PluginVersion)]
[MycoMod(null, ModFlags.IsClientSide)]
public class SparrohPlugin : BaseUnityPlugin
{
    public const string PluginGUID = "sparroh.pressurecookerfix";
    public const string PluginName = "PressureCookerFix";
    public const string PluginVersion = "1.0.0";

    internal static new ManualLogSource Logger;

    private void Awake()
    {
        Logger = base.Logger;
        var harmony = new Harmony(PluginGUID);
        harmony.PatchAll(typeof(GlobblerPatches));
        Logger.LogInfo($"{PluginName} loaded successfully.");
    }
}

public static class GlobblerPatches
{
    [HarmonyPatch(typeof(Globbler), "OverrideHoldReload")]
    [HarmonyPrefix]
    public static void OverrideHoldReload_Prefix(Globbler __instance, ref bool __result)
    {
        if (__instance.GlobblerData.chargeTimePerAmmo > 0f && __instance.WantsToFire)
        {
            __result = true;
        }
    }

    [HarmonyPatch(typeof(Gun), "OnReloadPerformed")]
    [HarmonyPrefix]
    public static bool OnReloadPerformed_Prefix(Gun __instance, object context)
    {
        if (__instance is Globbler globbler && globbler.GlobblerData.chargeTimePerAmmo > 0f && globbler.WantsToFire)
        {
            return false;
        }
        return true;
    }
}
