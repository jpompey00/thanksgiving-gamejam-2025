using Godot;
using System;

public class Crosshair : Node2D
{


    RichTextLabel rtl;

    Vector2 areaSize;
    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        //Will need to be changed to the actual play area when that's set up
        areaSize = GetViewportRect().Size / 2f;
        
        rtl = GetNode<RichTextLabel>("RichTextLabel");
        Input.MouseMode = Input.MouseModeEnum.Captured;
        
        Position = areaSize;
    }


    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseMotion motion)
        {
            // Move crosshair using *relative* mouse motion
            Position += motion.Relative;
            

            // Clamp inside viewport
            //todo: this will need to be changed to the actual game view when thats done
            Vector2 size = GetViewportRect().Size;
            // GD.Print(size);

            Position = new Vector2(
            Mathf.Clamp(Position.x, 0, size.x),
                Mathf.Clamp(Position.y, 0, size.y)
            );

            rtl.Text = $"{Position.x},{Position.y}";
        }
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    // public override void _Process(float delta)
    // {
    //     // GD.Print(GetGlobalMousePosition());
    //     // Position = GetLocalMousePosition();
    //     Position = GetViewport().GetMousePosition();


    // }
}
