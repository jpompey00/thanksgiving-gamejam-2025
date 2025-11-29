using Godot;
using System;

public class GameManager : Node
{

    Head enemyHead;
    Crosshair crosshair;
    Boolean crosshairOnEnemy;
    Player player;

    UI ui;

    [Signal]
    public delegate void lowerEnemyHp();

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        Enemy enemy = GetNode<Enemy>("../Enemy");
        crosshair = GetNode<Crosshair>("../Crosshair");
        enemyHead = (Head)enemy.GetChild(0);
        ui = GetTree().Root.GetNode<Node2D>("Main Scene").GetNode<CanvasLayer>("CanvasLayer").GetNode<UI>("UI");
        player = GetTree().Root.GetNode<Node2D>("Main Scene").GetNode<Player>("Player");

        // GD.Print(enemyHead.test());
        enemyHead.Connect("crosshairOnEnemy", this, nameof(crosshairOnEnemyHandler));
        enemyHead.Connect("crosshairNotOnEnemy", this, nameof(crosshairNotOnEnemyHandler));
        crosshair.Connect("mouseButtonClicked", this, nameof(mouseButtonClickedHandler));

    }

    public void crosshairOnEnemyHandler()
    {
        crosshairOnEnemy = true;
        GD.Print("Crosshair on enemy");
    }

    public void crosshairNotOnEnemyHandler()
    {
        crosshairOnEnemy = false;
        GD.Print("Crosshair not on enemy");
    }

    public void mouseButtonClickedHandler()
    {
        if (crosshairOnEnemy)
        {
            GD.Print("********Enemy Hit!***********");
            EmitSignal("lowerEnemyHp");
        }
        else
        {
            GD.Print("***********Enemy Missed***********");
        }
    }


    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(float delta)
    {
        if (ui != null)
        {
            ui.playerHealth.Value = player.health;
            // GD.Print("ui not null in GM");
        }


    }
}
