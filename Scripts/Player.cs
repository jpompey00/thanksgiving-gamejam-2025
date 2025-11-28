using Godot;
using System;

public class Player : KinematicBody2D
{

	public override void _Ready()
	{

	}

	public override void _Input(InputEvent @event)
	{


		//very basic movement
		//todo: #9 make this smoother.
		if (@event.IsAction("Left"))
		{
			GD.Print("Left Pressed");
			Position = new Vector2(Position.x - 10, Position.y);
		}
		else if (@event.IsAction("Right"))
		{
			GD.Print("Right pressed");
			Position = new Vector2(Position.x + 10, Position.y);
		}

		Vector2 size = GetViewportRect().Size;

		  Position = new Vector2(
			Mathf.Clamp(Position.x, 0, size.x),
				Mathf.Clamp(Position.y, 0, size.y)
			);
	}



}
