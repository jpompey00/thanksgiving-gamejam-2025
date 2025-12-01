using Godot;
using System;
using System.Collections;
using System.Collections.Generic;
// using System.Collections.Generic;

public class Enemy : Node2D
{
	//paramers set on instantiation, make a function
	public int numOfSegments = 5;
	// [Export]
	// float lerpWeight = 0.85f; //higher the number the faster it moves
	float lerpWeight;
	float[] lerpRange = { 0.35f, 1f };
	public float maxHp;
	public float health = 100f;
	public float randomPointTime = 2;
	int shootingStyle = 3;
	public float damage = 10f;

	//set paramters for range for lerpWeight
	//set parameter for shooting style w/ fireball
	//1 - moveTo | 2 - Lerp | 3 - Random


	//Game Manager
	GameManager gameManager;
	ProgressBar healthBar;
	//stats
	Head head;
	//play area size i think
	Vector2 size;
	Vector2 randomPoint;
	UI ui;
	Vector2 playAreaSize;
	Vector2 playAreaPos;
	Vector2 playerZonePos;

	PackedScene fireballPackedScene;
	PackedScene segmentPackedScene;
	PackedScene explosionAnimation;

	//these are going to change to their own objects with their own scripts
	List<Sprite> listOfSegments = new List<Sprite>();
	List<Vector2> trail = new List<Vector2>();
	RandomNumberGenerator rng = new RandomNumberGenerator();

	//movement timer
	Timer randomPointTimer = new Timer();
	Boolean isRandomPointOnCooldown = true;

	//invincibility timer
	Timer invincibilityTimer = new Timer();
	float invincibilityCooldownTime = 1.5f;

	Boolean isProjectileOnCooldown = false;
	Timer projectileTimer = new Timer();
	float projectileCooldownTime = 2;
	public float[] projectileRange = {10,10};
	Boolean isFirstProjectile = true;

	[Export]
	Boolean isInvincible = false;
	[Signal]
	public delegate void enemyDead();


	public void instantiationParams(
		int segments = 5,
		float[] lerpRange = null,
		float health = 100f,
		float movementInterval = 2,
		int shootingStyle = 1,
		int damageAmount = 10,
		float[] projectileRange = null,
		 float projectileCooldownTime = 2)
	{
		this.numOfSegments = segments;
		if (lerpRange == null)
		{
			// this.lerpRange = new float[] { 0.56f, 0.85f };
			this.lerpRange = new float[] { 0.35f, 1f };
		}
		if(projectileRange == null)
        {
            this.projectileRange = new float[] {10,10};
        }
		this.health = health;
		this.maxHp = health;
		this.randomPointTime = movementInterval;
		this.shootingStyle = shootingStyle;
		this.damage = damageAmount;
		this.projectileCooldownTime = projectileCooldownTime;

		// segments

	}

	

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{

		// health = 100f;
		maxHp = health;
		fireballPackedScene = GD.Load<PackedScene>("res://Scenes/Fireball.tscn");
		segmentPackedScene = GD.Load<PackedScene>("res://Scenes/Segment.tscn");
		explosionAnimation = GD.Load<PackedScene>("res://Scenes/ExplosionNode.tscn");
		head = GetNode<Head>("Head");
		healthBar = head.GetNode<ProgressBar>("HealthBar");
		healthBar.MaxValue = maxHp;

		if (GetNode<GameManager>("../Game Manager") != null)
		{
			gameManager = GetNode<GameManager>("../Game Manager");
			gameManager.Connect("lowerEnemyHp", this, nameof(lowerEnemyHpHandler));
		}

		if (GetTree().Root.GetNode<Node2D>("Main Scene") != null &&
			GetTree().Root.GetNode<Node2D>("Main Scene").GetNode<CanvasLayer>("CanvasLayer").GetNode<UI>("UI") != null)
		{
			ui = GetTree().Root.GetNode<Node2D>("Main Scene").GetNode<CanvasLayer>("CanvasLayer").GetNode<UI>("UI");
			GD.Print(ui.gameSectionSize);
		}





		//todo: #1 Will need to change
		size = GetViewportRect().Size;
		// GD.Print("Size " + size);
		//spawn segments
		spawnSegments();



		Godot.Collections.Array arr = head.GetNode<Node2D>("Segments").GetChildren();


		foreach (Node2D item in arr)
		{
			GD.Print(item.GetType());
			if (item.GetType().ToString() == "Godot.Sprite")
			{
				listOfSegments.Add((Sprite)item);
			}
		}

		playAreaSize = (ui != null) ? ui.gameSectionSize : size;

		// GD.Print($"Play Area Size: {playAreaSize}");
		playAreaPos = (ui != null) ? (size - playAreaSize) / 2f : Vector2.Zero;
		// GD.Print(playAreaPos);
		// playerZonePos = (ui != null) ? (size - ui.playerAreaSize) / 2f : Vector2.Zero;

		playerZonePos = (ui != null) ? new Vector2(playAreaPos.x, playAreaPos.y + (playAreaSize.y - ui.playerAreaSize.y)) : Vector2.Zero;



		randomPoint = new Vector2(rng.RandfRange(playAreaPos.x, playAreaPos.x + playAreaSize.x), rng.RandfRange(playAreaPos.y, playerZonePos.y));
		randomPointTimer.Connect("timeout", this, nameof(onRandomPointTimerTimeout));
		AddChild(randomPointTimer);
		randomPointTimer.Start(randomPointTime);

		AddChild(invincibilityTimer);
		invincibilityTimer.Connect("timeout", this, nameof(onInivncibilityTimerTimeout));
		invincibilityTimer.WaitTime = invincibilityCooldownTime;

		AddChild(projectileTimer);
		projectileTimer.Connect("timeout", this, nameof(onProjectileCooldown));

	}


	//  // Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(float delta)
	{
		// GD.Print($"Random val: {(int)Math.Round(rng.Randf())}");
		checkHealth();

		invincibilityBlink(delta);

		 if (isFirstProjectile)
            {
                // shootProjectile();
				isProjectileOnCooldown = true;
				projectileTimer.Start(1.5f);
				isFirstProjectile = false;
            }
		
		healthBar.Value = health;
		if (!isRandomPointOnCooldown)
		{
           
			// shootProjectile();
			randomPoint = new Vector2(rng.RandfRange(playAreaPos.x, playAreaPos.x + playAreaSize.x), rng.RandfRange(playAreaPos.y, playerZonePos.y));
			isRandomPointOnCooldown = true;
			randomPointTimer.Start(randomPointTime);

			// GD.Print($"Clamps: minX {playAreaPos.x}, max X{playAreaPos.x + playAreaSize.x} | minY: {playAreaPos.y}, maxY{playerZonePos.y}");
		}

        if (!isProjectileOnCooldown)
        {
            shootProjectile();
			isProjectileOnCooldown = true;
			projectileTimer.Start(projectileCooldownTime);
        }

		lerpWeight = rng.RandfRange(lerpRange[0], lerpRange[1]);
		head.GlobalPosition = head.GlobalPosition.LinearInterpolate(randomPoint, lerpWeight * delta);


		trail.Insert(0, head.GlobalPosition);

		listOfSegments[0].Position = listOfSegments[0].Position.LinearInterpolate(head.Position, 0.1f);

		if (trail.Count > 10000) trail.RemoveRange(10000, trail.Count - 10000);

		// for each segment, find the position `distance = (index + 1) * segmentSpacing` away from head along trail
		for (int i = 0; i < listOfSegments.Count; i++)
		{
			float targetDistance = (i + 1) * 20f;
			Vector2 pos = GetPointAlongTrail(targetDistance);
			// place each segment with GlobalPosition; convert to local if segments are children of same parent
			listOfSegments[i].GlobalPosition = pos;
		}

	}


	public void onProjectileCooldown()
    {
        isProjectileOnCooldown = false;
		projectileTimer.Stop();
    }


	public void spawnSegments()
	{
		int zIndex = this.ZIndex - 1;
		//lower each iteration;
		Vector2 size = head.Scale;
		Node2D segmentContainer = head.GetNode<Node2D>("Segments");
		for (int i = 0; i < numOfSegments; i++)
		{
			Node2D segment = segmentPackedScene.Instance<Node2D>();
			segment.ZIndex = zIndex;
			size *= 0.9f;
			segment.Scale = size;
			zIndex -= 1;
			segmentContainer.AddChild(segment);

		}
	}

	public void shootProjectile()
	{   //player location
		// Vector2 testPoint = new Vector2(500,500);
		Vector2 targetPoint = gameManager != null ? gameManager.player.GlobalPosition : new Vector2(500, 500);

		//fired from head
		Fireball fireball = fireballPackedScene.Instance<Fireball>();
		fireball.Position = head.GlobalPosition;

		//todo: have these edited and changing
		fireball.Scale = new Vector2(2, 2);
		// bool makebig = true;
		if(Math.Round(GD.Randf()* 5) % 5 == 0) //1 5 chance for big fireball
        {	
			GD.Print("1 and 5");
            fireball.Scale = new Vector2(1,1) * (int)GD.RandRange(3,5);
        }
		GD.Print($"Target " + targetPoint);
		float projectileLerpWeight = 0.01f;
		float projectileSpeed = (float)GD.RandRange(projectileRange[0], projectileRange[1]);
		fireball.instantiationParams(projectileLerpWeight, projectileSpeed, damage, shootingStyle, targetPoint);

		if (gameManager != null) fireball.Connect("playerHit", gameManager, "playerDamaged");
		GetTree().CurrentScene.AddChild(fireball);

		//approach player location - handled from the fireball script
		// fireball.GlobalPosition.LinearInterpolate(testPoint, 100f);
	}

	//todo: #3 understand this more, gen by AI
	private Vector2 GetPointAlongTrail(float targetDistance)
	{
		if (trail.Count == 0) return head.GlobalPosition;
		float acc = 0f;

		// iterate from newest (index 0) to older
		for (int i = 0; i < trail.Count - 1; i++)
		{
			float segLen = (trail[i] - trail[i + 1]).Length();
			if (acc + segLen >= targetDistance)
			{
				float remain = targetDistance - acc;
				float t = segLen <= 0 ? 0f : remain / segLen;
				// interpolate between trail[i] (closer to head) and trail[i+1] (further)
				return trail[i].LinearInterpolate(trail[i + 1], t);
			}
			acc += segLen;
		}

		// if trail isn't long enough yet, return the oldest point
		return trail[trail.Count - 1];
	}

	public void checkHealth()
	{
		if (health <= 0)
		{
			GD.Print("Enemy dead");
			//enemy process stops
			Node2D a = explosionAnimation.Instance<Node2D>();
			a.GetChild(0).GetChild<Node2D>(0).GlobalPosition = head.GlobalPosition;
			// a.GlobalPosition = head.GlobalPosition;
			SetProcess(false);
			//death animation plays
			AddChild(a);
			
			
			// AddChild(a);
			a.GetChild<AnimationPlayer>(0).Connect("animation_finished", this, nameof(deathAnimationDone));
			a.GetChild<AnimationPlayer>(0).Play("Explosion");
			//explodes w/ alot of explosions like metal slug

		}
	}


	public void deathAnimationDone(String name)
    {
		EmitSignal(nameof(enemyDead));
		QueueFree();
    }

	//Signal Handlers
	public void onRandomPointTimerTimeout()
	{
		GD.Print("Timer end");
		randomPointTimer.Stop();
		isRandomPointOnCooldown = false;

	}

	public void onInivncibilityTimerTimeout()
	{
		invincibilityTimer.Stop();
		isInvincible = false;
	}
	public void lowerEnemyHpHandler(float damage)
	{
		GD.Print($"Damaged for {damage}, Current health {health -= damage}");
		// if (!isInvincible)
		// {
		// 	isInvincible = true;
		// 	invincibilityTimer.Start();
		// 	GD.Print($"Damaged for {damage}, Current health {health -= damage}");

		// }

		//add invincibility frames
		//add blinking animation
		//
	}

	//todo: learn this
	float blinkTime = 0f;
	public void invincibilityBlink(float delta)
	{
		if (isInvincible)
		{

			blinkTime += delta;

			// Blink every 0.1 seconds
			if (blinkTime >= 0.1f)
			{
				blinkTime = 0f;

				// Toggle alpha between 1 and 0
				float newAlpha = (Modulate.a == 1f) ? 0f : 1f;

				Modulate = new Color(Modulate.r, Modulate.g, Modulate.b, newAlpha);
			}
		}
		else
		{
			// Reset back to normal if not invincible
			Modulate = new Color(1, 1, 1, 1);
		}
	}


	//affected by shot cooldown time.
	//if cooldown time is shorter than its default value, it will need to be 
	//set to the cooldown time.
	public void setInvincibilityTime(float time)
	{
		invincibilityCooldownTime = time;
	}

}
