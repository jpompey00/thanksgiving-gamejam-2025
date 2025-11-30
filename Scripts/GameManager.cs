using Godot;
using System;

public class GameManager : Node
{
    public int points = 0;
    public Enemy enemy;
    public Head enemyHead;
    public Crosshair crosshair;
    public Boolean crosshairOnEnemy;
    public Player player;
    UI ui;
    //needs to come from the player
    public float playerDamage = 2000f;

    Boolean playerLost = false;

    

    PackedScene enemyPackedScene;
    Timer enemySpawnTimer = new Timer();


    [Signal]
    public delegate void lowerEnemyHp(float damage);

    [Signal]
    public delegate void playerHit(float damage);


    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        AddChild(enemySpawnTimer);
        enemySpawnTimer.Connect("timeout", this, nameof(onEnemySpawnTimerTimeout));
        enemyPackedScene = GD.Load<PackedScene>("res://Scenes/Enemy.tscn");

        enemy = GetNode<Enemy>("../Enemy");
        enemy.Connect("enemyDead", this, nameof(enemyDefeated));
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
            EmitSignal("lowerEnemyHp", playerDamage);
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

    public void enemyDefeated()
    {
        GD.Print("enemy defeated method called");
        increasePoints();
        enemySpawnTimer.Start(2f);
    }

    public void spawnEnemy()
    {
        GD.Print("enemy spawn");
        Enemy enemy = enemyPackedScene.Instance<Enemy>();
        enemy.instantiationParams();
        enemy.Position = new Vector2(510, 130);
        enemyHead = (Head)enemy.GetChild(0);
        enemy.Connect("enemyDead", this, nameof(enemyDefeated));
        enemyHead.Connect("crosshairOnEnemy", this, nameof(crosshairOnEnemyHandler));
        enemyHead.Connect("crosshairNotOnEnemy", this, nameof(crosshairNotOnEnemyHandler));


        GetTree().Root.GetNode<Node2D>("Main Scene").AddChild(enemy);
    }

    public void onEnemySpawnTimerTimeout()
    {
        //spawn enemy
        spawnEnemy();
        enemySpawnTimer.Stop();
    }

    public void increasePoints()
    {   //formula should take into account
        /*
        1. Level
        2. Health Remaining
        3. Time Taken?
        */
        //placeholder
        points += 100;
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(float delta)
    {
        if (ui != null)
        {
            ui.playerHealth.Value = player.health;
            ui.setPoints(points);
            // GD.Print("ui not null in GM");
        }


        if (player.health <= 0 && !playerLost)
        {
            playerLost = true;
            GD.Print("*****Player Loses*******");
            enemy.SetProcess(false);
            player.SetProcess(false);
        }

    }
}
