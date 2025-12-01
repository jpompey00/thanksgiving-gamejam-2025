using Godot;
using System;

public class Crosshair : Node2D
{

    //will need to add detection logic.
    RichTextLabel rtl;
    Vector2 areaSize;
    UI ui;
    Vector2 scale;

    bool isLocked = false;
    // Vector2 size;
    public bool isOpeningMessagePopup = false;

    bool isOncooldown = false;
    Timer cooldownTimer = new Timer();
    float cooldownLength;

    Color originalColor;

    bool isMouseMode = false;

    SFXManager sfxManager;



    [Signal]
    public delegate void mouseButtonClicked();
    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        sfxManager = GetTree().Root.GetNode<Node2D>("Main Scene").GetNode<SFXManager>("SFX Manager");
        scale = Scale;

        cooldownTimer.Connect("timeout", this, nameof(onShotCooldown));
        AddChild(cooldownTimer);

        originalColor = Modulate;

        //todo: make all node calls that dont' need to be relative, not.
        // GD.Print(GetTree().Root.GetChild(0).Name);
        if (GetTree().Root.GetNode<Node2D>("Main Scene").GetNode<CanvasLayer>("CanvasLayer").GetNode<UI>("UI") != null)
        {
            ui = GetTree().Root.GetNode<Node2D>("Main Scene").GetNode<CanvasLayer>("CanvasLayer").GetNode<UI>("UI");
            // GD.Print(ui);
        }
        //Will need to be changed to the actual play area when that's set up
        areaSize = (ui != null) ? ui.gameSectionSize / 2f : GetViewportRect().Size / 2f;


        rtl = GetNode<RichTextLabel>("RichTextLabel");
        // Input.MouseMode = Input.MouseModeEnum.Captured;
        // Input.SetCustomMouseCursor(null);
        // Input.MouseMode = Input.MouseModeEnum.ConfinedHidden;

        Position = areaSize;
    }

    public void mouseModeToggle()
    {
        isMouseMode = !isMouseMode;
        if (!isMouseMode)
        {
            //hide cursor
            Visible = true;
            isLocked = false;
            //release mouse
            Input.MouseMode = Input.MouseModeEnum.Captured;
        }
        else
        {
            //show cursor
            Visible = false;
            Input.MouseMode = Input.MouseModeEnum.Visible;
            //capture mouse
        }
    }

    public void shotFired(float shotCooldown)
    { //start a timer
      //handle if cooldown timer is 0
        cooldownLength = shotCooldown;
        cooldownTimer.Start(shotCooldown);
        isOncooldown = true;
        Modulate = new Color(1, 0, 0); // full red instantly
        //module the sprite by the same time
        //lerp probably.
        //set the shot sound to a click click
    }
    public void onShotCooldown()
    {

        isOncooldown = false;
        GD.Print("shot off cooldown");
        cooldownTimer.Stop();
    }

    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseButton mb && mb.IsPressed() && !isLocked && !isMouseMode)
        {
            if (isOpeningMessagePopup)
            {
                //emit signal 
                isOpeningMessagePopup = false;
                EmitSignal("mouseButtonClicked");
            }
            // Request pointer lock (will hide cursor and give relative motion)
            Input.MouseMode = Input.MouseModeEnum.Captured;
            isLocked = true;
            
            //todo: check for the input mode, if the player loses focus, then pause the game
        }
        if (@event is InputEventMouseMotion motion && !isMouseMode)
        {
            // Move crosshair using *relative* mouse motion
            Position += motion.Relative;



            // Determine play area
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


            rtl.Text = $"{Position.x},{Position.y}";
        }

        if (@event is InputEventMouseButton mouseButton && mouseButton.IsActionPressed("LClick") && !isMouseMode)
        {
            if (!isOncooldown)
            {
                sfxManager.playShotSfx();
                EmitSignal("mouseButtonClicked");
            }
            else
            {
                sfxManager.playEmptyGun();
                GD.Print("Shot on cooldown");
            }
        }
    }


    public override void _Process(float delta)
    {
        if (isOncooldown)
        {
            float t = 1f - (cooldownTimer.TimeLeft / cooldownLength);
            Modulate = new Color(1, 0, 0).LinearInterpolate(originalColor, t);
        }
    }


    public void setScale(Vector2 v2)
    {
        scale = v2;
        Scale = scale;
    }

    public Vector2 getScale()
    {
        return scale;
    }

}
