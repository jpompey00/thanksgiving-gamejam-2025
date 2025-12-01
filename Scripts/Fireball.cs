using Godot;
using System;

public class Fireball : Node2D
{

    //values will need to change
    //need init function
    float lerpWeight = 0.01f;
    float speed = 10f;
    public float damage = 10;
    public int shootingStyle { get; set; }
    public Vector2 target { get; set; }

    //no need to access
    private Vector2 targetYMod;
    private Area2D area2D;

    RandomNumberGenerator rng = new RandomNumberGenerator();


    [Signal]
    public delegate void playerHit(float damage);

    public void instantiationParams(float _lerpWeight = 0.01f, float _speed = 10, float _damage = 10, int _shootingStyle = 1, Vector2 _target = default)
    {
        this.lerpWeight = _lerpWeight;
        this.speed = _speed;
        this.damage = _damage;
        this.shootingStyle = _shootingStyle;
        this.target = _target;
    }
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
    private Vector2 travelDir = Vector2.Zero;
    //  // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(float delta)
    {

        //set the y position to -200 or so under the player's y position
        // GlobalPosition = GlobalPosition.LinearInterpolate(targetYMod, lerpWeight);

        //todo: implement both
        //mvoes while slowing
        // GlobalPosition = GlobalPosition.LinearInterpolate(targetYMod, lerpWeight);
        //moves withot slowing
        // GlobalPosition = GlobalPosition.MoveToward(targetYMod,speed);

        // switch (shootingStyle)
        // {

        //     case 2: //lerp
        //     GlobalPosition = GlobalPosition.LinearInterpolate(targetYMod, lerpWeight);
        //     break;

        //     case 3: //random
        //     rng.Randomize();
        //     int res = (int)Math.Round(rng.Randf());
        //     shootingStyle = res == 0 ? 1 : 2;
        //     GD.Print("Result : " + res + (shootingStyle == 1 ? " MoveTo" : " Lerp"));
        //     break;

        //     default: //moveto 1 or any other
        //     GlobalPosition = GlobalPosition.MoveToward(targetYMod,speed);
        //     break;
        // }


        switch (shootingStyle)
        {
            case 2: // Lerp = “track once, then continue straight”
                if (travelDir == Vector2.Zero)
                    travelDir = (target - GlobalPosition).Normalized();

                GlobalPosition += travelDir * speed * 60 * delta;
                break;

            case 3: // Random re-assign shooting style
                rng.Randomize();
                int res = (int)Math.Round(rng.Randf());
                shootingStyle = res == 0 ? 1 : 2;
                GD.Print("Result : " + res + (shootingStyle == 1 ? " MoveTo" : " Lerp"));
                break;

            default: // MoveTo = also “track once, then go straight”
                if (travelDir == Vector2.Zero)
                    travelDir = (target - GlobalPosition).Normalized();

                GlobalPosition += travelDir * speed * 60 * delta ;
                break;
        }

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
        if (node.Name == "Player")
        {
            GD.Print("Player Hit");
            EmitSignal("playerHit", damage);

        }
    }
}
