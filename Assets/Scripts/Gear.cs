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


    // Armor
    public static readonly Armor noArmor = new Armor("Nothing", 0);
    public static readonly Armor leatherArmor = new Armor("Leather Armor", 6);
    public static readonly Armor leakyBarrel = new Armor("Leaky Barrel", 4);
    public static readonly Armor fiveOfDiamonds = new Armor("5 of Diamonds", 10);
    public static readonly Armor plateMail = new Armor("Plate Mail", 8);
    public static readonly Armor shieldMask = new Armor("Shield Mask", 8);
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
