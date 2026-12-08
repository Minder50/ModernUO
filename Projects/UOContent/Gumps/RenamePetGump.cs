using Server.Misc;
using Server.Mobiles;
using Server.Network;

namespace Server.Gumps;

public class RenamePetGump : StaticGump<RenamePetGump>
{
    private readonly Mobile _from;
    private readonly BaseCreature _pet;

    public override bool Singleton => true;

    private RenamePetGump(Mobile from, BaseCreature pet) : base(50, 50)
    {
        _from = from;
        _pet = pet;
    }

    public static void DisplayTo(Mobile from, BaseCreature pet)
    {
        if (from?.NetState == null || pet?.Deleted != false || !IsValidOwner(from, pet))
        {
            return;
        }

        from.SendGump(new RenamePetGump(from, pet));
    }

    protected override void BuildLayout(ref StaticGumpBuilder builder)
    {
        builder.AddPage();
        builder.AddBackground(0, 0, 320, 140, 5054);
        builder.AddBackground(10, 10, 300, 120, 3000);
        builder.AddHtmlLocalized(20, 15, 280, 20, 3006098, 0x7FFF);
        builder.AddHtml(20, 40, 280, 20, "Enter a new name for your pet:");
        builder.AddTextEntryLimited(20, 65, 280, 20, 0x481, 0, _pet.Name, 16);

        builder.AddButton(45, 95, 0xFB7, 0xFB8, 1);
        builder.AddHtmlLocalized(80, 97, 80, 20, 1011036, 0x7FFF); // OKAY

        builder.AddButton(170, 95, 0xFB1, 0xFB2, 0);
        builder.AddHtmlLocalized(205, 97, 80, 20, 1060051, 0x7FFF); // CANCEL
    }

    public override void OnResponse(NetState sender, in RelayInfo info)
    {
        if (info.ButtonID != 1 || sender.Mobile != _from || !IsValidOwner(_from, _pet))
        {
            return;
        }

        RenameRequests.RenameRequest(_from, _pet, info.GetTextEntry(0) ?? "");
    }

    private static bool IsValidOwner(Mobile from, BaseCreature pet) =>
        from.Alive && from == pet.ControlMaster && !pet.Summoned && from.Map == pet.Map &&
        from.InRange(pet, 12) && from.CanSee(pet) && pet.CanBeRenamedBy(from);
}
