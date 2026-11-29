using System.Reflection;
using Server;
using Server.Engines.Quests.MagicTreasure;
using Server.Items;
using Xunit;

namespace UOContent.Tests;

[Collection("Sequential UOContent Tests")]
public class TreasureMapOrbChestTests
{
    [Fact]
    public void MapaDelOrbe_CreatesLevelSixFeluccaMapWithOnlyTheOrbInItsChest()
    {
        var treasureMap = new MapaDelOrbe();
        var createChest = typeof(TreasureMap).GetMethod("CreateTreasureMapChest", BindingFlags.Instance | BindingFlags.NonPublic);
        var chest = (TreasureMapChest)createChest!.Invoke(treasureMap, [null, true]);

        try
        {
            Assert.Equal(6, treasureMap.Level);
            Assert.Equal(Map.Felucca, treasureMap.ChestMap);
            Assert.Equal("Mapa del Orbe", treasureMap.Name);
            Assert.IsType<OrbeMagica>(Assert.Single(chest.Items));
            Assert.True(chest.Locked);
            Assert.Equal(100, chest.RequiredSkill);
            Assert.Equal(90, chest.LockLevel);
            Assert.Equal(140, chest.MaxLockLevel);
            Assert.Equal(TrapType.ExplosionTrap, chest.TrapType);
        }
        finally
        {
            chest.Delete();
            treasureMap.Delete();
        }
    }
}
