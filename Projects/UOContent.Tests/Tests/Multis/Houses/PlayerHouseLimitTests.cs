using System;
using System.Collections.Generic;
using Server;
using Server.Mobiles;
using Server.Multis;
using Server.Tests;
using Xunit;

namespace UOContent.Tests;

[Collection("Sequential UOContent Tests")]
public class PlayerHouseLimitTests : IDisposable
{
    private readonly MobileTestHarness _harness = new();
    private readonly List<BaseHouse> _houses = new();

    [Fact]
    public void FirstHouseIsPrimaryAndDeletionUpdatesCount()
    {
        var owner = NewPlayer(1400);
        var house = NewHouse(owner, 1400);

        Assert.Same(house, owner.PriPropiedad);
        Assert.Equal(1, owner.NumCasas);
        Assert.False(owner.CanAddHouse());

        house.Delete();

        Assert.Null(owner.PriPropiedad);
        Assert.Equal(0, owner.NumCasas);
        Assert.True(owner.CanAddHouse());
    }

    [Fact]
    public void DeletingPrimaryPromotesFirstAdditionalOwnedHouse()
    {
        var owner = NewPlayer(1450);
        var primary = NewHouse(owner, 1450);
        owner.Privilegiado = true;
        owner.NumMaxCasas = 3;
        var nextPrimary = NewHouse(owner, 1500);
        var remainingHouse = NewHouse(owner, 1550);

        primary.Delete();

        Assert.Same(nextPrimary, owner.PriPropiedad);
        Assert.False(owner.IsAdditionalOwnedHouse(nextPrimary));
        Assert.True(owner.IsAdditionalOwnedHouse(remainingHouse));
        Assert.Equal(2, owner.NumCasas);
    }

    [Fact]
    public void RevokingPrivilegeDeletesAdditionalOwnedHouses()
    {
        var owner = NewPlayer(1500);
        var primary = NewHouse(owner, 1500);

        owner.NumMaxCasas = 3;
        Assert.Equal(1, owner.NumMaxCasas);

        owner.Privilegiado = true;
        owner.NumMaxCasas = 2;
        var additional = NewHouse(owner, 1550);

        Assert.Equal(2, owner.NumCasas);
        Assert.True(owner.CanAddHouse(additional));
        Assert.False(owner.CanAddHouse());

        owner.Privilegiado = false;

        Assert.True(additional.Deleted);
        Assert.Same(primary, owner.PriPropiedad);
        Assert.Equal(1, owner.NumCasas);
        Assert.Equal(1, owner.NumMaxCasas);
    }

    [Fact]
    public void CoOwnershipConsumesAndReleasesAHouseSlot()
    {
        var owner = NewPlayer(1600);
        var coOwner = NewPlayer(1650);
        var house = NewHouse(owner, 1600);

        house.AddCoOwner(owner, coOwner);

        Assert.Equal(1, coOwner.NumCasas);
        Assert.False(coOwner.CanAddHouse());

        house.RemoveCoOwner(owner, coOwner);

        Assert.Equal(0, coOwner.NumCasas);
        Assert.True(coOwner.CanAddHouse());
        Assert.Equal(1, owner.NumCasas);
    }

    [Fact]
    public void TransferMovesHouseCountAndPrimaryReference()
    {
        var previousOwner = NewPlayer(1700);
        var newOwner = NewPlayer(1750);
        var house = NewHouse(previousOwner, 1700);

        house.Owner = newOwner;

        Assert.Equal(0, previousOwner.NumCasas);
        Assert.Null(previousOwner.PriPropiedad);
        Assert.Equal(1, newOwner.NumCasas);
        Assert.Same(house, newOwner.PriPropiedad);
    }

    [Fact]
    public void SelectingAdditionalOwnedHouseSwapsPrimaryWithoutChangingCount()
    {
        var owner = NewPlayer(1800);
        var firstHouse = NewHouse(owner, 1800);
        owner.Privilegiado = true;
        owner.NumMaxCasas = 2;
        var secondHouse = NewHouse(owner, 1850);

        Assert.True(owner.IsAdditionalOwnedHouse(secondHouse));
        Assert.True(owner.SelectPrimaryHouse(secondHouse));

        Assert.Same(secondHouse, owner.PriPropiedad);
        Assert.True(owner.IsAdditionalOwnedHouse(firstHouse));
        Assert.Equal(2, owner.NumCasas);

        Assert.True(owner.SelectPrimaryHouse(firstHouse));
        Assert.Same(firstHouse, owner.PriPropiedad);
        Assert.True(owner.IsAdditionalOwnedHouse(secondHouse));
        Assert.Equal(2, owner.NumCasas);
    }

    [Fact]
    public void CoOwnedHouseCannotBeSelectedAsPrimary()
    {
        var owner = NewPlayer(1900);
        var coOwner = NewPlayer(1950);
        var house = NewHouse(owner, 1900);
        house.AddCoOwner(owner, coOwner);

        Assert.False(coOwner.IsAdditionalOwnedHouse(house));
        Assert.False(coOwner.SelectPrimaryHouse(house));
        Assert.Null(coOwner.PriPropiedad);
    }

    public void Dispose()
    {
        foreach (var house in _houses)
        {
            house.Delete();
        }

        _harness.Dispose();
    }

    private PlayerMobile NewPlayer(int x)
    {
        var player = _harness.NewPlayer();
        player.Player = true;
        player.MoveToWorld(new Point3D(x, 1400, 0), Map.Felucca);
        return player;
    }

    private BaseHouse NewHouse(PlayerMobile owner, int x)
    {
        var house = new SmallOldHouse(owner, 0x64);
        _houses.Add(house);
        house.MoveToWorld(new Point3D(x, 1400, 0), Map.Felucca);
        return house;
    }
}
