using UnityEngine;

public class Gear
{
    //private AudioManager audioManager;

    // public void TriggerAlert()
    // {
    //     audioManager = Object.FindFirstObjectByType<AudioManager>();
    // }

    // Weapons
    public static readonly Weapon noWeapon = new Weapon("Nothing", 0, null);
    public static readonly Weapon shortSword = new Weapon("Short Sword", 6, "Slash");
    public static readonly Weapon shortBow = new Weapon("Short Bow", 6, "Shoot");
    public static readonly Weapon knife = new Weapon("Knife", 4, "Stab");
    public static readonly Weapon bootSpikes = new Weapon("Boot Spikes", 8, "Slash");
    public static readonly Weapon wand = new Weapon("Wand", 10, "Magic");
    public static readonly Weapon longSword = new Weapon("Long Swords", 8, "Slash");
    public static readonly Weapon saw = new Weapon("Saw", 8, "Saw");
    public static readonly Weapon crossbow = new Weapon("Crossbow", 7, "Shot");
    public static readonly Weapon fishingRod = new Weapon("Fishing Rod", 6, "Slash");
    public static readonly Weapon joeBident = new Weapon("Bident", 7, "Stab");
    public static readonly Weapon trident = new Weapon("Trident", 8, "Stab");
    public static readonly Weapon flute = new Weapon("Flute", 15, "Slash");
    public static readonly Weapon cryingBaby = new Weapon("Crying Baby", 20, "Thunk");
    public static readonly Weapon babyOnAStick = new Weapon("Baby on a Stick", 24, "Thunk");
    public static readonly Weapon staff = new Weapon("Staff", 5, "Thunk");
    public static readonly Weapon scissors = new Weapon("Scissors", 7, "Snip");
    public static readonly Weapon slipper = new Weapon("Slipper", 1, "Thunk");
    public static readonly Weapon potSmasher = new Weapon("Pot Smasher", 8, "Bludgeon");
    public static readonly Weapon brush = new Weapon("Brush", 2, "Thunk");
    public static readonly Weapon drums = new Weapon("Drums", 5, "Drum");
    public static readonly Weapon halberd = new Weapon("Halberd", 9, "Slash");
    public static readonly Weapon violin = new Weapon("Violin", 7, "Violin");
    public static readonly Weapon twig = new Weapon("Twig", 3, "Thunk");
    

    // Armor
    public static readonly Armor noArmor = new Armor("Nothing", 0);
    public static readonly Armor leatherArmor = new Armor("Leather Armor", 6);
    public static readonly Armor leakyBarrel = new Armor("Leaky Barrel", 2);
    public static readonly Armor fiveOfDiamonds = new Armor("5 of Diamonds", 13);
    public static readonly Armor plateMail = new Armor("Plate Mail", 9);
    public static readonly Armor shieldMask = new Armor("Shield Mask", 7);
    public static readonly Armor cloak = new Armor("Cloak", 3);
    public static readonly Armor feetGloves = new Armor("Feet Gloves", 2);
    public static readonly Armor bellHelm = new Armor("Bell Helm", 8);
    public static readonly Armor stilts = new Armor("Stilts", 5);
    public static readonly Armor polkaDotCloak = new Armor("Polka Dot Cloak", 10);
    public static readonly Armor smokeHat = new Armor("Smokey Hat", 10);
    public static readonly Armor threatOfTreason = new Armor("Threat of Treason", 20);
    public static readonly Armor potArmor = new Armor("Pot Armor", 7);
    public static readonly Armor shell = new Armor("Shell", 12);
    public static readonly Armor otherTwig = new Armor("'Twig'", 3);
}

[System.Serializable]
public class Weapon
{
    public string name;
    public int weaponDie;
    public string weaponSound;
    
    public Weapon(string name, int weaponDie, string weaponSound) 
    {
        this.name = name;
        this.weaponDie = weaponDie;
        this.weaponSound = weaponSound;
    }

    public Weapon(Weapon otherEnemy) 
    {
        this.name = otherEnemy.name;
        this.weaponDie = otherEnemy.weaponDie;
        this.weaponSound = otherEnemy.weaponSound;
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
