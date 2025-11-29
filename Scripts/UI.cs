using Godot;
using System;

public class UI : Control
{
    public VBoxContainer upgradesVBox;
    public Control gameSection;
    public VBoxContainer infoVboxContainer;
    public Control playerArea;
    public Vector2 gameSectionSize;
    public Vector2 playerAreaSize;

    public ProgressBar playerHealth;
    // Declare member variables here. Examples:
    // private int a = 2;
    // private string b = "text";

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        HBoxContainer hBoxContainer = GetNode<HBoxContainer>("HBoxContainer");
        upgradesVBox = hBoxContainer.GetNode<Panel>("Background").GetNode<VBoxContainer>("UpgradesVbox");
        gameSection = hBoxContainer.GetNode<Control>("Game Section");
        infoVboxContainer = hBoxContainer.GetNode<Panel>("Background2").GetNode<VBoxContainer>("InfoVbox");
        playerArea = gameSection.GetNode<Control>("PlayerArea");
        playerHealth = infoVboxContainer.GetNode<HBoxContainer>("ITopRow").GetNode<VBoxContainer>("VBoxContainer").GetNode<ProgressBar>("PlayerHealth");
        gameSectionSize = gameSection.RectSize;
        playerAreaSize = playerArea.RectSize;
        
        // GD.Print(gameSection.RectSize);
    }

//  // Called every frame. 'delta' is the elapsed time since the previous frame.
//  public override void _Process(float delta)
//  {
//      
//  }
}
