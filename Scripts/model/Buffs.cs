

public class Buffs
{
    //should only be the constants 
    public string stat;
    public float value;
    //if no, is additive
    public bool isMulitplicative;


    public Buffs(string stat, float value, bool isMulitplicative)
    {
        this.stat = stat;
        this.value = value;
        this.isMulitplicative = isMulitplicative;
    }

}