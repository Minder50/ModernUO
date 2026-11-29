using ModernUO.Serialization;
using Server.Engines.Quests.MagicTreasure;

namespace Server.Items;

[SerializationGenerator(0, false)]
public partial class TreasureMapOrbChest : TreasureMapChest
{
    [Constructible]
    public TreasureMapOrbChest() : this(null, 6)
    {
    }

    public TreasureMapOrbChest(Mobile owner, int level, bool temporary = false) : base(owner, level, temporary, false)
    {
        DropItem(new OrbeMagica());
    }
}
