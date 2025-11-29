using Godot;
using System;

public class GameManager : Node
{

    public Enemy enemy;
    public Head enemyHead;
    public Crosshair crosshair;
    public Boolean crosshairOnEnemy;
    public Player player;

    Boolean playerLost = false;

    UI ui;

    [Signal]
    public delegate void lowerEnemyHp();

    [Signal]
    public delegate void playerHit(float damage);

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        enemy = GetNode<Enemy>("../Enemy");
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

    //will need to add damage numbers n stuff
    public void playerDamaged(float damage)
    {
        // GD.Print("GAme manager playerDamagedCalled");
        EmitSignal(nameof(playerHit), damage);
        
    }


    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(float delta)
    {
        if (ui != null)
        {
            ui.playerHealth.Value = player.health;
            // GD.Print("ui not null in GM");
        }


        if(player.health <= 0 && !playerLost)
        {
            playerLost = true;
            GD.Print("*****Player Loses*******");
            enemy.SetProcess(false);
            player.SetProcess(false);
        }

    }
}
