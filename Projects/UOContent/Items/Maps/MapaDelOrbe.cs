using ModernUO.Serialization;

namespace Server.Items;

[SerializationGenerator(0, false)]
public partial class MapaDelOrbe : TreasureMap
{
    [Constructible]
    public MapaDelOrbe() : base(6, Map.Felucca)
    {
        Name = "Mapa del Orbe";
    }

    protected override TreasureMapChest CreateTreasureMapChest(Mobile owner, bool temporary) =>
        new TreasureMapOrbChest(owner, Level, temporary);

    public override void OnSingleClick(Mobile from) => LabelTo(from, Name);
}
