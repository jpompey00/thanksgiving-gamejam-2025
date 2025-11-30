using Godot;
using System;

public class Player : KinematicBody2D
{
	//stats to be changed and upgraded
	//plan out upgrades
	//plan out hp more
	public float maxHp = 100;
	public float health = 100;
	//max hp
	//current hp

	// stat = baseStat 
	// buffs applied to baseStat
	// stat recieves the debuffs, when debuffs end returns to being baseStat
	public float baseSpeed = 250f;
	//active speed
	public float speed = 250f;

	public float baseDamage;
	public float damage;

	public float baseShotCooldown;
	public float shotCooldown;

	public float baseShotSize;
	public float shotSize;


	UI ui;
	Vector2 areaSize;

	public Upgrades upgrade1;
	bool upgrade1IsActive;
	public Upgrades upgrade2;
	bool upgrade2IsActive;


	float minX;
	float maxX;
	float minY;
	float maxY;

	public void setUpPlayer()
	{
		baseSpeed = 250f;
		speed = baseSpeed;

		baseDamage = 10;
		damage = baseDamage;

		baseShotCooldown = 0.25f;
		shotCooldown = baseShotCooldown;

		baseShotSize = 1;
		shotSize = baseShotSize;

	}

	public override void _Ready()
	{
		setUpPlayer();

		if (GetTree().Root.GetNode<Node2D>("Main Scene").GetNode<CanvasLayer>("CanvasLayer").GetNode<UI>("UI") != null)
		{
			ui = GetTree().Root.GetNode<Node2D>("Main Scene").GetNode<CanvasLayer>("CanvasLayer").GetNode<UI>("UI");
			// GD.Print(ui);
		}
		if (GetTree().Root.GetNode<Node2D>("Main Scene").GetNode<GameManager>("Game Manager") != null)
		{
			GetTree().Root.GetNode<Node2D>("Main Scene").GetNode<GameManager>("Game Manager").Connect("playerHit", this, nameof(playerHit));
		}
		//Will need to be changed to the actual play area when that's set up
		areaSize = (ui != null) ? ui.gameSectionSize / 2f : GetViewportRect().Size / 2f;



		Vector2 viewportSize = GetViewportRect().Size;

		Vector2 playAreaSize = (ui != null) ? ui.gameSectionSize : viewportSize;

		Vector2 playAreaPos = (ui != null) ? (viewportSize - playAreaSize) / 2f : Vector2.Zero;
		// Vector2 playAreaSize = ui.gameSectionSize;
		minX = playAreaPos.x;
		maxX = playAreaPos.x + playAreaSize.x;
		minY = playAreaPos.y;
		maxY = playAreaPos.y + playAreaSize.y;

	}


	public override void _Process(float delta)
	{
		// GD.Print("called");

		//very basic movement

		if (Input.IsActionPressed("Left"))
		{
			// GD.Print("Left Pressed");

			Position = new Vector2(Position.x - speed * delta, Position.y);

		}
		else if (Input.IsActionPressed("Right"))
		{
			// GD.Print("Right pressed");
			Position = new Vector2(Position.x + speed * delta, Position.y);
		}


		Position = new Vector2(
			Mathf.Clamp(Position.x, minX, maxX),
			Mathf.Clamp(Position.y, minY, maxY)
		);
	}

	public void playerHit(float damage)
	{
		GD.Print("hit for " + damage);
		// health -= damage;
	}

	public void setUpgrade(Upgrades upgrade)
	{
		if (upgrade1 == null)
		{
			upgrade1 = upgrade;
		}
		else if (upgrade2 == null)
		{
			upgrade2 = upgrade;
		}
		else
		{
			GD.Print("This should not happen");
		}
	}
	//for first time application.
	public void applyUpgrade()
	{
		if (upgrade1 != null && !upgrade1IsActive)
		{

			// upgrade1.debuffs.orignalValue = speed;
			// speed = speed * upgrade1.debuffs.value;
			// upgrade1IsActive = true;
			Debuffs debuffs = upgrade1.debuffs;
			applyToStat(debuffs);
			upgrade1IsActive = true;
		}
		if (upgrade2 != null && !upgrade2IsActive)
		{
			Debuffs debuffs = upgrade2.debuffs;
			applyToStat(debuffs);
			upgrade2IsActive = true;
		}
	}


	public void applyToStat(Debuffs debuffs)
	{	//changing stats based on base stat atm
	string statName = debuffs.stat; 
	float value = debuffs.value;
	bool isMulitplicative = debuffs.isMulitplicative;
        switch (statName)
        {
            case Constants.HEALTH:
			break;
			case Constants.SPEED:
			speed = isMulitplicative ? speed -= value * baseSpeed : speed = baseSpeed - value;
			break;
			case Constants.DAMAGE:
			damage = isMulitplicative ? damage -= value * baseDamage : damage = baseDamage - value;
			break;
			//add more
			default:
			break;
        }
		
	}

	public void applyBuffs(Buffs buffs)
	{	//changing stats based on base stat atm
	string statName = buffs.stat; 
	float value = buffs.value;
	bool isMulitplicative = buffs.isMulitplicative;
        switch (statName)
        {
            case Constants.HEALTH:
			break;
			case Constants.SPEED:
			baseSpeed = isMulitplicative ? baseSpeed += baseSpeed * value : baseSpeed + value;
			speed = baseSpeed;
			break;
			case Constants.DAMAGE:
			baseDamage = isMulitplicative ? baseDamage += baseDamage * value : baseDamage + value;
			damage = baseDamage;
			break;
			//add more
			default:
			break;
        }
		
	}
	
	public void resetStats()
    {
        //health
		speed = baseSpeed;
		damage = baseDamage;
    }
	public void stageOver()
	{
		//check if flag is needed
		//do the cleanup for the upgrades
		//flag is needed to apply upgrades on first time
		//then they get updated in the turnOver section
		resetStats();

		if (upgrade1 != null && upgrade1IsActive)
		{
			upgrade1.debuffs.turnsLeft -= 1;
			if (upgrade1.debuffs.turnsLeft < 1)
			{
				//1. apply buffs to base stat
				//2. whatever stat value  = baseStatValue
				//3. Clear out upgrade
				applyBuffs(upgrade1.buffs);
				upgrade1 = null;
				upgrade1IsActive = false;

				// speed = upgrade1.debuffs.orignalValue;
				// health *= 1 + upgrade1.buffs.value;
			}
		}
		if(upgrade2 != null && upgrade2IsActive)
        {
            upgrade2.debuffs.turnsLeft -= 1;
			if (upgrade2.debuffs.turnsLeft < 1)
			{
				//1. apply buffs to base stat
				//2. whatever stat value  = baseStatValue
				//3. Clear out upgrade
				applyBuffs(upgrade2.buffs);
				upgrade2 = null;
				upgrade2IsActive = false;
				// speed = upgrade1.debuffs.orignalValue;
				// health *= 1 + upgrade1.buffs.value;
			}
        }
		//reapplication, done after the possible buff application.
		if(upgrade1 != null)
        {
            applyToStat(upgrade1.debuffs);
        }
		if(upgrade2 != null)
        {
            applyToStat(upgrade2.debuffs);
        }

	}

}
