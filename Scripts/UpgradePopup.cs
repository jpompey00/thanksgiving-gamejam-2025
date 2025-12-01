using Godot;
using System;

public class UpgradePopup : Control
{
    // Declare member variables here. Examples:
    // private int a = 2;
    // private string b = "text";

    // Called when the node enters the scene tree for the first time.
    HBoxContainer upgradeChoiceHbox;
    PackedScene upgradeCardPackedScene;

    [Signal]
    public delegate void closePopup();

    public override void _Ready()
    {
        upgradeCardPackedScene = GD.Load<PackedScene>("res://Scenes/UpgradeCards.tscn");
        upgradeChoiceHbox = GetNode<HBoxContainer>("UpgradeChoiceHbox");
        
    }

    public void populatePopup(Upgrades upgrades)
    {
        UpgradeCards upgradeCard = upgradeCardPackedScene.Instance<UpgradeCards>();
        // GD.Print(typeof(UpgradeCards));
        upgradeCard.SizeFlagsHorizontal = 3;
        upgradeChoiceHbox.AddChild(upgradeCard);
        upgradeCard.Connect("selectedUpgrade", this, nameof(selectedUpgradeHandler));
        upgradeCard.onInintialize(upgrades);
        
    }

    public void clearPopup()
    {
        foreach(Node obj in upgradeChoiceHbox.GetChildren())
        {
            obj.QueueFree();
        }
    }

    public void selectedUpgradeHandler(Upgrades i)
    {
        // GD.Print("connected" + i);
        EmitSignal("closePopup", i);
    }



    //signal needs to be wired here.

}
