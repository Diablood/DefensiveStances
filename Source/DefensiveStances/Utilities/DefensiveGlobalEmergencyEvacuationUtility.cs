using Verse;

namespace DefensiveStances.Utilities
{
    internal static class DefensiveGlobalEmergencyEvacuationUtility
    {
        internal static bool IsControllablePawn(Pawn pawn)
        {
            return DefensiveBehaviorUtility.CanApplyAutomaticBehavior(pawn);
        }
    }
}
