using System;
using HarmonyLib;
using Verse;

namespace Lilly.StandableBuildings
{
    [StaticConstructorOnStartup]
    public static class StandableBuildingsMod
    {
        static StandableBuildingsMod()
        {
            // Keep a Harmony owner ID for this mod. Defs are adjusted after they are loaded.
            var harmony = new Harmony("Lilly.StandableBuildings");
            harmony.PatchAll();

            int changed = 0;
            foreach (ThingDef def in DefDatabase<ThingDef>.AllDefsListForReading)
            {
                if (def.thingClass == null || !typeof(Building).IsAssignableFrom(def.thingClass))
                    continue;

                if (def.passability != Traversability.PassThroughOnly)
                    continue;

                def.passability = Traversability.Standable;
                changed++;
            }

            Log.Message("[Lilly.StandableBuildings] Changed " + changed + " building defs from PassThroughOnly to Standable.");
        }
    }
}
