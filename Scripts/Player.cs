using Godot;
using System;

public class Player : KinematicBody2D
{
    // Declare member variables here. Examples:
    // private int a = 2;
    // private string b = "text";

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {

    }

    public override void _Input(InputEvent @event)
    {


        //very basic movement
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


//  // Called every frame. 'delta' is the elapsed time since the previous frame.
    //  public override void _Process(float delta)
    //  {
    //      
    //  }
}
