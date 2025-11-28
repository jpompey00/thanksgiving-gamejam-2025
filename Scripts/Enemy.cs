using Godot;
using System;
using System.Collections;
using System.Collections.Generic;
// using System.Collections.Generic;

public class Enemy : Node2D
{
	//Game Manager
	GameManager gameManager;

	ProgressBar healthBar;
	//stats
	public float health = 100f;


	//these are going to change to their own objects with their own scripts
	List<Sprite> listOfSegments = new List<Sprite>();
	Head head;

	List<Vector2> trail = new List<Vector2>();
	RandomNumberGenerator rng = new RandomNumberGenerator();
	//todo: #1 change this to the actual viewport after UI is setup
	Vector2 size;
	Timer randomPointTimer = new Timer();
	float randomPointTime = 2;
	Boolean isRandomPointOnCooldown = true;
	Vector2 randomPoint;

	Timer invincibilityTimer = new Timer();
	float invincibilityCooldownTime = 1.5f;
	[Export]
	Boolean isInvincible = false;


	[Export]
	float lerpWeight = 0.85f;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		// health = 100f;

		if (GetNode<GameManager>("../Game Manager") != null)
		{
			gameManager = GetNode<GameManager>("../Game Manager");
			gameManager.Connect("lowerEnemyHp", this, nameof(lowerEnemyHpHandler));
		}

		healthBar = GetChild(0).GetNode<ProgressBar>("HealthBar");


		head = GetNode<Head>("Head");

		//todo: #1 Will need to change
		size = GetViewportRect().Size;
		GD.Print(size);


		Godot.Collections.Array arr = head.GetNode<Node2D>("Segments").GetChildren();


		foreach (Node2D item in arr)
		{
			GD.Print(item.GetType());
			if (item.GetType().ToString() == "Godot.Sprite")
			{
				listOfSegments.Add((Sprite)item);
			}
		}

		randomPoint = new Vector2(rng.RandfRange(0, size.x), rng.RandfRange(0, size.y));
		randomPointTimer.Connect("timeout", this, nameof(onRandomPointTimerTimeout));
		AddChild(randomPointTimer);
		randomPointTimer.Start(randomPointTime);

		AddChild(invincibilityTimer);
		invincibilityTimer.Connect("timeout", this, nameof(onInivncibilityTimerTimeout));
		invincibilityTimer.WaitTime = invincibilityCooldownTime;
	}


	//  // Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(float delta)
	{
		checkHealth();

		invincibilityBlink(delta);


		healthBar.Value = health;
		if (!isRandomPointOnCooldown)
		{
			//   GD.Print($"Random coordinates: ({}, {)");
			randomPoint = new Vector2(rng.RandfRange(0, size.x), rng.RandfRange(0, size.y));
			isRandomPointOnCooldown = true;
			randomPointTimer.Start(1);
		}


		head.GlobalPosition = head.GlobalPosition.LinearInterpolate(randomPoint, lerpWeight * delta);

		//thinking i will need to clear the trail as the random position changes.
		//update: seems like I wont 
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
			SetProcess(false);
		}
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
	public void lowerEnemyHpHandler()
	{
		if (!isInvincible)
		{
			isInvincible = true;
			invincibilityTimer.Start();
			GD.Print($"Damaged for {10}, Current health {health -= 10}");

		}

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

}
