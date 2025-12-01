using Godot;
using System;

public class SFXManager : AudioStreamPlayer
{
    AudioStream emptyGunSfx;
    AudioStream explosionSfx;
    AudioStream shotSfx;
    AudioStream levelUp;
    AudioStream confirm;


    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    { VolumeDb -= 10;
        emptyGunSfx = GD.Load<AudioStream>("res://Assets/Sounds/empty.wav");
        explosionSfx = GD.Load<AudioStream>("res://Assets/Sounds/explosion.wav");
        shotSfx = GD.Load<AudioStream>("res://Assets/Sounds/shot.wav");
        confirm = GD.Load<AudioStream>("res://Assets/Sounds/confirm.wav");

        // this.Stream = emptyGunSfx;

    }

    public void playEmptyGun()
    {
        Stream = emptyGunSfx;
        Play();
    }
    public void playConfirm()
    {
        Stream = confirm;
        Play();
    }

    public void playExplosion()
    {
        Stream = explosionSfx;
       
        Play();
    }

    public void playShotSfx()
    {
        Stream = shotSfx;
        Play();
    }

}
