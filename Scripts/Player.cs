using Godot;
using System;

public class Player : KinematicBody2D
{
	UI ui;
	Vector2 areaSize;
	public float health = 100;

	public override void _Ready()
	{
		if (GetTree().Root.GetNode<Node2D>("Main Scene").GetNode<CanvasLayer>("CanvasLayer").GetNode<UI>("UI") != null)
		{
			ui = GetTree().Root.GetNode<Node2D>("Main Scene").GetNode<CanvasLayer>("CanvasLayer").GetNode<UI>("UI");
			// GD.Print(ui);
		}
		//Will need to be changed to the actual play area when that's set up
		areaSize = (ui != null) ? ui.gameSectionSize / 2f : GetViewportRect().Size / 2f;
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


		Vector2 viewportSize = GetViewportRect().Size;

		Vector2 playAreaSize = (ui != null) ? ui.gameSectionSize : viewportSize;

		Vector2 playAreaPos = (ui != null) ? (viewportSize - playAreaSize) / 2f : Vector2.Zero;
		// Vector2 playAreaSize = ui.gameSectionSize;
		float minX = playAreaPos.x;
		float maxX = playAreaPos.x + playAreaSize.x;
		float minY = playAreaPos.y;
		float maxY = playAreaPos.y + playAreaSize.y;

		Position = new Vector2(
			Mathf.Clamp(Position.x, minX, maxX),
			Mathf.Clamp(Position.y, minY, maxY)
		);

	}



}
