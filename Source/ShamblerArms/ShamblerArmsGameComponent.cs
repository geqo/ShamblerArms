using System;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace ShamblerArms
{
    /// <summary>
    /// Per-save state. keepGear is on for saves made with earlier versions of the mod (no component
    /// in the save yet), off for new games and for saves this mod is added to.
    /// </summary>
    public class ShamblerArmsGameComponent : GameComponent
    {
        public bool keepGear;

        /// <summary>Primary weapon each pawn dropped when it died or went down, for its shambler to pick up.</summary>
        private Dictionary<Pawn, ThingWithComps> droppedWeapons = new Dictionary<Pawn, ThingWithComps>();
        private List<Pawn> tmpPawns;
        private List<ThingWithComps> tmpWeapons;

        /// <summary>
        /// While a save is loading (LoadingVars) the game is constructed after its meta header is read,
        /// so the header tells whether the save was made with this mod.
        /// </summary>
        public ShamblerArmsGameComponent(Game game)
        {
            keepGear = Scribe.mode == LoadSaveMode.LoadingVars && SavedWithThisMod();
        }

        private static bool SavedWithThisMod()
        {
            List<string> ids = ScribeMetaHeaderUtility.loadedModIdsList;
            string local = ShamblerArmsMod.PackageIdNonUnique;
            string steam = local + ModMetaData.SteamModPostfix;
            return ids != null && ids.Any(id =>
                string.Equals(id, local, StringComparison.OrdinalIgnoreCase)
                || string.Equals(id, steam, StringComparison.OrdinalIgnoreCase));
        }

        public static ShamblerArmsGameComponent Instance => Current.Game?.GetComponent<ShamblerArmsGameComponent>();

        public static bool KeepGearActive => ShamblerArmsMod.OwnKeepGearActive && Instance?.keepGear == true;

        public override void StartedNewGame() => keepGear = false;

        public void RememberDroppedWeapon(Pawn pawn, ThingWithComps weapon) => droppedWeapons[pawn] = weapon;

        public void Notify_Equipped(Pawn pawn, ThingWithComps weapon)
        {
            droppedWeapons.Remove(pawn);
            droppedWeapons.RemoveAll(kv => kv.Value == weapon);
        }

        public ThingWithComps DroppedWeaponOf(Pawn pawn) =>
            droppedWeapons.TryGetValue(pawn, out ThingWithComps weapon) ? weapon : null;

        public override void ExposeData()
        {
            if (Scribe.mode == LoadSaveMode.Saving)
                droppedWeapons.RemoveAll(kv => kv.Key == null || kv.Key.Discarded || kv.Value == null || kv.Value.Destroyed);

            Scribe_Values.Look(ref keepGear, "keepGear", true, forceSave: true);
            Scribe_Collections.Look(ref droppedWeapons, "droppedWeapons", LookMode.Reference, LookMode.Reference, ref tmpPawns, ref tmpWeapons, saveDestroyedKeys: true);

            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (droppedWeapons == null)
                    droppedWeapons = new Dictionary<Pawn, ThingWithComps>();
                droppedWeapons.RemoveAll(kv => kv.Value == null || kv.Value.Destroyed);
            }
        }
    }
}
