using UnityEngine;

[System.Serializable]
public class Data
{
    public int health;
    public Vector3 playerPosition;
    public Quaternion playerRotation;
    public int movement;
    public Weapon playerWeapon;
    public Armor playerArmor;
    public bool isTutorialActive;
    public bool isRunActive;
}
