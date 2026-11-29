using UnityEngine;
using Verse;

namespace ShamblerArms
{
    public class ShamblerArmsSettings : ModSettings
    {
        // Item keeping (ignored while Non Uno Pinata is active).
        public bool keepEquipmentOnDeath = true;
        public bool keepInventoryOnDeath = true;
        public bool keepEquipmentOnDowned = true;
        public bool keepInventoryOnDowned = true;

        // Shambler intellect: each new shambler gets level ± spread, clamped to 0..1.
        public float intellectLevel = 0.5f;
        public float intellectSpread = 0.25f;

        // Tacticians look for weapons within this many cells, scaled by sight.
        public float pickupRadius = 6f;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref keepEquipmentOnDeath, "keepEquipmentOnDeath", true);
            Scribe_Values.Look(ref keepInventoryOnDeath, "keepInventoryOnDeath", true);
            Scribe_Values.Look(ref keepEquipmentOnDowned, "keepEquipmentOnDowned", true);
            Scribe_Values.Look(ref keepInventoryOnDowned, "keepInventoryOnDowned", true);
            Scribe_Values.Look(ref intellectLevel, "intellectLevel", 0.5f);
            Scribe_Values.Look(ref intellectSpread, "intellectSpread", 0.25f);
            Scribe_Values.Look(ref pickupRadius, "pickupRadius", 6f);
        }

        public void DoWindowContents(Rect inRect)
        {
            var list = new Listing_Standard();
            list.Begin(inRect);

            Text.Font = GameFont.Medium;
            list.Label("ShamblerArms_KeepGearHeader".Translate());
            Text.Font = GameFont.Small;

            if (ShamblerArmsMod.OwnKeepGearActive)
            {
                ShamblerArmsGameComponent game = Current.ProgramState == ProgramState.Playing ? ShamblerArmsGameComponent.Instance : null;
                if (game != null)
                    list.CheckboxLabeled("ShamblerArms_KeepGearThisSave".Translate(), ref game.keepGear, "ShamblerArms_KeepGearThisSaveTip".Translate());
                else
                    list.Label("ShamblerArms_KeepGearPerSave".Translate());
                list.Label("ShamblerArms_KeepGearDetails".Translate());
                list.CheckboxLabeled("ShamblerArms_KeepEquipmentOnDeath".Translate(), ref keepEquipmentOnDeath);
                list.CheckboxLabeled("ShamblerArms_KeepInventoryOnDeath".Translate(), ref keepInventoryOnDeath);
                list.CheckboxLabeled("ShamblerArms_KeepEquipmentOnDowned".Translate(), ref keepEquipmentOnDowned);
                list.CheckboxLabeled("ShamblerArms_KeepInventoryOnDowned".Translate(), ref keepInventoryOnDowned);
            }
            else
            {
                list.Label("ShamblerArms_NonUnoPinataActive".Translate());
            }

            list.GapLine();
            Text.Font = GameFont.Medium;
            list.Label("ShamblerArms_IntellectHeader".Translate());
            Text.Font = GameFont.Small;

            if (!ModsConfig.AnomalyActive)
                list.Label("ShamblerArms_NoAnomaly".Translate());

            intellectLevel = list.SliderLabeled(
                "ShamblerArms_IntellectLevel".Translate(intellectLevel.ToStringPercent()),
                intellectLevel, 0f, 1f, 0.5f, "ShamblerArms_IntellectLevelTip".Translate());
            intellectSpread = list.SliderLabeled(
                "ShamblerArms_IntellectSpread".Translate(intellectSpread.ToStringPercent()),
                intellectSpread, 0f, 0.5f, 0.5f, "ShamblerArms_IntellectSpreadTip".Translate());

            float lo = Mathf.Clamp01(intellectLevel - intellectSpread);
            float hi = Mathf.Clamp01(intellectLevel + intellectSpread);
            list.Label("ShamblerArms_IntellectRange".Translate(lo.ToStringPercent(), hi.ToStringPercent()));
            list.Label("ShamblerArms_TierHelp".Translate());

            list.Gap();
            pickupRadius = Mathf.Round(list.SliderLabeled(
                "ShamblerArms_PickupRadius".Translate(pickupRadius.ToString("0")),
                pickupRadius, 2f, 12f, 0.5f, "ShamblerArms_PickupRadiusTip".Translate()));
            list.Label("ShamblerArms_HandsHelp".Translate());

            list.End();
        }
    }
}
