using Godot;
using System;

public class Crosshair : Node2D
{
    // Declare member variables here. Examples:
    // private int a = 2;
    // private string b = "text";
    RichTextLabel rtl;

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        rtl = GetNode<RichTextLabel>("RichTextLabel");
        // Input.WarpMousePosition(new Vector2(0, 0));
        //InputEventMouseMotion.rela
        Input.MouseMode = Input.MouseModeEnum.Captured;
        // Input.MouseMode = Input.MouseModeEnum.ConfinedHidden;
        Position = GetViewportRect().Size / 2f;
    }


    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseMotion motion)
        {
            // Move crosshair using *relative* mouse motion
            Position += motion.Relative;
            //* Sensitivity;

            // Clamp inside viewport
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
