using System;
using System.Collections.Generic;

public static class Constants
{
    public const string HEALTH = "health";
    public const string SPEED = "speed";
    public const string DAMAGE = "damage";
    public const string SHOT_COOLDOWN = "shotCooldown";
    public const string SHOT_SIZE = "shotSize";


    public const string HEALTH_TEXT = "health";
    public const string SPEED_TEXT = "speed";
    public const string DAMAGE_TEXT = "damage";
    public const string SHOT_COOLDOWN_TEXT = "shot cooldown";
    public const string SHOT_SIZE_TEXT = "shot size";

    public static List<String> statList = new List<string>(){HEALTH, SPEED, DAMAGE, SHOT_COOLDOWN};
 
    public enum SHOOTING_STYLE
    {
        MOVETO = 1,
        LERP = 2,
        RANDOM = 3
    }

}