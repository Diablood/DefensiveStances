using DefensiveStances.Components;
using HarmonyLib;
using RimWorld;

namespace DefensiveStances.Patches
{
    [HarmonyPatch(typeof(Pawn_DraftController), nameof(Pawn_DraftController.Drafted), MethodType.Setter)]
    internal static class Patch_Pawn_DraftController_Drafted
    {
        private static void Postfix(Pawn_DraftController __instance)
        {
            DefensiveStancesGameComponent component = DefensiveStancesGameComponent.Current;
            // Both transitions close the automatic incident. Drafted combat belongs to vanilla,
            // and undrafting must not resume a pursuit remembered before manual control.
            component?.GetPawnState(__instance.pawn, false)?.ClearAggression();
            if (__instance.Drafted)
            {
                return;
            }

            component?.NotifyPawnUndrafted(__instance.pawn);
        }
    }
}
