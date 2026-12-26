using DefensiveStances.Components;
using DefensiveStances.Domain;
using DefensiveStances.Utilities;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace DefensiveStances.Patches
{
    [HarmonyPatch(typeof(JobDriver_Wait), "CheckForAutoAttack")]
    internal static class Patch_JobDriver_Wait_CheckForAutoAttack
    {
        private static bool Prefix(JobDriver_Wait __instance)
        {
            Pawn pawn = __instance.pawn;
            if (pawn?.Drafted != true
                || pawn.CurJob?.def != JobDefOf.Wait_Combat
                || !DefensiveBehaviorUtility.CanApplyAutomaticBehavior(pawn))
            {
                return true;
            }

            DefensivePawnState state = DefensiveStancesGameComponent.Current?.GetPawnState(pawn, false);
            if (state?.mode != DefensiveBehaviorMode.SelfDefenseOnly)
            {
                return true;
            }

            DefensiveResponseJobFactory.TryRetaliateWhileHoldingDraftedPosition(pawn, state);
            return false;
        }
    }
}
