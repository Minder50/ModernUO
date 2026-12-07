using System;
using Server;
using Server.Factions;
using Server.Guilds;
using Server.Misc;
using Server.Mobiles;
using Server.Tests;
using Xunit;

namespace UOContent.Tests;

[Collection("Sequential UOContent Tests")]
public class GuildHarmfulRestrictionTests : IDisposable
{
    private static readonly Point3D _location = new(1800, 1800, 0);

    private readonly MobileTestHarness _harness = new();
    private readonly Expansion _expansionWas = Core.Expansion;
    private readonly AllowHarmfulHandler _allowHarmfulHandlerWas = Mobile.AllowHarmfulHandler;

    public GuildHarmfulRestrictionTests()
    {
        Core.Expansion = Expansion.ML;
        Mobile.AllowHarmfulHandler = NotorietyHandlers.Mobile_AllowHarmful;
    }

    public void Dispose()
    {
        _harness.Dispose();
        Core.Expansion = _expansionWas;
        Mobile.AllowHarmfulHandler = _allowHarmfulHandlerWas;
    }

    [Fact]
    public void GuildMembersAndTheirPetsCannotHarmEachOtherOnFelucca()
    {
        var attacker = NewPlayer();
        var guildmate = NewPlayer();
        var pet = _harness.NewCreature();
        Guild guild = null;

        try
        {
            guild = new Guild(attacker, "Harmful Restriction Test Guild", "HRT");
            guildmate.Guild = guild;
            pet.SetControlMaster(guildmate);
            pet.MoveToWorld(new Point3D(_location.X + 1, _location.Y, _location.Z), Map.Felucca);

            Assert.False(NotorietyHandlers.Mobile_AllowHarmful(attacker, guildmate));
            Assert.False(NotorietyHandlers.Mobile_AllowHarmful(attacker, pet));
            Assert.False(NotorietyHandlers.Mobile_AllowHarmful(pet, attacker));
        }
        finally
        {
            guild?.Disband();
        }
    }

    [Fact]
    public void AlliedGuildMembersAndTheirPetsCannotHarmEachOtherOnFelucca()
    {
        var attacker = NewPlayer();
        var ally = NewPlayer();
        var pet = _harness.NewCreature();
        Guild attackerGuild = null;
        Guild allyGuild = null;
        AllianceInfo alliance = null;

        try
        {
            attackerGuild = new Guild(attacker, "Harmful Restriction Guild A", "HRA");
            allyGuild = new Guild(ally, "Harmful Restriction Guild B", "HRB");
            alliance = new AllianceInfo(attackerGuild, "Harmful Restriction Test Alliance", allyGuild);
            alliance.TurnToMember(attackerGuild);
            alliance.TurnToMember(allyGuild);
            pet.SetControlMaster(ally);
            pet.MoveToWorld(new Point3D(_location.X + 1, _location.Y, _location.Z), Map.Felucca);

            Assert.False(NotorietyHandlers.Mobile_AllowHarmful(attacker, ally));
            Assert.False(NotorietyHandlers.Mobile_AllowHarmful(attacker, pet));
            Assert.False(NotorietyHandlers.Mobile_AllowHarmful(pet, attacker));
        }
        finally
        {
            alliance?.Disband();
            attackerGuild?.Disband();
            allyGuild?.Disband();
        }
    }

    [Fact]
    public void OwnerCannotDirectlyHarmTheirPetInEJ()
    {
        var owner = NewPlayer();
        var pet = _harness.NewCreature();
        var expansionWas = Core.Expansion;

        try
        {
            pet.SetControlMaster(owner);
            pet.ControlOrder = OrderType.Guard;
            pet.MoveToWorld(new Point3D(_location.X + 1, _location.Y, _location.Z), Map.Felucca);
            Core.Expansion = Expansion.EJ;

            Assert.False(owner.CanBeHarmful(pet, false));
        }
        finally
        {
            Core.Expansion = expansionWas;
        }
    }

    [Fact]
    public void OwnerCannotHarmTheirFactionPetButOtherFactionMembersCan()
    {
        var owner = NewPlayer();
        var factionMember = NewPlayer();
        var pet = _harness.NewCreature();
        var expansionWas = Core.Expansion;
        var faction = new CouncilOfMages();

        try
        {
            owner.FactionPlayerState = new PlayerState(owner, faction, []);
            factionMember.FactionPlayerState = new PlayerState(factionMember, faction, []);
            pet.SetControlMaster(owner);
            pet.ControlOrder = OrderType.Guard;
            pet.MoveToWorld(new Point3D(_location.X + 1, _location.Y, _location.Z), Map.Felucca);
            Core.Expansion = Expansion.EJ;

            Assert.False(owner.CanBeHarmful(pet, false));
            Assert.True(factionMember.CanBeHarmful(pet, false));
        }
        finally
        {
            owner.FactionPlayerState = null;
            factionMember.FactionPlayerState = null;
            Core.Expansion = expansionWas;
        }
    }

    [Fact]
    public void ControlledPetInLegacyEraUsesOwnersGuildForDirectHarmfulCheck()
    {
        var attacker = NewPlayer();
        var owner = NewPlayer();
        var pet = _harness.NewCreature();
        Guild guild = null;
        var expansionWas = Core.Expansion;

        try
        {
            guild = new Guild(attacker, "Legacy Harmful Restriction Guild", "LHR");
            owner.Guild = guild;
            pet.SetControlMaster(owner);
            pet.ControlOrder = OrderType.Guard;
            pet.MoveToWorld(new Point3D(_location.X + 1, _location.Y, _location.Z), Map.Felucca);
            Core.Expansion = Expansion.T2A;

            Assert.False(attacker.CanBeHarmful(pet, false));
        }
        finally
        {
            Core.Expansion = expansionWas;
            guild?.Disband();
        }
    }

    private PlayerMobile NewPlayer()
    {
        var player = _harness.NewPlayer();
        player.Player = true;
        player.MoveToWorld(_location, Map.Felucca);
        return player;
    }
}
