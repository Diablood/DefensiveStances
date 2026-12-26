using DefensiveStances.Domain;
using RimWorld;
using Verse;
using Verse.AI;

namespace DefensiveStances.Utilities
{
    internal static class DefensiveResponseJobFactory
    {
        internal static void TryRetaliateWhileHoldingDraftedPosition(Pawn pawn, DefensivePawnState state)
        {
            if (!DefensiveBehaviorUtility.CanApplyAutomaticBehavior(pawn)
                || !pawn.Drafted
                || pawn.CurJob?.def != JobDefOf.Wait_Combat
                || pawn.Downed
                || !pawn.kindDef.canMeleeAttack
                || pawn.WorkTagIsDisabled(WorkTags.Violent)
                || pawn.stances == null
                || pawn.stances.FullBodyBusy
                || PawnUtility.IsCarryingPawn(pawn))
            {
                return;
            }

            Thing aggressor;
            if (!state.TryGetRecentAggressor(pawn, out aggressor))
            {
                return;
            }

            // Attack with verbs only: never replace a player order or start a pursuit job.
            // Drafted pawns follow player positioning, independently of allowed-area limits.
            if (pawn.CanReachImmediate(aggressor, PathEndMode.Touch))
            {
                pawn.meleeVerbs?.TryMeleeAttack(aggressor);
                return;
            }

            if (pawn.CurJob.canUseRangedWeapon != true || pawn.drafter?.FireAtWill != true)
            {
                return;
            }

            Verb verb = pawn.TryGetAttackVerb(aggressor, !pawn.IsColonist);
            if (verb != null
                && !verb.IsMeleeAttack
                && !verb.ApparelPreventsShooting()
                && verb.CanHitTarget(aggressor))
            {
                pawn.TryStartAttack(aggressor);
            }
        }

        internal static Job TryCreateSelfDefenseJob(Pawn pawn, DefensivePawnState state)
        {
            if (pawn.Drafted)
            {
                state.ClearAggression();
                return null;
            }

            if (pawn.WorkTagIsDisabled(WorkTags.Violent))
            {
                return null;
            }

            Thing aggressor;
            if (!state.TryGetRecentAggressor(pawn, out aggressor))
            {
                return null;
            }

            Verb verb = pawn.TryGetAttackVerb(aggressor, !pawn.IsColonist);
            if (verb == null)
            {
                return null;
            }

            bool aggressorInsideAllowedArea = IsInsideVanillaAllowedArea(pawn, aggressor);

            if (verb.IsMeleeAttack)
            {
                if (!aggressorInsideAllowedArea)
                {
                    return null;
                }

                return JobMaker.MakeJob(JobDefOf.AttackMelee, aggressor);
            }

            if (pawn.CanReachImmediate(aggressor, PathEndMode.Touch) && aggressorInsideAllowedArea)
            {
                return JobMaker.MakeJob(JobDefOf.AttackMelee, aggressor);
            }

            if (verb.ApparelPreventsShooting() || !verb.CanHitTarget(aggressor))
            {
                return null;
            }

            Job job = JobMaker.MakeJob(JobDefOf.AttackStatic, aggressor);
            job.maxNumStaticAttacks = 2;
            job.expiryInterval = 600;
            job.endIfCantShootTargetFromCurPos = true;
            return job;
        }

        private static bool IsInsideVanillaAllowedArea(Pawn pawn, Thing target)
        {
            Area allowedArea = pawn?.playerSettings?.AreaRestrictionInPawnCurrentMap;
            if (allowedArea == null)
            {
                return true;
            }

            return target != null
                && target.Spawned
                && target.Map == pawn.Map
                && target.Position.IsValid
                && target.Position.InBounds(pawn.Map)
                && allowedArea[target.Position];
        }
    }
}
