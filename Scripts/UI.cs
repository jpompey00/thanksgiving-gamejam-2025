using Godot;
using System;
using System.Collections.Generic;

public class UI : Control
{
    public VBoxContainer upgradesVBox;
    public Control gameSection;
    public VBoxContainer infoVboxContainer;
    public Control playerArea;
    public Vector2 gameSectionSize;
    public Vector2 playerAreaSize;
    public ProgressBar playerHealth;

    public HBoxContainer upgradesHbox;
    public HBoxContainer stageEffectsBox;    
    public RichTextLabel pointsLabel;
    public RichTextLabel playerStatChanges;
    public RichTextLabel enemyStatChanges;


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
        pointsLabel = infoVboxContainer.GetNode<HBoxContainer>("ITopRow")
            .GetNode<VBoxContainer>("VBoxContainer").GetNode<Control>("Control").GetNode<RichTextLabel>("Points Label");
        playerStatChanges = infoVboxContainer.GetNode<VBoxContainer>("IBottomRow")
            .GetNode<Control>("Control").GetNode<RichTextLabel>("PlayerChanges");
        enemyStatChanges =  infoVboxContainer.GetNode<VBoxContainer>("IBottomRow")
            .GetNode<Control>("Control2").GetNode<RichTextLabel>("EnemyChanges");
        upgradesHbox = upgradesVBox.GetNode<HBoxContainer>("UpgradeHBox");
        stageEffectsBox = upgradesVBox.GetNode<HBoxContainer>("StageEffectsHBox");


        enemyStatChanges.BbcodeEnabled = true;

        gameSectionSize = gameSection.RectSize;
        playerAreaSize = playerArea.RectSize;
        
        // GD.Print(gameSection.RectSize);
    }


    public void setPoints(int points, int level)
    {
        pointsLabel.Text = $"Points:\n{points}\nLevel:{level}";
    }

    public void recordPlayerChanges(List<float> list)
    {   int HP = 0;
        int SPEED = 1;
        int DAMAGE = 2;
        int SHOT_COOLDOWN = 3;
        int SHOT_SIZE = 4;
        
        //going to need to record the percent increases, placeholder data
        string text = $"Player Changes:\nMaxHealth: {list[HP]}%\nDamage: {list[DAMAGE]}%\nSpeed: {list[SPEED]}%\nShotCooldown:{list[SHOT_COOLDOWN]}%\nShotSize:{list[SHOT_SIZE]}%";
        playerStatChanges.Text = text;
    }

    public void recordEnemy(Enemy enemy)
    {
        string text = $"[color=red]{Constants.GetRandomName(enemy)}\nDamage:{enemy.damage}[/color]";
        enemyStatChanges.BbcodeText = text;
    }
}
