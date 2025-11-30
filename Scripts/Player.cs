using Godot;
using System;

public class Player : KinematicBody2D
{
	//stats to be changed and upgraded
	//plan out upgrades
	public float health = 100;
	float speed = 250f;
	float damage;
	float shotCooldown;
	
	
	UI ui;
	Vector2 areaSize;
	
	


	float minX;
	float maxX;
	float minY;
	float maxY;
	public override void _Ready()
	{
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
		health -= damage;
    }

}
