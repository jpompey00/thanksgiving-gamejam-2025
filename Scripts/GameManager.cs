using Godot;
using System;
using System.Collections.Generic;

public class GameManager : Node
{
    public int points = 0;
    public Enemy enemy;
    public Head enemyHead;
    public Crosshair crosshair;
    public Boolean crosshairOnEnemy;
    public Player player;
    UI ui;
    Control openingPopUp;

    UpgradePopup upgradePopup;
    //needs to come from the player
    // public float playerDamage = 2000f;
    int level = 1;

    Boolean playerLost = false;

    SFXManager sfxManager;
    AudioStreamPlayer explosionController;



    PackedScene enemyPackedScene;
    Timer enemySpawnTimer = new Timer();

    // RandomNumberGenerator rng = new RandomNumberGenerator();
    float enemySpawnTime = 2f;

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

        sfxManager = GetTree().Root.GetNode<Node2D>("Main Scene").GetNode<SFXManager>("SFX Manager");

        enemy = GetNode<Enemy>("../Enemy");
        enemy.Connect("enemyDead", this, nameof(enemyDefeated));
        crosshair = GetNode<Crosshair>("../Crosshair");
        enemyHead = (Head)enemy.GetChild(0);
        ui = GetTree().Root.GetNode<Node2D>("Main Scene").GetNode<CanvasLayer>("CanvasLayer").GetNode<UI>("UI");
        openingPopUp = GetTree().Root.GetNode<Node2D>("Main Scene").GetNode<CanvasLayer>("CanvasLayer").GetNode<Control>("Opening Popup");
        // ui.Visible = false;
        // crosshair.isOpeningMessagePopup = true;
        // crosshair.mouseModeToggle();


        player = GetTree().Root.GetNode<Node2D>("Main Scene").GetNode<Player>("Player");
        player.setUpPlayer();
        upgradePopup = ui.GetNode<UpgradePopup>("UpgradePopup");

        upgradePopup.Connect("closePopup", this, nameof(closePopup));
        

        // GD.Print(enemyHead.test());
        enemyHead.Connect("crosshairOnEnemy", this, nameof(crosshairOnEnemyHandler));
        enemyHead.Connect("crosshairNotOnEnemy", this, nameof(crosshairNotOnEnemyHandler));
        crosshair.Connect("mouseButtonClicked", this, nameof(mouseButtonClickedHandler));


        crosshair.setScale(new Vector2(player.shotSize, player.shotSize));

        explosionController = GetTree().Root.GetNode<Node2D>("Main Scene").GetNode<AudioStreamPlayer>("ExplosionController");
        ui.recordEnemy(enemy);

    
    }

    // public void startGame()
    // {
    //     //make ui visibl
    //     openingPopUp.Visible = false;
    //     ui.Visible = true;
    //     GetTree().Paused = false;
    // }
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
        // if (openingPopUp.Visible)
        // {
        //     startGame();
        //     return;
        // }

        crosshair.shotFired(player.shotCooldown);
        

        if (crosshairOnEnemy)
        {
            GD.Print("********Enemy Hit!***********");
            EmitSignal("lowerEnemyHp", player.damage);

            // EmitSignal("lowerEnemyHp", 1000f);
            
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
        explosionController.Play();
        EmitSignal(nameof(playerHit), damage);

    }



    public void enemyDefeated()
    {
        GD.Print("Enemy's been defeated");
        // enemyExplosionsSfx();
        // enemyExplosionEffect();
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
      
        //segments - 1 - 8
        //health -> some forumla based off the players stats or upgrades
        //movement interval -> lower the faster
        //shooting style -> 1,2,3
        //damage amount -> based on player



        // enemy.instantiationParams();
        createEnemyStats(enemy);
        
        //between 300 - 700 and 50 and 300
        // enemy.Position = new Vector2(510, 130);
        enemy.Position = new Vector2(
            (int)GD.RandRange(300,700), (int)GD.RandRange(50,300)
        );
        enemyHead = (Head)enemy.GetChild(0);
        enemy.Connect("enemyDead", this, nameof(enemyDefeated));
        enemyHead.Connect("crosshairOnEnemy", this, nameof(crosshairOnEnemyHandler));
        enemyHead.Connect("crosshairNotOnEnemy", this, nameof(crosshairNotOnEnemyHandler));


        GetTree().Root.GetNode<Node2D>("Main Scene").AddChild(enemy);
        ui.recordEnemy(enemy);
        Color color = new Color(GD.Randf(), GD.Randf(), GD.Randf());
		enemyHead.SelfModulate = color;
		enemyHead.GetNode<Node2D>("Segments").Modulate = color;
    }

    public void createEnemyStats(Enemy enemy)
    {
        int segments;
        // float lerpRangMin;
        // float lerpRangeMax;
        float health;
        float movementInterval;
        int shootingStyle;
        int damageAmount;
        float projectileSpeedMin;
        float projectileSpeedMax;
        float projectileCooldownTime;

        segments = (int)Math.Round(GD.RandRange(1,8));
        GD.Randomize();
        // lerpRangMin()
        movementInterval = (float)Math.Abs(Math.Round(GD.RandRange(0.75 , 4)) 
            - (level > 4 ? 1 : 0) - (level > 8 ? 1 : 0) - (level > 16 ? 1 : 0));
        GD.Randomize();
        health = (float)((100 * level) + (Math.Round(GD.Randf()) * (player.damage / 4) 
            + movementInterval > 2 ? (10 * movementInterval) : 0));
        GD.Randomize();
        shootingStyle = (int)Math.Round(GD.Randf());
        GD.Randomize();
        // damageAmount = (int) (10 + (level + 2) + (movementInterval > 3 ? 4 : 0 ) + Math.Abs(player.baseSpeed / 22));
        projectileCooldownTime = 2 + (movementInterval <= 2 ? (0-movementInterval) : 0); 
        projectileSpeedMin = (float) GD.RandRange(10,20);
        projectileSpeedMax = (float) GD.RandRange(projectileSpeedMin+1, projectileSpeedMin + 3);

        // damageAmount = (int)Mathf.Round( 5 + Mathf.Pow(1.15f, level) * Mathf.Clamp(1f + ((projectileCooldownTime - 1f) * 0.4f), 0.7f, 1.5f) * Mathf.Clamp(1f + ((2f - movementInterval) * 0.25f), 0.7f, 1.3f));
            
        damageAmount = Mathf.RoundToInt(5f * Mathf.Pow(1.25f, level) * Mathf.Clamp(1f + ((projectileCooldownTime - 1f) * 0.4f), 0.7f, 1.5f) * Mathf.Clamp(1f + ((2f - movementInterval) * 0.25f), 0.7f, 1.3f));


       enemy.instantiationParams(segments, null, health, movementInterval, 
        shootingStyle, damageAmount, 
            new float[]{projectileSpeedMin, projectileSpeedMax}, projectileCooldownTime);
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
        sfxManager.playConfirm();
        level += 1;
        giveUpgrade(upgrades);
        upgradePopup.clearPopup();
        upgradePopup.Visible = false;
        crosshair.mouseModeToggle();
        player.SetProcess(true);
        increasePoints();
        //update crosshair
        crosshair.setScale(new Vector2(player.shotSize, player.shotSize));
        player.restoreHp();
        if(level == 10) enemySpawnTime -= 1;
        if(level == 20) enemySpawnTime -= (float).5;
        enemySpawnTimer.Start(enemySpawnTime);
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
        if(buffs.stat == Constants.SHOT_COOLDOWN)
        {
            if (!buffs.isMulitplicative)
            {   //flat increases on shot cooldown are bad.
                buffs.value = (float)GD.RandRange(0.25, 0.4);
            }
        }
       if(debuffs.stat == Constants.SHOT_COOLDOWN)
        {
            if (!debuffs.isMulitplicative)
            {   //flat increases on shot cooldown are bad.
                debuffs.value = (float)GD.RandRange(0.05, 0.15);
            }
        }
       Upgrades upgrades = new Upgrades(buffs, debuffs);

       return upgrades;  
    }



    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(float delta)
    {
        if (ui != null)
        {   
            ui.playerHealth.MaxValue = player.baseMaxHp;
            ui.playerHealth.Value = player.currentHp;
            ui.setPoints(points, level);
            // ui.recordPlayerChanges(player.currentHp, player.damage, player.speed, player.shotCooldown);
            ui.recordPlayerChanges(player.getPercentages());
            
            // GD.Print("ui not null in GM");
        }


        if (player.currentHp <= 0 && !playerLost)
        {
            playerLost = true;
            player.killPlayer();
            GD.Print("*****Player Loses*******");
            enemy.SetProcess(false);
            player.SetProcess(false);
            
        }

    }
}
