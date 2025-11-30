public class Debuffs
{
    //should only be the constants 
    public string stat;
    public float value;
    //if no, is additive (add the negative)
    public bool isMulitplicative;
    public int turnsLeft;

    //the original value before the debuff
    //recalculate this if some debuff expires
    // public float orignalValue;

    public Debuffs(string stat, float value, bool isMulitplicative, int turnsLeft)
    {
        this.stat = stat;
        this.value = value;
        this.isMulitplicative = isMulitplicative;
        this.turnsLeft = turnsLeft;
    }
}