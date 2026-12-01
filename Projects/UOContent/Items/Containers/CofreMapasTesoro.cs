using System;
using ModernUO.Serialization;

namespace Server.Items;

[Flippable(0xE41, 0xE40)]
[SerializationGenerator(0, false)]
public partial class CofreMapasTesoro : LockableContainer
{
    [SerializableField(0)]
    [DeserializeTimer(nameof(DeserializeRespawnTimer))]
    private Timer _respawnTimer;

    [Constructible]
    public CofreMapasTesoro() : base(0xE41)
    {
        Movable = false;
        Locked = true;
        RequiredSkill = 95;
        LockLevel = 85;
        MaxLockLevel = 105;
        TrapType = TrapType.None;

        DropTreasureMap();
    }

    public override string DefaultName => "a treasure map chest";

    public override bool IsDecoContainer => false;

    private void DeserializeRespawnTimer(TimeSpan delay) => Timer.DelayCall(delay, RespawnTreasureMap);

    public override void OnItemRemoved(Item item)
    {
        base.OnItemRemoved(item);

        if (item is TreasureMap && !HasTreasureMap())
        {
            _respawnTimer?.Stop();
            _respawnTimer = Timer.DelayCall(TimeSpan.FromMinutes(30), RespawnTreasureMap);
        }
    }

    public override void OnAfterDelete()
    {
        base.OnAfterDelete();

        _respawnTimer?.Stop();
        _respawnTimer = null;
    }

    private bool HasTreasureMap()
    {
        foreach (var item in Items)
        {
            if (item is TreasureMap)
            {
                return true;
            }
        }

        return false;
    }

    private void RespawnTreasureMap()
    {
        _respawnTimer = null;

        if (Deleted || HasTreasureMap())
        {
            return;
        }

        DropTreasureMap();
        Locked = true;
    }

    private void DropTreasureMap()
    {
        DropItem(Utility.Random(2) == 0 ? new TreasureMap(6, Map.Felucca) : new MapaDelOrbe());
    }
}
