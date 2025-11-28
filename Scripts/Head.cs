using Godot;
using System;

public class Head : Sprite
{
    /*
    Connect the area 2d
    detect when a hit is done to it
    -> add cooldown timer for the hit
    -> send the signal to the Enemy script to handle the logic
    -> may not need to be a signal, may just be able to connect the scripts then call a function
    -> multiple things dont need to interact w/ the signal right?
    signal -> enemyDamaged


    */
    [Signal]
    public delegate void damaged();
    [Signal]
    public delegate void crosshairNotOnEnemy();
    [Signal]
    public delegate void crosshairOnEnemy();

    Area2D hitbox;
    public override void _Ready()
    {
        hitbox = GetNode<Area2D>("Hitbox");
        hitbox.Connect("area_entered", this, nameof(onAreaEntered));
        hitbox.Connect("area_exited", this, nameof(onAreaExited));
        //hook up that signal
    }


    public void onAreaEntered(Area2D area)
    {
        //this will print out crosshair
        //should emit signal telling that the enemy has been highlighted
        //will have a gamemanager acting as the hub for signals and gamelogic.
        // GD.Print("Entered : " + area.GetParent().Name); 
        EmitSignal("crosshairOnEnemy");

    }
    public void onAreaExited(Area2D area)
    {
        // GD.Print("Exited : " + area.GetParent().Name); 
        EmitSignal("crosshairNotOnEnemy");

    }

    public String test()
    {
        // GD.Print("Test");
        return "Test";
    }

//  // Called every frame. 'delta' is the elapsed time since the previous frame.
//  public override void _Process(float delta)
//  {
//      
//  }
}
