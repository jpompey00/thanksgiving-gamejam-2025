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
    UpgradePopup upgradePopup;
    //needs to come from the player
    // public float playerDamage = 2000f;
    

    Boolean playerLost = false;



    PackedScene enemyPackedScene;
    Timer enemySpawnTimer = new Timer();

    // RandomNumberGenerator rng = new RandomNumberGenerator();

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
        player.setUpPlayer();
        upgradePopup = ui.GetNode<UpgradePopup>("UpgradePopup");

        upgradePopup.Connect("closePopup", this, nameof(closePopup));

        // GD.Print(enemyHead.test());
        enemyHead.Connect("crosshairOnEnemy", this, nameof(crosshairOnEnemyHandler));
        enemyHead.Connect("crosshairNotOnEnemy", this, nameof(crosshairNotOnEnemyHandler));
        crosshair.Connect("mouseButtonClicked", this, nameof(mouseButtonClickedHandler));


        crosshair.setScale(new Vector2(player.shotSize, player.shotSize));
        // GD.Print(player.shotSize);
        // GD.Print("Crosshair Scale" + crosshair.getScale());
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
        crosshair.shotFired(player.shotCooldown);

        if (crosshairOnEnemy)
        {
            GD.Print("********Enemy Hit!***********");
            // EmitSignal("lowerEnemyHp", player.damage);
            EmitSignal("lowerEnemyHp", 1000f);
            
            //put shot on cooldown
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
        GD.Print("Enemy's been defeated");
        //handled the giving upgrade, applying it, and updating existing upgrades
        //should run first, should delete any expiring upgrades

        //does the recalculation and application of buffs
        player.stageOver();
        //generates and gives the new set to players

        //this needs to pause the game
        showPopup();

        //call closePopup next
    }

    public void spawnEnemy()
    {
        GD.Print("enemy spawn");
        enemy = enemyPackedScene.Instance<Enemy>();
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
        //recalculates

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


    public void showPopup()
    {
        crosshair.mouseModeToggle();
        player.SetProcess(false);
        upgradePopup.populatePopup(generateRandomUpgrade());
        upgradePopup.populatePopup(generateRandomUpgrade());
        upgradePopup.populatePopup(generateRandomUpgrade());
        
       upgradePopup.Visible = true;

    }


    public void closePopup(Upgrades upgrades)
    {
        giveUpgrade(upgrades);
        upgradePopup.clearPopup();
        upgradePopup.Visible = false;
        crosshair.mouseModeToggle();
        player.SetProcess(true);
        increasePoints();
        //update crosshair
        crosshair.setScale(new Vector2(player.shotSize, player.shotSize));
        enemySpawnTimer.Start(2f);
    }
    public void giveUpgrade(Upgrades upgrades)
    {

        // Buffs buff = new Buffs(Constants.HEALTH, .20f, true);
        // Debuffs debuffs = new Debuffs(Constants.SPEED, .15F, true, 2);
        // Upgrades testUpgrade = new Upgrades(buff, debuffs);
        
        
        // Upgrades upgrades = null; 

        // GD.Print($"Upgrade generated: buff ({upgrades.buffs.stat}, {upgrades.buffs.value}) | debuff ({upgrades.debuffs.stat}, {upgrades.debuffs.value})");
        //sets the upgrades
        player.setUpgrade(upgrades);
        //does the first turn application
        player.applyUpgrade();

    }

    //will need to do so based on the gamestate
    public Upgrades generateRandomUpgrade()
    {


        //buff stat
        int statToBuffIndx = (int)Math.Round(GD.RandRange(0, Constants.statList.Count - 1));
        string statToBuff = Constants.statList[statToBuffIndx];
        GD.Randomize();
        //debuff stat
        int statToDebuffIndx = (int)Math.Round(GD.RandRange(0, Constants.statList.Count - 1));
        string statToDebuff = Constants.statList[statToDebuffIndx];
        //mutliplicative or not
        bool isMulitplicativeBuffs =  (int)Math.Round(GD.Randf())  == 0 ? true : false;
        GD.Randomize();
        bool isMulitplicativeDebuffs =  (int)Math.Round(GD.Randf())  == 0 ? true : false;
        //turns [1 or 2 turns], if 2 turns exist then it must be one turn
        //shouldn't need to do this actually, should auto resolve.
        int turns =  (int)Math.Round(GD.Randf())  == 0 ? 1 : 2;
        //buff value (flat or percentage based on multi)
        double buffValDouble = isMulitplicativeBuffs 
            ? GD.RandRange(0.25, 0.4) : Math.Round(GD.RandRange(5, 20));
        GD.Randomize();
        if(turns == 2) //more turns = bigger buffs
        {
            buffValDouble = isMulitplicativeBuffs ? buffValDouble + .15 : buffValDouble + 10;
        }
        float buffValueFloat = (float)Math.Round(buffValDouble, 2);
        //debuff value
        double debuffValDouble = isMulitplicativeDebuffs 
            ? GD.RandRange(0.05, 0.15) : Math.Round(GD.RandRange(2, 10));
        float debuffValFloat = (float)Math.Round(debuffValDouble, 2);

       Buffs buffs = new Buffs(statToBuff, buffValueFloat, isMulitplicativeBuffs);
       Debuffs debuffs = new Debuffs(statToDebuff,debuffValFloat, isMulitplicativeDebuffs, turns);
       Upgrades upgrades = new Upgrades(buffs, debuffs);

       return upgrades;  
    }



    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(float delta)
    {
        if (ui != null)
        {
            ui.playerHealth.Value = player.currentHp;
            ui.setPoints(points);
            // ui.recordPlayerChanges(player.currentHp, player.damage, player.speed, player.shotCooldown);
            ui.recordPlayerChanges(player.getPercentages());
            // GD.Print("ui not null in GM");
        }


        if (player.currentHp <= 0 && !playerLost)
        {
            playerLost = true;
            GD.Print("*****Player Loses*******");
            enemy.SetProcess(false);
            player.SetProcess(false);
        }

    }
}
