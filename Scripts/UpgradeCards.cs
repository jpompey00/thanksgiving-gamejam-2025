using Godot;
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.WindowsRuntime;

public class UpgradeCards : Button
{
    Upgrades upgradeStorage;
    TextureRect textureRect;
    RichTextLabel richTextLabel;
    Panel textBox;
    Panel textRectPanel;
    Texture texture;
    

    [Signal]
    public delegate void selectedUpgrade(Upgrades i);

    public void setUpgrades(Upgrades upgrades)
    {
        upgradeStorage = upgrades;

    }

    public void setText()
    {
        string text = $"[color=green]Buff\n{mapStatToText(upgradeStorage.buffs.stat)}\n{mapValues(null, upgradeStorage.buffs)}[/color]\n[color=red]Debuff\n{mapStatToText(upgradeStorage.debuffs.stat)}\n{mapValues(upgradeStorage.debuffs,null)}[/color]\nFor [color=blue]{upgradeStorage.debuffs.turnsLeft}[/color] turns";
        // string text = "test";
        richTextLabel.BbcodeText = text;
    }

    public void onInintialize(Upgrades upgrades = null)
    {
        // GD.Print(upgrades);
        setUpgrades(upgrades);
        // GD.Print($"upgrade set: {upgrade.buffs.stat}");
        setText();
        
    }
    
    public void pressedHandler()
    {
        EmitSignal("selectedUpgrade", upgradeStorage);
    }

    public override void _Ready()
    { 
        Connect("pressed", this, nameof(pressedHandler));

        textBox = GetNode<Panel>("Panel").GetNode<VBoxContainer>("VBoxContainer")
            .GetNode<Control>("Description").GetNode<Panel>("Text Box");
        textRectPanel = GetNode<Panel>("Panel").GetNode<VBoxContainer>("VBoxContainer")
        .GetNode<Control>("Picture").GetNode<Panel>("Panel");
        textureRect = textRectPanel.GetNode<TextureRect>("TexureRect");

        textureRect.Expand = true;
        textureRect.StretchMode = TextureRect.StretchModeEnum.ScaleOnExpand;
        


        richTextLabel = textBox .GetNode<RichTextLabel>("Description Box");

        richTextLabel.BbcodeEnabled = true;
        richTextLabel.BbcodeText = "lorem ipsumlorem ipsumlorem ipsumlorem ipsumlorem ipsumlorem ipsumlorem ipsumlorem ipsumlorem ipsumlorem ipsumlorem ipsumlorem ipsumlorem ipsumlorem ipsumlorem ipsumlorem ipsumlorem ipsumlorem ipsumlorem ipsumlorem ipsumlorem ipsumlorem ipsumlorem ipsum";
        
        int val = (int)Math.Round(GD.RandRange(1,5));
        texture = GD.Load<Texture>($"res://Assets/Art/Icons/Icons_0{val}.png");

        textureRect.Texture = texture;
 

        //         Buffs buff = new Buffs(Constants.HEALTH, .20f, true);
        // Debuffs debuffs = new Debuffs(Constants.SPEED, 10, false, 2);
        // Upgrades testUpgrade = new Upgrades(buff, debuffs);

        richTextLabel.RectSize = textBox.RectSize;

        // setUpgrades(testUpgrade);
        // setText();
    }

    public string mapStatToText(string stat)
    {
        switch (stat)
		{
			case Constants.HEALTH:
            return Constants.HEALTH_TEXT;
			case Constants.SPEED:
            return Constants.SPEED_TEXT;
			case Constants.DAMAGE:
            return Constants.DAMAGE_TEXT;
			case Constants.SHOT_COOLDOWN:
			return Constants.SHOT_COOLDOWN_TEXT;
			default:
				return "";
		}
    }

    public string mapValues(Debuffs debuffs = null, Buffs buffs = null)
    {
        float value = 0;
        bool isMulitplicative = false;
        string result = "";
        if (debuffs != null)
        {  
            value = debuffs.value;
            isMulitplicative = debuffs.isMulitplicative;
            if(debuffs.stat == Constants.SHOT_COOLDOWN)
            {
                result = "+";   
            }
            else
            {
                result = "-";
            }
  
        }
        else if(buffs != null)
        {
            value = buffs.value;
            isMulitplicative = buffs.isMulitplicative;
            if(buffs.stat == Constants.SHOT_COOLDOWN)
            {
                result = "-";   
            }
            else
            {
                result = "+";
            }
        }

        if (isMulitplicative)
        {
            result = result + Math.Round(value * 100, 0).ToString() + "%";
        }
        else
        {
            result = result + value.ToString();
        }

        return result;
    }


    public void testButton()
    {
        // GD.Print(upgradeStorage.buffs.stat);
    }
    public override void _Process(float delta)
    {
        if(richTextLabel.RectSize != textBox.RectSize)
        {
            richTextLabel.RectSize = textBox.RectSize;
        }
        if(textRectPanel.RectSize != textureRect.RectSize)
        {
            textureRect.RectSize = textRectPanel.RectSize;
        }
    }

}
