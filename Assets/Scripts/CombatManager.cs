using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.UI; 
using UnityEngine.SceneManagement;

public class CombatManager : MonoBehaviour
{
    [SerializeField] private UIManager uiManager;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private GiantManager giantManager;
    [SerializeField] private DataManager dataManager;
    private List<Enemy> enemies = new List<Enemy>();
    public Enemy enemy;

    // bools associated with checking if something has happened
    private bool isMovementDepleted = false;

    // buttons
    [SerializeField] private Button attackButton;
    [SerializeField] private Button fleeButton;
    [SerializeField] private Button convinceButton;
    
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

    void Start()
    {
        initializeEnemyList();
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
        // player attack
        int roll = rollDie(playerController.playerWeapon.weaponDie);
        if (playerWeakened) { roll = Mathf.Max(1, roll - 2); playerWeakened = false; }
        int damage = Mathf.Max(0, roll - rollDie(enemy.armor.armorDie));
        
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
        

        if (enemy.health <= 0) { // checks to see if the enemy is dead
            isBossFight = false;
            hasStartedBossFight = false;
            uiManager.disableCombatUI();
            uiManager.playerWalkOffscreen();
            uiManager.characterDeath(uiManager.enemyImage);
            uiManager.SendMessage($"The Slumbering Giant is {giantManager.getGiantCompassDirection()}", 100, Color.black, Screen.width / 2, -Screen.height / 8);
            uiManager.SetCompassDirection(giantManager.getGiantCompassDirection());
            replenishMovement();
            uiManager.lootEnemy();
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
        else if (!isBossFight)
        {
            giantManager.MoveGiant();
        }

        //Debug.Log("Lets get this punk!");
    }

    // attempts to run from the enemy when you click the flee button
    void flee() 
    {
        int fleeDie = rollDie(20) + rollDie((playerController.maxHealth/playerController.health) * 10);
        if (fleeDie >= 15) 
        {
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
        //Debug.Log("RUN AWWAAAAY RUN AWAAAAY!!!");
    }

    // attempts to convince the enemy when you click the convince button
    void convince()
    {
        int fleeDie = rollDie(20) + rollDie(playerController.playerWeapon.weaponDie);
        if (fleeDie >= 20) 
        {
            //uiManager.SendMessage("You Befriended Them!", 100, Color.green, Screen.width / 2, Screen.height / 4);
            giantManager.MoveGiant();
            isBossFight = false;
            hasStartedBossFight = false;
            uiManager.SendMessage($"The Slumbering Giant is {giantManager.getGiantCompassDirection()}", 100, Color.black, Screen.width / 2, -Screen.height / 8);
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

        giantManager.MoveGiant();
        //Debug.Log("I dont want to fight!");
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
        int damage = rollDie(enemy.weapon.weaponDie - playerController.playerArmor.armorDie);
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
        playerController.health -= damage;
        uiManager.SendMessage($"-{damage}", 100, Color.red, uiManager.playerImage.transform.position.x, 0);
        uiManager.attackAnimation(false);

        if (playerController.health <= 0) { // checks to see if the player is dead
            uiManager.characterDeath(uiManager.playerImage);
            uiManager.enemyWalkOffscreen();
            uiManager.disableCombatUI();
            if (dataManager != null) dataManager.ResetData();
            SceneManager.LoadScene(0);
            return;
        }
    }
    
    // creates a list of random enemies to fight
    void initializeEnemyList()
    {
        // parameters: name, health, maxHealth, weapon, armor
        Enemy slumberingGiant = new Enemy("Slumbering Giant", 10, 10, Gear.shortSword, Gear.leatherArmor); // keep the slumbering giant at index 0 of the list
        enemies.Add(slumberingGiant);
        Enemy fishMan = new Enemy("Fish Man", 3, 3, Gear.shortSword, Gear.noArmor);
        enemies.Add(fishMan);
        Enemy potMan = new Enemy("Pot Man", 3, 3, Gear.shortBow, Gear.leatherArmor);
        enemies.Add(potMan);
        Enemy potLady = new Enemy("Pot Lady", 3, 3, Gear.wand, Gear.noArmor);
        enemies.Add(potLady);
        Enemy traveler = new Enemy("Traveler", 4, 4, Gear.shortSword, Gear.leatherArmor);
        enemies.Add(traveler);
        Enemy rogueKnight = new Enemy("Rogue Knight", 5, 5, Gear.longSword, Gear.plateMail);
        enemies.Add(rogueKnight);
        Enemy barrelBoy = new Enemy("Barrel Boy", 2, 2, Gear.knife, Gear.leakyBarrel);
        enemies.Add(barrelBoy);
        Enemy jester = new Enemy("Jester", 2, 2, Gear.bootSpikes, Gear.fiveOfDiamonds);
        enemies.Add(jester);
        Enemy sawMan = new Enemy("Saw Man", 2, 2, Gear.saw, Gear.shieldMask);
        enemies.Add(sawMan);
    }

    public void setNewEnemy()
    {
        isBossFight = false;
        enemy = new Enemy(enemies[Random.Range(1, enemies.Count)]);
        uiManager.resetEnemyImage();
    }

    public void GiantCombat()
    {
        if (hasStartedBossFight) return;
        hasStartedBossFight = true;

        uiManager.enableCombatUI();
        enemy = new Enemy(enemies[0]);
        enemy.maxHealth = 24;
        enemy.health = 24;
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

    public Enemy(string name, int health, int maxHealth, Weapon weapon, Armor armor) 
    {
        this.name = name;
        this.health = health;
        this.maxHealth = maxHealth;
        this.weapon = weapon;
        this.armor = armor;
    }

    public Enemy(Enemy otherEnemy) 
    {
        this.name = otherEnemy.name;
        this.health = otherEnemy.health;
        this.maxHealth = otherEnemy.maxHealth;
        this.weapon = otherEnemy.weapon;
        this.armor = otherEnemy.armor;
    }
}

