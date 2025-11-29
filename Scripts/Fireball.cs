using Godot;
using System;

public class Fireball : Node2D
{
    GameManager gameManager;
    public Vector2 target {get;set;}
    //controls how fast it will approach the object, test around with this
    float lerpWeight = 0.01f;
    float speed = 10f;
    float damage = 10;
    Vector2 targetYMod;
    Area2D area2D;

    [Signal]
    public delegate void playerHit(float damage);
    public override void _Ready()
    {
        // if(GetTree().Root.GetNode<Node2D>("MainScene") != null 
        // && GetTree().Root.GetNode<Node2D>("MainScene").GetNode<GameManager>("Game Manager") != null)
        // {
        //     gameManager = GetTree().Root.GetNode<Node2D>("MainScene").GetNode<GameManager>("Game Manager");
        // }

        GD.Print(GetViewportRect().Size);
        GD.Print("Spawn Point " + GlobalPosition);
        targetYMod = new Vector2(target.x, target.y + 300);

        area2D = GetNode<Sprite>("Fireball").GetNode<Area2D>("Area2D");
        area2D.Connect("body_entered", this, nameof(onBodyEntered));
        // GlobalPosition = GlobalPosition.LinearInterpolate(new Vector2(500, 500), .01f);
    }

    //  // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(float delta)
    {

        //1. Lerp toward point until close then switch to basic pos manipulation
        //2. Change Direction and Manipulate from there
        //3. Switch to using a physics based node and go from there?
       


        //set the y position to -200 or so under the player's y position
        // GlobalPosition = GlobalPosition.LinearInterpolate(targetYMod, lerpWeight);

        //todo: implement both
        //mvoes while slowing
        // GlobalPosition = GlobalPosition.LinearInterpolate(targetYMod, lerpWeight);
        //moves withot slowing
        GlobalPosition = GlobalPosition.MoveToward(targetYMod,speed);

        if (GlobalPosition.x > 1024
        || GlobalPosition.y > 600
        || GlobalPosition.x < -10
        || GlobalPosition.y < -10)
        {
            QueueFree();
        }
    }


    public void onBodyEntered(Node node)
    {
        // GD.Print("Body " + node.Name);
        if(node.Name == "Player")
        {
            GD.Print("Player Hit");
            EmitSignal("playerHit", damage);
            // gameManager.playerDamaged(damage);

        }
    }
}
