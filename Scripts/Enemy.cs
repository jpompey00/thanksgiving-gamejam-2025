using Godot;
using System;
using System.Collections;
using System.Collections.Generic;
// using System.Collections.Generic;

public class Enemy : Node2D
{
	// Declare member variables here. Examples:
	// private int a = 2;
	// private string b = "text";
	List<Sprite> listOfSegments = new List<Sprite>();
	Sprite head;

	List<Vector2> trail = new List<Vector2>();
	RandomNumberGenerator rng = new RandomNumberGenerator();
	Vector2 size;
	Timer pointTimer = new Timer();
	float pointTime = 1000f;
	Boolean pointTimerBool = false;
	Vector2 randomPoint;

	[Export]
	float lerpWeight = 0.85f;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		head = GetNode<Sprite>("Head");
 		size = GetViewportRect().Size;
		GD.Print(size);
		

		Godot.Collections.Array arr = head.GetChildren();
		// GD.Print(arr);
		foreach (Node2D item in arr)
		{
			GD.Print(item.GetType());
			if (item.GetType().ToString() == "Godot.Sprite")
			{
				listOfSegments.Add((Sprite)item);
			}
		}

		randomPoint = new Vector2(rng.RandfRange(0,size.x),rng.RandfRange(0, size.y));
		pointTimer.Connect("timeout", this, nameof(OnTimerTimeout));
		AddChild(pointTimer);
		pointTimer.Start(2);
		// timer.Connect("timeout", this, nameof(OnTimerTimeout));
	}

	public void OnTimerTimeout()
    {
        GD.Print("Timer end");
		pointTimer.Stop();
		pointTimerBool =true ;
		
    }
	//  // Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(float delta)
	{
		if (pointTimerBool)
        {
        //   GD.Print($"Random coordinates: ({}, {)");
		  randomPoint = new Vector2(rng.RandfRange(0,size.x),rng.RandfRange(0, size.y));
		  pointTimerBool = false;  
		  pointTimer.Start(1);
        } 

		// head.Position += new Vector2(1, 0) * 200f * delta;
		head.GlobalPosition= head.GlobalPosition.LinearInterpolate(randomPoint, lerpWeight * delta);
		
		//thinking i will need to clear the trail as the random position changes. 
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
}
