using Godot;
using System;
using System.Collections.Generic;
using System.Security.Policy;

public class Player : KinematicBody2D
{
	//stats to be changed and upgraded
	//plan out upgrades
	//plan out hp more
	public float originalHp;
	public float baseMaxHp;
	public float maxHp = 100;
	public float currentHp = 100;
	//max hp
	//current hp

	// stat = baseStat 
	// buffs applied to baseStat
	// stat recieves the debuffs, when debuffs end returns to being baseStat
	public float originalSpeed;
	public float baseSpeed = 250f;
	//active speed
	public float speed = 250f;

	public float originalDamage;
	public float baseDamage;
	public float damage;

	public float originalShotcooldown;
	public float baseShotCooldown = 1.5f;
	public float shotCooldown;

	public float originalShotSize;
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

	Sprite mc;
	Sprite mcMoving;
	Sprite mcDead;


	public void setUpPlayer()
	{
		baseMaxHp = 200;
		maxHp = baseMaxHp;
		currentHp = baseMaxHp;
		originalHp = baseMaxHp;

		baseSpeed = 250f;
		originalSpeed = baseSpeed;
		speed = baseSpeed;

		baseDamage = 10;
		originalDamage = baseDamage;
		damage = baseDamage;

		baseShotCooldown = 1.5f;
		originalShotcooldown = baseShotCooldown;
		shotCooldown = baseShotCooldown;

		//still a maybe, may be unable to balance this
		baseShotSize = 2;
		originalShotSize = baseShotSize;
		shotSize = baseShotSize;

	}

	public override void _Ready()
	{
		//no harm in it being done twice i think :)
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

		mc = GetNode<Sprite>("MC");
		mcMoving = GetNode<Sprite>("MC_Moving");
		mcDead = GetNode<Sprite>("MC_Dead");

		mcMoving.Visible = false;
		mcDead.Visible = false;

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

			mc.Visible = false;
			mcMoving.Scale = new Vector2(-Math.Abs(mcMoving.Scale.x), mcMoving.Scale.y);
			mcMoving.Visible = true;

		}
		else if (Input.IsActionPressed("Right"))
		{
			// GD.Print("Right pressed");
			Position = new Vector2(Position.x + speed * delta, Position.y);
			mc.Visible = false;
			mcMoving.Scale = new Vector2(Math.Abs(mcMoving.Scale.x), mcMoving.Scale.y);
			mcMoving.Visible = true;
		}

		if (Input.IsActionJustReleased("Left") || Input.IsActionJustReleased("Right"))
		{

			mc.Visible = true;
			mcMoving.Visible = false;
		}




		Position = new Vector2(
			Mathf.Clamp(Position.x, minX, maxX),
			Mathf.Clamp(Position.y, minY, maxY)
		);
	}

	public void playerHit(float damage)
	{
		GD.Print("hit for " + damage);
		currentHp -= damage;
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
	public void applyUpgrade() //aka debuffs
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
	{   //changing stats based on base stat atm
		string statName = debuffs.stat;
		float value = debuffs.value;
		bool isMulitplicative = debuffs.isMulitplicative;
		switch (statName)
		{
			case Constants.HEALTH:
				//needs to lower max hp vals, but keep current hp the same.
				maxHp = isMulitplicative ? maxHp -= value * baseMaxHp : maxHp = baseMaxHp - value;
				break;
			case Constants.SPEED:
				speed = isMulitplicative ? speed -= value * baseSpeed : speed = baseSpeed - value;
				break;
			case Constants.DAMAGE:
				damage = isMulitplicative ? damage -= value * baseDamage : damage = baseDamage - value;
				break;
			case Constants.SHOT_COOLDOWN:
				shotCooldown = isMulitplicative ? shotCooldown += value * baseShotCooldown : shotCooldown = baseShotCooldown + value;
				break;
			//add more
			default:
				break;
		}

	}

	public void applyBuffs(Buffs buffs)
	{   //changing stats based on base stat atm
		string statName = buffs.stat;
		float value = buffs.value;
		bool isMulitplicative = buffs.isMulitplicative;
		switch (statName)
		{
			case Constants.HEALTH:
				//needs to raise max hp vals, and raise current hp by that amount
				baseMaxHp = isMulitplicative ? baseMaxHp += baseMaxHp * value : baseMaxHp + value;
				float diff = baseMaxHp - maxHp;
				currentHp += diff;
				maxHp = baseMaxHp;
				break;
			case Constants.SPEED:
				baseSpeed = isMulitplicative ? baseSpeed += baseSpeed * value : baseSpeed + value;
				speed = baseSpeed;
				break;
			case Constants.DAMAGE:
				baseDamage = isMulitplicative ? baseDamage += baseDamage * value : baseDamage + value;
				damage = baseDamage;
				break;
			case Constants.SHOT_COOLDOWN:
				baseShotCooldown = isMulitplicative ? baseShotCooldown -= baseShotCooldown * value : baseShotCooldown - value;
				shotCooldown = baseShotCooldown;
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
		if (upgrade2 != null && upgrade2IsActive)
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
		if (upgrade1 != null)
		{
			applyToStat(upgrade1.debuffs);
		}
		if (upgrade2 != null)
		{
			applyToStat(upgrade2.debuffs);
		}

	}

	public void killPlayer()
	{
		mc.Visible = false;
		mcMoving.Visible = false;
		mcDead.Visible = true;


		//enemy process stops
		PackedScene explosionAnimation = GD.Load<PackedScene>("res://Scenes/ExplosionNode.tscn");
		Node2D a = explosionAnimation.Instance<Node2D>();
		a.GetChild(0).GetChild<Node2D>(0).GlobalPosition = GlobalPosition;
		// a.GlobalPosition = head.GlobalPosition;
		SetProcess(false);
		//death animation plays
		AddChild(a);


		// AddChild(a);
		a.GetChild<AnimationPlayer>(0).Play("Explosion");
	}

	public List<float> getPercentages()
	{
		List<float> percent = new List<float>();
		float hpVal = (maxHp / originalHp) * 100;
		float speedVal = (speed / originalSpeed) * 100;
		float damageVal = (damage / originalDamage) * 100;
		float shotCooldownVal = (shotCooldown / originalShotcooldown) * 100;
		float shotSizeVal = (shotSize / originalShotSize) * 100;
		percent.Add(hpVal);
		percent.Add(speedVal);
		percent.Add(damageVal);
		percent.Add(shotCooldownVal);
		percent.Add(shotSizeVal);
		return percent;
	}

	public void restoreHp()
	{
		if (currentHp < maxHp)
		{
			currentHp += (float)(currentHp * .05);
		}
	}
}
