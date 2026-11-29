using System.Collections.Generic;
using Verse;

namespace ShamblerArms
{
    /// <summary>
    /// Per-save state. keepGear defaults to true so saves from before this component keep the old
    /// behaviour; new games switch it off and drop items like vanilla.
    /// </summary>
    public class ShamblerArmsGameComponent : GameComponent
    {
        public bool keepGear = true;

        /// <summary>Primary weapon each pawn dropped when it died or went down, for its shambler to pick up.</summary>
        private Dictionary<Pawn, ThingWithComps> droppedWeapons = new Dictionary<Pawn, ThingWithComps>();
        private List<Pawn> tmpPawns;
        private List<ThingWithComps> tmpWeapons;

        public ShamblerArmsGameComponent(Game game)
        {
        }

        public static ShamblerArmsGameComponent Instance => Current.Game?.GetComponent<ShamblerArmsGameComponent>();

        public static bool KeepGearActive => ShamblerArmsMod.OwnKeepGearActive && Instance?.keepGear == true;

        public override void StartedNewGame() => keepGear = false;

        public void RememberDroppedWeapon(Pawn pawn, ThingWithComps weapon) => droppedWeapons[pawn] = weapon;

        public void Forget(Pawn pawn) => droppedWeapons.Remove(pawn);

        public ThingWithComps DroppedWeaponOf(Pawn pawn) =>
            droppedWeapons.TryGetValue(pawn, out ThingWithComps weapon) ? weapon : null;

        public override void ExposeData()
        {
            if (Scribe.mode == LoadSaveMode.Saving)
                droppedWeapons.RemoveAll(kv => kv.Key == null || kv.Key.Discarded || kv.Value == null || kv.Value.Destroyed);

            Scribe_Values.Look(ref keepGear, "keepGear", true, forceSave: true);
            Scribe_Collections.Look(ref droppedWeapons, "droppedWeapons", LookMode.Reference, LookMode.Reference, ref tmpPawns, ref tmpWeapons);

            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (droppedWeapons == null)
                    droppedWeapons = new Dictionary<Pawn, ThingWithComps>();
                droppedWeapons.RemoveAll(kv => kv.Value == null || kv.Value.Destroyed);
            }
        }
    }
}
