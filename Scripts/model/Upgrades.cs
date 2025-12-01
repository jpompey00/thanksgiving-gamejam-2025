public class Upgrades : Godot.Object
{
    //likely used for cards and stuff
    public Buffs buffs;
    public Debuffs debuffs;

    public Upgrades(Buffs buffs, Debuffs debuffs)
    {
        this.buffs = buffs;
        this.debuffs = debuffs;
    }

}