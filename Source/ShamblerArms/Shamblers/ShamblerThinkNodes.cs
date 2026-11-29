using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace ShamblerArms
{
    public class ThinkNode_ConditionalShamblerTier : ThinkNode_Conditional
    {
        public ShamblerTier minTier = ShamblerTier.Tactician;
        public ShamblerTier maxTier = ShamblerTier.Tactician;

        public override ThinkNode DeepCopy(bool resolve = true)
        {
            var copy = (ThinkNode_ConditionalShamblerTier)base.DeepCopy(resolve);
            copy.minTier = minTier;
            copy.maxTier = maxTier;
            return copy;
        }

        protected override bool Satisfied(Pawn pawn)
        {
            ShamblerTier tier = ShamblerIntellect.TierOf(pawn);
            return tier >= minTier && tier <= maxTier;
        }
    }

    /// <summary>
    /// Picks up the best weapon it can see nearby — not the closest one, so a shambler doesn't
    /// grab a sword and then walk on to the SMG next to it. Ranged beats melee; ties go to the closer.
    /// Radius = setting × sight (no eyes, no pickup). Needs enough working hands for the weapon.
    /// With ownWeaponOnly, considers only the weapon the pawn dropped when it died or went down.
    /// </summary>
    public class JobGiver_ShamblerPickUpWeapon : ThinkNode_JobGiver
    {
        public bool ownWeaponOnly;

        public override ThinkNode DeepCopy(bool resolve = true)
        {
            var copy = (JobGiver_ShamblerPickUpWeapon)base.DeepCopy(resolve);
            copy.ownWeaponOnly = ownWeaponOnly;
            return copy;
        }

        protected override Job TryGiveJob(Pawn pawn)
        {
            if (pawn.equipment == null || !pawn.Spawned || pawn.Downed)
                return null;
            if (!pawn.health.capacities.CapableOf(PawnCapacityDefOf.Manipulation))
                return null;

            ShamblerTier tier = ShamblerIntellect.TierOf(pawn);
            int currentScore = Score(pawn, pawn.equipment.Primary?.def, tier);
            if (currentScore >= 2)
                return null; // already has a usable gun

            float radius = ShamblerArmsMod.Settings.pickupRadius * ShamblerBody.SightFactor(pawn);
            if (radius < 1f)
                return null;
            float radiusSq = radius * radius;

            bool playerOwned = pawn.Faction == Faction.OfPlayer;
            if (ownWeaponOnly)
                return OwnWeaponJob(pawn, tier, currentScore, radiusSq, playerOwned);

            Thing best = null;
            int bestScore = currentScore;
            float bestDistSq = float.MaxValue;

            List<Thing> weapons = pawn.Map.listerThings.ThingsInGroup(ThingRequestGroup.Weapon);
            for (int i = 0; i < weapons.Count; i++)
            {
                Thing t = weapons[i];
                float distSq = (t.Position - pawn.Position).LengthHorizontalSquared;
                if (distSq > radiusSq)
                    continue;
                int score = Score(pawn, t.def, tier);
                if (score <= currentScore || score < bestScore || (score == bestScore && distSq >= bestDistSq))
                    continue;
                if (t.IsBurning()
                    || t.IsForbidden(pawn)
                    || (playerOwned && t.IsInAnyStorage()) // don't raid the colony's armory
                    || !EquipmentUtility.CanEquip(t, pawn)
                    || !pawn.CanReserve(t)
                    || !pawn.CanReach(t, PathEndMode.OnCell, Danger.Deadly))
                    continue;
                best = t;
                bestScore = score;
                bestDistSq = distSq;
            }
            return best == null ? null : EquipJob(best);
        }

        /// <summary>The dropped weapon is forbidden by vanilla; it's the shambler's own, so that doesn't stop it.</summary>
        private static Job OwnWeaponJob(Pawn pawn, ShamblerTier tier, int currentScore, float radiusSq, bool playerOwned)
        {
            ThingWithComps weapon = ShamblerArmsGameComponent.Instance?.DroppedWeaponOf(pawn);
            if (weapon == null || !weapon.Spawned || weapon.Map != pawn.Map)
                return null;
            if ((weapon.Position - pawn.Position).LengthHorizontalSquared > radiusSq)
                return null;
            if (Score(pawn, weapon.def, tier) <= currentScore)
                return null;
            if (weapon.IsBurning()
                || (playerOwned && weapon.IsInAnyStorage())
                || !EquipmentUtility.CanEquip(weapon, pawn)
                || !pawn.CanReserve(weapon)
                || !pawn.CanReach(weapon, PathEndMode.OnCell, Danger.Deadly))
                return null;
            Job job = EquipJob(weapon);
            job.ignoreForbidden = true;
            return job;
        }

        private static Job EquipJob(Thing weapon)
        {
            Job job = JobMaker.MakeJob(JobDefOf.Equip, weapon);
            job.expiryInterval = 600; // shamblers are slow
            job.checkOverrideOnExpire = true;
            return job;
        }

        private static int Score(Pawn pawn, ThingDef def, ShamblerTier tier)
        {
            if (def == null || !ShamblerIntellect.CanWield(pawn, tier, def))
                return 0;
            return def.IsRangedWeapon ? 2 : 1;
        }
    }
}
