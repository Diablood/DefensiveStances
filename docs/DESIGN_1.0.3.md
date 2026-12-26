# Defensive Stances 1.0.3 drafted disengagement hotfix

## Problem

A pawn using **Self-defense only** remembered its last direct aggressor for the normal retaliation window. If the player drafted the pawn, retreated and later undrafted it after the enemy had stopped pursuing, the remembered aggressor could still be considered valid and the pawn could return to combat automatically.

## Rule

Drafting is an explicit manual takeover. It closes the current automatic self-defense incident by clearing the remembered aggressor immediately.

After undrafting, ordinary work resumes unless a hostile directly attacks the pawn again. A new direct attack records a new aggressor through the existing ranged, melee and damage hooks.

## Scope

This hotfix does not change safe-area evacuation, global emergency evacuation or the handling of downed targets introduced in 1.0.2.

## Drafted retaliation update (1.0.12, superseded by 1.0.13)

Direct attacks received after drafting now open a new incident. While in `Wait_Combat`, the pawn may retaliate using attack verbs against that aggressor only, without starting a movement or pursuit job. Adjacent melee retaliation remains possible with fire-at-will disabled; ranged retaliation requires fire-at-will and a hittable target from the current position. Manual movement/attack jobs do not pass through this override.

Both drafting and undrafting clear the incident. The automatic job factory still refuses drafted pawns, so attacks received while holding a drafted position cannot turn into pursuit jobs after undrafting. Existing serialized fields remain unchanged.

## Vanilla drafted combat restoration (1.0.13)

The 1.0.12 override was a regression: doctrines are only intended for undrafted pawns. Remove the `JobDriver_Wait.CheckForAutoAttack` Harmony patch and the drafted-only retaliation helper entirely. Drafted automatic targeting and attacks must run through vanilla, without a direct-aggressor filter. Explicitly bypass the configurable-hostility-response patch for drafted pawns and ignore incoming attacks for custom aggression tracking while drafted.

Keep the incident cleanup on both drafting and undrafting, and keep the undrafted job factory's drafted guard. No serialized field or stored doctrine changes are required; existing saves retain their choices for use after undrafting.
