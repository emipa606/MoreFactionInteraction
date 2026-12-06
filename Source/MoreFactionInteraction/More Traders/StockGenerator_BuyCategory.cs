using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace MoreFactionInteraction;

public class StockGenerator_BuyCategory : StockGenerator
{
    private const float maxValuePerUnit = 1000f;
    public ThingCategoryDef thingCategoryDef;

    public override bool HandlesThingDef(ThingDef thingDef)
    {
        return thingCategoryDef.DescendantThingDefs.Contains(thingDef)
               && thingDef.tradeability != Tradeability.None
               && thingDef.BaseMarketValue / thingDef.VolumePerUnit < maxValuePerUnit;
    }

    public override IEnumerable<Thing> GenerateThings(PlanetTile forTile, Faction faction = null)
    {
        yield break;
    }
}