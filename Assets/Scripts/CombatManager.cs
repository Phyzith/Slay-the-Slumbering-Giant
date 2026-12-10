using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI; 
using UnityEngine.SceneManagement;
using DG.Tweening;

public class CombatManager : MonoBehaviour
{
    [SerializeField] private UIManager uiManager;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private GiantManager giantManager;
    [SerializeField] private DataManager dataManager;
    [SerializeField] private AudioManager audioManager;

    private List<Enemy> enemies = new List<Enemy>();
    public Enemy enemy;

    // bools associated with checking if something has happened
    private bool isMovementDepleted = false;

    // buttons
    [SerializeField] private Button attackButton;
    [SerializeField] private Button fleeButton;
    [SerializeField] private Button convinceButton;

    // thresholds
    public int FLEE_THRESHOLD = 15;
    public int CONVINCE_THRESHOLD = 20;

    // consts
    public int ENEMY_DEBUF = 3;
    
    // Boss variables
    public bool isBossFight = false;
    private int bossPhase = 1;
    private int turnCount = 0;
    private bool playerWeakened = false;

    // Cooldowns & Telegraph
    private string nextBossMove = "Swipe";
    private int cdBoulder = 0;
    private int cdRoar = 0;
    private int cdShatter = 0;
    
    public bool hasStartedBossFight = false;
    public bool enemyLooted = false;

    public Image giantImage;

    //                          Name                            MaxHealth   Health  Weapon              Armor                   Spawn Chances
    Enemy[] plainsEnemies =    {new Enemy("Teapot Man",         4,          4,      Gear.knife,         Gear.potArmor,          9),
                                new Enemy("Barrel Boy",         2,          2,      Gear.knife,         Gear.leakyBarrel,       9),
                                //new Enemy("Pot Lady",           3,          3,      Gear.wand,          Gear.noArmor,           6),
                                new Enemy("Rogue Knight",       5,          5,      Gear.longSword,     Gear.plateMail,         6),
                                new Enemy("Saw Man",            2,          2,      Gear.saw,           Gear.shieldMask,        7),
                                new Enemy("Flute Creature",     4,          4,      Gear.flute,         Gear.noArmor,           7),
                                new Enemy("King of the Hills",  5,          5,      Gear.slipper,       Gear.threatOfTreason,   3),
                                new Enemy("Pot Father",         10,         10,     Gear.potSmasher,    Gear.potArmor,          5),
                                new Enemy("Doll Creature",      4,          4,      Gear.noWeapon,      Gear.potArmor,          6),
                                new Enemy("Elephant Man",       5,          5,      Gear.trident,       Gear.stilts,            6)
                                };
    
    Enemy[] pathEnemies =      {new Enemy("Traveler",           4,          4,      Gear.shortSword,    Gear.leatherArmor,      7),
                                new Enemy("Jester",             2,          2,      Gear.bootSpikes,    Gear.fiveOfDiamonds,    3),
                                new Enemy("Bandit",             3,          3,      Gear.knife,         Gear.cloak,             8),
                                new Enemy("Heretic",            4,          4,      Gear.staff,         Gear.cloak,             8),
                                new Enemy("Hermit",             5,          5,      Gear.scissors,      Gear.leatherArmor,      8),
                                new Enemy("Rogue Bard",         4,          4,      Gear.drums,         Gear.cloak,             7),
                                new Enemy("Rogue Smith",        6,          6,      Gear.shortSword,    Gear.leatherArmor,      7),
                                new Enemy("String Creature",    5,          5,      Gear.violin,        Gear.noArmor,           5),
                                new Enemy("Shielded Shaman",      8,          8,      Gear.halberd,       Gear.shieldMask,        3)
                                };
                        
    Enemy[] forestEnemies =    {new Enemy("Pot Man",            3,          3,      Gear.shortBow,      Gear.leatherArmor,      7),
                                new Enemy("Forest Mother",      10,         15,     Gear.cryingBaby,    Gear.polkaDotCloak,     2),
                                new Enemy("Frog Shaman",        10,         10,     Gear.babyOnAStick,  Gear.smokeHat,          2),
                                new Enemy("Grassling",          2,          2,      Gear.noWeapon,      Gear.noArmor,           8),
                                new Enemy("Pot Head",           3,          3,      Gear.brush,         Gear.noArmor,           7),
                                new Enemy("Stumpling",          4,          4,      Gear.knife,         Gear.smokeHat,          8),
                                new Enemy("Snail Man",          3,          3,      Gear.noWeapon,      Gear.shell,             5),
                                new Enemy("Twigling",           5,          5,      Gear.twig,          Gear.leatherArmor,      8),
                                new Enemy("Bell Boy",           3,          3,      Gear.joeBident,     Gear.bellHelm,          8),
                                };
    
    Enemy[] seaEnemies =       {new Enemy("Fish Man",           3,          3,      Gear.shortSword,    Gear.noArmor,           8),
                                new Enemy("Baracuda with a Bow",4,          4,      Gear.crossbow,      Gear.leatherArmor,      6),
                                new Enemy("Beach Creature",     2,          2,      Gear.fishingRod,    Gear.noArmor,           6),
                                new Enemy("Fish Father",        8,          8,      Gear.longSword,     Gear.plateMail,         3),
                                new Enemy("Mariner",            6,          6,      Gear.scissors,      Gear.cloak,             6)
                                };

    Enemy slumberingGiant =     new Enemy("Slumbering Giant",   10,         10,     Gear.shortSword,    Gear.leatherArmor,      10);

    void Start()
    {
        attackButton.onClick.AddListener(attack);
        fleeButton.onClick.AddListener(flee);
        convinceButton.onClick.AddListener(convince);
    }

    void Update()
    {
        checkMovementDepleted();
    }

    void checkMovementDepleted() 
    {
        if (playerController.playerMovement <= 0)
        {
            if (!isMovementDepleted)
            {
                isMovementDepleted = true;
                uiManager.enableCombatUI();
            }
        }
        else
        {
            isMovementDepleted = false;
        }
    }

    int rollDie(int numSides) {return Random.Range(1, numSides + 1);} // rolls a dice of with numSides sides

    // attacks the enemy when you click the attack button
    async void attack() 
    {
        if (uiManager.canCombat) 
        {
            uiManager.canCombat = false;

            // player attack
            audioManager.PlayAudio(playerController.playerWeapon.weaponSound);
            Debug.Log($"Playing: {playerController.playerWeapon.weaponSound}");
            int roll = rollDie(playerController.playerWeapon.weaponDie);
            if (playerWeakened) { roll = Mathf.Max(1, roll - 2); playerWeakened = false; }
            int damage = Mathf.Max(0, roll - rollDie(enemy.armor.armorDie) + rollDie(ENEMY_DEBUF));
            
            bool staggered = false;
            if (isBossFight && nextBossMove == "Earthshatter")
            {
                damage *= 2;
                staggered = true;
                uiManager.SendMessage("COUNTERED! 2x Damage & Staggered!", 100, Color.cyan, Screen.width / 2, Screen.height / 4);
            }
            
            enemy.health -= damage;
            uiManager.SendMessage($"-{damage}", 100, Color.red, uiManager.enemyImage.transform.position.x, 0);
            uiManager.attackAnimation(true);
            await Awaitable.WaitForSecondsAsync(1.0f, destroyCancellationToken);
            uiManager.canCombat = true;
            

            if (enemy.health <= 0) { // checks to see if the enemy is dead
                audioManager.SetMusicWithHex(playerController.getHexNameFromLocation());
                isBossFight = false;
                hasStartedBossFight = false;
                uiManager.disableCombatUI();
                uiManager.playerWalkOffscreen();
                uiManager.characterDeath(uiManager.enemyImage);
                giantManager.MoveGiant();
                uiManager.SendMessage($"The Slumbering Giant is {giantManager.getGiantCompassDirection()}", 100, Color.black, Screen.width / 2, -Screen.height / 3);
                uiManager.SetCompassDirection(giantManager.getGiantCompassDirection());
                replenishMovement();

                if (enemy.name == "Slumbering Giant")
                {
                    giantManager.giantCell = new Vector3Int(-9999, -9999, -9999);
                    uiManager.enableVictoryUI();
                }

                if (enemyLooted == false)
                {
                    //await Awaitable.WaitForSecondsAsync(UIManager.DEATH_DURATION, destroyCancellationToken);
                    uiManager.lootEnemy();
                    enemyLooted = true;
                }

                return;
            }
            
            // 3 phases
            if (isBossFight)
            {
                if (bossPhase == 1 && enemy.health <= enemy.maxHealth * 0.66f)
                {
                    bossPhase = 2;
                    uiManager.SendMessage("PHASE 2: The Giant Awakens!", 100, Color.magenta, Screen.width / 2, Screen.height / 3);
                }
                else if (bossPhase == 2 && enemy.health <= enemy.maxHealth * 0.33f)
                {
                    bossPhase = 3;
                    uiManager.SendMessage("PHASE 3: The Giant is Frenzied!", 100, Color.magenta, Screen.width / 2, Screen.height / 3);
                }
            }

            // enemy attack
            if (!staggered) enemyAttack();

            // cooldowns and timers
            if (isBossFight && playerController.health > 0)
            {
                turnCount++;
                if (cdBoulder > 0) cdBoulder--;
                if (cdRoar > 0) cdRoar--;
                if (cdShatter > 0) cdShatter--;

                if (turnCount == 10)
                    uiManager.SendMessage("ENRAGED! Giant deals 2x damage!", 100, Color.red, Screen.width / 2, Screen.height / 3);

                PickNextBossMove();
            }
        }
    }

    // attempts to run from the enemy when you click the flee button
    void flee() 
    {
        if (uiManager.canCombat)
        {
            int fleeDie = rollDie(20) + rollDie((playerController.maxHealth/playerController.health) * 10);
            if (fleeDie >= 15) 
            {
                audioManager.SetMusicWithHex(playerController.getHexNameFromLocation());
                uiManager.SendMessage($"You Escaped the {enemy.name}!", 100, Color.green, Screen.width / 2, -Screen.height / 8);
                giantManager.MoveGiant();
                isBossFight = false;
                hasStartedBossFight = false;
                uiManager.disableCombatUI();
                uiManager.playerWalkOffscreen();
                uiManager.enemyWalkOffscreen();
                replenishMovement();
            } else 
            {
                uiManager.SendMessage("You Aren't Able to Get Away!", 100, Color.red, Screen.width / 2, Screen.height / 8);
                enemyAttack();
            }
        }
    }

    // attempts to convince the enemy when you click the convince button
    void convince()
    {
        if (uiManager.canCombat)
            {
                int fleeDie = rollDie(20) + rollDie(playerController.playerWeapon.weaponDie);
            if (fleeDie >= 20) 
            {
                //uiManager.SendMessage("You Befriended Them!", 100, Color.green, Screen.width / 2, Screen.height / 4);
                audioManager.SetMusicWithHex(playerController.getHexNameFromLocation());
                giantManager.MoveGiant();
                isBossFight = false;
                hasStartedBossFight = false;
                uiManager.SendMessage($"The Slumbering Giant is {giantManager.getGiantCompassDirection()}", 100, Color.black, Screen.width / 2, -Screen.height / 3);
                uiManager.SetCompassDirection(giantManager.getGiantCompassDirection());
                uiManager.disableCombatUI();
                uiManager.playerWalkOffscreen();
                uiManager.enemyWalkOffscreen();
                replenishMovement();
            } else 
            {
                uiManager.SendMessage("They Aren't Friendly!", 100, Color.red, Screen.width / 2, Screen.height / 8);
                enemyAttack();
            }
        }
    }

    void PickNextBossMove()
    {
        if (bossPhase >= 2 && cdShatter == 0)
        {
            nextBossMove = "Earthshatter";
            cdShatter = 4;
            uiManager.SendMessage("Giant winds up Earthshatter! (Attack to Counter!)", 100, Color.yellow, Screen.width / 2, Screen.height / 4);
        }
        else if (cdRoar == 0)
        {
            nextBossMove = "Deafening Roar";
            cdRoar = 3;
            uiManager.SendMessage("Giant inhales for a Deafening Roar!", 100, Color.yellow, Screen.width / 2, Screen.height / 4);
        }
        else if (cdBoulder == 0)
        {
            nextBossMove = "Boulder Toss";
            cdBoulder = 2;
            uiManager.SendMessage("Giant grabs a Boulder!", 100, Color.yellow, Screen.width / 2, Screen.height / 4);
        }
        else
        {
            nextBossMove = "Swipe";
            uiManager.SendMessage("Giant prepares a Swipe.", 100, Color.yellow, Screen.width / 2, Screen.height / 4);
        }
    }
    
    // the enemy attacks the player
    void enemyAttack() 
    {
        uiManager.canCombat = false;
        audioManager.PlayAudio(enemy.weapon.weaponSound);

        int damage = rollDie(enemy.weapon.weaponDie) - rollDie(playerController.playerArmor.armorDie) - rollDie(ENEMY_DEBUF);
        if (isBossFight) {
            damage = 0;
            int baseDmg = rollDie(enemy.weapon.weaponDie) + (bossPhase - 1); // +1 dmg per phase
            int armor = rollDie(playerController.playerArmor.armorDie);
            
            // 4 attack patterns
            if (nextBossMove == "Swipe") damage = Mathf.Max(1, baseDmg - armor);
            else if (nextBossMove == "Boulder Toss") damage = baseDmg; // Ignores armor
            else if (nextBossMove == "Deafening Roar") { damage = 1; playerWeakened = true; }
            else if (nextBossMove == "Earthshatter") damage = Mathf.Max(2, (baseDmg * 2) - armor);

            // enrage (turns 10+)
            if (turnCount >= 10) damage *= 2;
        }
        if (damage >= 0) {playerController.health -= damage;} else {damage = 0;}
        uiManager.SendMessage($"-{damage}", 100, Color.red, uiManager.playerImage.transform.position.x, 0);

        uiManager.attackAnimation(false);

        if (playerController.health <= 0) { // checks to see if the player is dead
            uiManager.characterDeath(uiManager.playerImage);
            uiManager.enemyWalkOffscreen();
            uiManager.disableCombatUI();
            uiManager.enableDeathUI(enemy);
            if (dataManager != null)
            {
                dataManager.ResetData();
                dataManager.isRunActive = false;
            }
            //SceneManager.LoadScene(0);
            return;
        }
    }

    public void setNewEnemy(TileBase hex)
    {
        enemyLooted = false;
        switch (hex.name)
        {
            case "PlainsHex":
                enemy = chooseEnemy(plainsEnemies);
                break;
            case "PathHex":
            case "CityHex":
                enemy = chooseEnemy(pathEnemies);
                break;
            case "ForestHex":
                enemy = chooseEnemy(forestEnemies);
                break;
            case "SeaHex":
                enemy = chooseEnemy(seaEnemies);
                break;
            default:
                Debug.LogWarning($"Unknown hex name: '{hex.name}'");
                enemy = chooseEnemy(plainsEnemies);
                break;
        }

        if (hex is Tile tile)
        {
            uiManager.enemyImage.color = tile.color;
        }

        isBossFight = false;
        uiManager.resetEnemyImage();
    }

    public Enemy chooseEnemy(Enemy[] enemies)
    {
        int totalWeight = 0;

        foreach (Enemy enemy in enemies)
        {
            totalWeight += enemy.spawnChances;
        }

        float randomValue = Random.Range(0, totalWeight);

        foreach (Enemy enemy in enemies)
        {
            if (randomValue < enemy.spawnChances)
            {
                return new Enemy(enemy);
            }
            randomValue -= enemy.spawnChances;
        }

        return new Enemy(enemies[0]);
    }

    public void GiantCombat()
    {
        if (hasStartedBossFight) return;
        hasStartedBossFight = true;

        uiManager.resetEnemyImage();
        uiManager.enableCombatUI();
        audioManager.SetBackgroundMusic("AcrossTheRealm");
        enemy = new Enemy(slumberingGiant);
        uiManager.loadCharacterSprites("Slumbering Giant");
        uiManager.enemyImage.DOFade(1f, 0f); 
        enemy.maxHealth = 16;
        enemy.health = 16;
        isBossFight = true;
        bossPhase = 1;
        turnCount = 0;
        playerWeakened = false;
        cdBoulder = 1;
        cdRoar = 2;
        cdShatter = 3;

        PickNextBossMove();
    }

    private void replenishMovement() {playerController.playerMovement = Mathf.Min(playerController.playerMovement += playerController.maxPlayerMovement, playerController.maxPlayerMovement);}
}

[System.Serializable]
public class Enemy
{
    public string name;
    public int maxHealth;
    public int health;
    public Weapon weapon;
    public Armor armor;
    public AudioClip weaponSound;
    public int spawnChances;

    public Enemy(string name, int health, int maxHealth, Weapon weapon, Armor armor, int spawnChances) 
    {
        this.name = name;
        this.health = health;
        this.maxHealth = maxHealth;
        this.weapon = weapon;
        this.armor = armor;
        this.spawnChances = spawnChances;
    }

    public Enemy(Enemy otherEnemy) 
    {
        this.name = otherEnemy.name;
        this.maxHealth = otherEnemy.maxHealth;
        this.health = otherEnemy.maxHealth;
        this.weapon = otherEnemy.weapon;
        this.armor = otherEnemy.armor;
        this.spawnChances = otherEnemy.spawnChances;
    }
}

