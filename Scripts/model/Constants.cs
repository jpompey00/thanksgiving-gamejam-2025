using System;
using System.Collections.Generic;
using Godot;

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

    private static readonly string[] Titles = {
        "Unit", "Mech", "X-", "Neo", "Cyber", "Proto", "RX-", "Omega", "Alpha"
    };

    private static readonly string[] Names = {
        "Vortex", "Prime", "Nova", "Raptor", "Titan", "Circuit", "Hex", "Pulse", "Omega", "Falcon"
    };

    private static readonly Random rng = new Random();

    public static string GetRandomName(Enemy enemy)
    {
        // Pick base name
        string title = Titles[rng.Next(Titles.Length)];
        string name = Names[rng.Next(Names.Length)];

        // Determine epithet based on stats
        string epithet = DetermineEpithet(enemy.numOfSegments, enemy.maxHp, enemy.randomPointTime, (int)enemy.damage);

        return $"{title} {name} {epithet}";
    }

    private static string DetermineEpithet(
        int segments, float health, float movementInterval, int damageAmount)
    {
        // Default epithet
        string result = "the Standard";

        // Prioritize different aspects
        //  if (health >= 300f) result = "the Durable";
       

        if (segments >= 7)  result = "the Long";

        if (damageAmount >= 20) result = "the Damaging";

        if (movementInterval < 1f) result = "the Fast";
        
        if(segments <= 2) result = "the Short";

        if(Math.Round(GD.Randf()* 8) % 8 == 0) result = "the Stupid";
       

        return result;
    }

}