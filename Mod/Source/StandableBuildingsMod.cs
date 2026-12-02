using System;
using Verse;

namespace Lilly.StandableBuildings
{
    [StaticConstructorOnStartup]
    public static class StandableBuildingsMod
    {
        static StandableBuildingsMod()
        {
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
