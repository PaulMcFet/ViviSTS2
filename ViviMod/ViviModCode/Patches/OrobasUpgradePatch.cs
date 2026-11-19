
using Godot;
using HarmonyLib;

using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

using ViviMod.ViviModCode.Relics;

namespace ViviMod.ViviModCode.Patches;

[HarmonyPatch(
    typeof(TouchOfOrobas),
    nameof(TouchOfOrobas.GetUpgradedStarterRelic))]
public static class OrobasUpgradePatch
{
    [HarmonyPrefix]
    public static bool Prefix(
        RelicModel starterRelic,
        ref RelicModel __result)
    {
        GD.Print("[ViviMod] Orobas upgrade lookup called.");

        // Only modify Vivi's starting relic upgrade.
        if (starterRelic.Id != ModelDb.Relic<BlackMageStaff>().Id)
        {
            return true;
        }

        GD.Print(
            "[ViviMod] Upgrading Black Mage Staff to Mace of Zeus."
        );

        // Tell Orobas to offer Mace of Zeus.
        __result = ModelDb.Relic<MaceOfZeus>().ToMutable();

        // Skip the original upgrade lookup.
        return false;
    }
}
