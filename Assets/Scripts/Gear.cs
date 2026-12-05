using UnityEngine;

public class Gear
{
    // Weapons
    public static readonly Weapon noWeapon = new Weapon("Nothing", 0);
    public static readonly Weapon shortSword = new Weapon("Short Sword", 6);
    public static readonly Weapon shortBow = new Weapon("Short Bow", 6);
    public static readonly Weapon knife = new Weapon("Knife", 4);
    public static readonly Weapon bootSpikes = new Weapon("Boot Spikes", 8);
    public static readonly Weapon wand = new Weapon("Wand", 10);
    public static readonly Weapon longSword = new Weapon("Long Swords", 8);
    public static readonly Weapon saw = new Weapon("Saw", 8);
    public static readonly Weapon crossbow = new Weapon("Crossbow", 7);
    public static readonly Weapon fishingRod = new Weapon("Fishing Rod", 6);
    public static readonly Weapon joeBident = new Weapon("Bident", 7);
    public static readonly Weapon trident = new Weapon("Trident", 8);
    public static readonly Weapon flute = new Weapon("Flute", 15);
    public static readonly Weapon cryingBaby = new Weapon("Crying Baby", 20);
    public static readonly Weapon babyOnAStick = new Weapon("Baby on a Stick", 24);
    public static readonly Weapon staff = new Weapon("Staff", 5);
    public static readonly Weapon scissors = new Weapon("Scissors", 7);
    public static readonly Weapon slipper = new Weapon("Slipper", 1);
    public static readonly Weapon potSmasher = new Weapon("Pot Smasher", 8);
    public static readonly Weapon brush = new Weapon("Brush", 2);
    public static readonly Weapon drums = new Weapon("Drums", 5);
    public static readonly Weapon halberd = new Weapon("Halberd", 9);
    public static readonly Weapon violin = new Weapon("Violin", 7);
    public static readonly Weapon twig = new Weapon("twig", 3);
    

    // Armor
    public static readonly Armor noArmor = new Armor("Nothing", 0);
    public static readonly Armor leatherArmor = new Armor("Leather Armor", 6);
    public static readonly Armor leakyBarrel = new Armor("Leaky Barrel", 4);
    public static readonly Armor fiveOfDiamonds = new Armor("5 of Diamonds", 15);
    public static readonly Armor plateMail = new Armor("Plate Mail", 8);
    public static readonly Armor shieldMask = new Armor("Shield Mask", 8);
    public static readonly Armor cloak = new Armor("Cloak", 5);
    public static readonly Armor feetGloves = new Armor("Feet Gloves", 3);
    public static readonly Armor bellHelm = new Armor("Bell Helm", 10);
    public static readonly Armor stilts = new Armor("Stilts", 9);
    public static readonly Armor polkaDotCloak = new Armor("Polka Dot Cloak", 15);
    public static readonly Armor smokeHat = new Armor("Smokey Hat", 20);
    public static readonly Armor threatOfTreason = new Armor("Threat of Treason", 30);
    public static readonly Armor potArmor = new Armor("Pot Armor", 8);
    public static readonly Armor shell = new Armor("Shell", 16);
    public static readonly Armor otherTwig = new Armor("'Twig'", 3);
}

[System.Serializable]
public class Weapon
{
    public string name;
    public int weaponDie;
    
    public Weapon(string name, int weaponDie) 
    {
        this.name = name;
        this.weaponDie = weaponDie;
    }

    public Weapon(Weapon otherEnemy) 
    {
        this.name = otherEnemy.name;
        this.weaponDie = otherEnemy.weaponDie;
    }
}

[System.Serializable]
public class Armor
{
    public string name;
    public int armorDie;
    
    public Armor(string name, int armorDie) 
    {
        this.name = name;
        this.armorDie = armorDie;
    }

    public Armor(Armor otherEnemy) 
    {
        this.name = otherEnemy.name;
        this.armorDie = otherEnemy.armorDie;
    }
}
