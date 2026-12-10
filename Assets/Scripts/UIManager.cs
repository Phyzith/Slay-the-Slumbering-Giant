using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Tilemaps;
using TMPro;
using DG.Tweening;
using System.Collections.Generic;

public class UIManager : MonoBehaviour
{

// -- VARIABLES --------------------

    // Managers
    [SerializeField] private PlayerController playerController;
    [SerializeField] private CombatManager combatManager;
    [SerializeField] private GiantManager giantManager;
    [SerializeField] private AudioManager audioManager;
    [SerializeField] private DataManager dataManager;

    // UI
    [SerializeField] private GameObject backgroundPanel;
    [SerializeField] private Slider playerHealthSlider;
    [SerializeField] private TMP_Text playerHealthText;
    [SerializeField] public Image playerImage;
    [SerializeField] private Slider enemyHealthSlider;
    [SerializeField] private TMP_Text enemyHealthText;
    [SerializeField] public Image enemyImage;
    [SerializeField] private Slider movementSlider;
    [SerializeField] private TMP_Text movementText;
    [SerializeField] private GameObject gearCardTemplate;
    [SerializeField] private Transform gearPanel;
    [SerializeField] private GameObject lootCardTemplate;
    [SerializeField] private Transform lootPanel;
    [SerializeField] private CanvasGroup lootCanvas;
    [SerializeField] private GameObject toolbarPanel;
    [SerializeField] private Canvas explorationUI;
    [SerializeField] private Canvas combatUI;
    [SerializeField] private TMP_Text messageUI;
    [SerializeField] private GameObject pauseUI;
    [SerializeField] private GameObject pauseWeaponCardUI;
    [SerializeField] private GameObject pauseArmorCardUI;
    [SerializeField] private GameObject tutorialUI;
    [SerializeField] private GameObject combatTutorialUI;
    [SerializeField] private GameObject compassUI;
    [SerializeField] private GameObject compassArrowUI;
    [SerializeField] public Button convinceButton;
    [SerializeField] public Button fleeButton;
    [SerializeField] public Button combatButton;
    [SerializeField] private TMP_Text convincePercentUI;
    [SerializeField] private TMP_Text fleePercentUI;
    [SerializeField] private TMP_Text combatPercentUI;
    [SerializeField] private CanvasGroup deathUI;
    [SerializeField] private TMP_Text deathText;
    [SerializeField] private CanvasGroup victoryUI;
    [SerializeField] public CanvasGroup prologueUI;

    // Cards
    private Dictionary<GearType, GameObject> equippedCards = new();

    // Types of Gear
    public enum GearType { Weapon, Armor }

    // Constants
    public float UI_MOVE_DISTANCE = 9999f;
    public float CHAR_WALK_DURATION = 5f;
    public float UI_MOVE_DURATION = .25f;
    public float ATTACK_ANIM_DURATION = .25f;
    public float ATTACK_ANIM_SIZE_MULT = 2f;
    //public float CHAR_OFFSCREEN_X = 1200f; 
    public float SLIDER_SPEED = 1;
    public const float DEATH_DURATION = 2;

    // Original Position Saves
    // private Vector3 toolbarPanelOrigPos;
    // private Vector3 playerHealthSliderOrigPos;
    // private Vector3 playerHealthTextOrigPos;
    // private Vector3 enemyHealthSliderOrigPos;
    // private Vector3 enemyHealthTextOrigPos;

    // Original Position Saves
    private RectTransform canvasRect;
    private RectTransform toolbarRect;
    private RectTransform enemySliderRect;
    private Vector2 toolbarPanelOrigPos;
    private Vector2 enemyHealthSliderOrigPos;

    // Offscreen distances, computed from the current canvas sizeF
    private float OffscreenX => canvasRect.rect.width;
    private float OffscreenY => canvasRect.rect.height;
    private float CharOffscreenX => canvasRect.rect.width * 0.5f + enemyImage.rectTransform.rect.width;

    // Character Original Data
    private Color enemyImageOrigColor;
    private Quaternion enemyImageOrigRot;
    private Vector2 enemyImageOrigPos;
    private Vector2 playerImageOrigPos;

    // Other
    private int combatUIVersion;
    int numLootCards = 0;
    public static bool isPaused = false;
    public bool isTutorialActive = true;
    public bool isPrologueActive = true;
    public bool canCombat = true;
    private bool isDeathUIActive = false;

// -- START --------------------

    void Start() 
    {
        if (isTutorialActive)
        {
            tutorialUI.SetActive(true);
        }

        // equips the starting weapons
        EquipGearCard(GearType.Weapon, playerController.playerWeapon.name, $"Deals 1 to {playerController.playerWeapon.weaponDie} Damage");
        EquipGearCard(GearType.Armor, playerController.playerArmor.name, $"Protects against 1 to {playerController.playerWeapon.weaponDie} Damage");

        // sets the original position of all the combat ui
        /*
        toolbarPanelOrigPos = toolbarPanel.transform.position;
        playerHealthSliderOrigPos = playerHealthSlider.transform.position;
        playerHealthTextOrigPos = playerHealthText.transform.position;
        playerImageOrigPos = playerImage.rectTransform.anchoredPosition;
        enemyHealthSliderOrigPos = enemyHealthSlider.transform.position;
        enemyHealthTextOrigPos = enemyHealthText.transform.position;
        enemyImageOrigPos = enemyImage.rectTransform.anchoredPosition;
        */

        // cache rects
        canvasRect      = (RectTransform)combatUI.transform;
        toolbarRect     = (RectTransform)toolbarPanel.transform;
        enemySliderRect = (RectTransform)enemyHealthSlider.transform;

        // sets the original (anchored) position of all the combat ui
        toolbarPanelOrigPos      = toolbarRect.anchoredPosition;
        enemyHealthSliderOrigPos = enemySliderRect.anchoredPosition;
        playerImageOrigPos       = playerImage.rectTransform.anchoredPosition;
        enemyImageOrigPos        = enemyImage.rectTransform.anchoredPosition;

        // sets character image original data
        enemyImageOrigColor = enemyImage.color;
        enemyImageOrigRot = enemyImage.rectTransform.localRotation;

        // disables all of the combat ui
        HideCombatUI();     
    }

// -- UPDATES --------------------

    void Update()
    {
        updateMovementUI();
        updatePlayerHealthUI();
        updateEnemyHealthUI();

        updatePercentUI();

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    void updateMovementUI() 
    {
        float percentMovement = (float)playerController.playerMovement/(float)playerController.maxPlayerMovement;

        movementSlider.value = Mathf.MoveTowards(movementSlider.value, percentMovement, SLIDER_SPEED * Time.deltaTime);
        movementText.text = $"{playerController.playerMovement} / {playerController.maxPlayerMovement} Movement";
    }

    void updatePlayerHealthUI() 
    {
        float percentHealth = (float)playerController.health/(float)playerController.maxHealth;

        playerHealthSlider.value = Mathf.MoveTowards(playerHealthSlider.value, percentHealth, SLIDER_SPEED * Time.deltaTime);
        playerHealthText.text = $"{playerController.health} / {playerController.maxHealth} Health";
    }

    void updateEnemyHealthUI()
    {
        float percentHealth = (float)combatManager.enemy.health/(float)combatManager.enemy.maxHealth;

        enemyHealthSlider.value = Mathf.MoveTowards(enemyHealthSlider.value, percentHealth, SLIDER_SPEED * Time.deltaTime);
        enemyHealthText.text = $"{combatManager.enemy.name}: {combatManager.enemy.health} / {combatManager.enemy.maxHealth} Health";
    }

    void updatePercentUI()
    {
        //int convincePercent = Mathf.RoundToInt(((20f-combatManager.CONVINCE_THRESHOLD+1f)+((playerController.playerWeapon.weaponDie+1f)/2f)/(combatManager.CONVINCE_THRESHOLD))*100f);
        int convincePercent = Mathf.RoundToInt(((20f - combatManager.CONVINCE_THRESHOLD + 1f + ((playerController.playerWeapon.weaponDie + 1f) / 2f)) / combatManager.CONVINCE_THRESHOLD) * 100f);
        convincePercentUI.text = $"{convincePercent}%";
        setPercentColor(convincePercent, convincePercentUI);

        int fleePercent = Mathf.RoundToInt((((20f - combatManager.FLEE_THRESHOLD + 1f) + ((playerController.health))) / combatManager.FLEE_THRESHOLD) * 100f);
        fleePercentUI.text = $"{fleePercent}%";
        setPercentColor(fleePercent, fleePercentUI);
    }

    void setPercentColor(int percent, TMP_Text text)
    {
        if (percent <= 25)
        {
            text.color = Color.red;
        } else if (percent <= 50)
        {
            text.color = Color.orange;
        } else if (percent <= 75)
        {
            text.color = Color.yellow;
        } else 
        {
            text.color = Color.green;
        }
    }

// -- CARDS --------------------

    public GameObject createGearCard(string name, string description) 
    {
        GameObject gearCard = Instantiate(gearCardTemplate, gearPanel);
        
        Transform nameText = gearCard.transform.Find("Name");
        Transform descriptionText = gearCard.transform.Find("Description");

        if (nameText != null) {nameText.GetComponent<TMP_Text>().text = name;}
        if (descriptionText != null) {descriptionText.GetComponent<TMP_Text>().text = description;}

        return gearCard;
    }

    public void EquipGearCard(GearType type, string name, string description)
    {
        if (equippedCards.TryGetValue(type, out var old) && old != null)
            Destroy(old);

        equippedCards[type] = createGearCard(name, description);
    }

    private void createLootCard(GearType type, string name, string description, object item)
    {
        if (name != "Nothing") 
        {
            numLootCards++;
            GameObject lootCard = Instantiate(lootCardTemplate, lootPanel);

            var nameText = lootCard.transform.Find("Name")?.GetComponent<TMP_Text>();
            var descriptionText = lootCard.transform.Find("Description")?.GetComponent<TMP_Text>();
            Button claimButton = lootCard.transform.Find("ClaimButton").GetComponent<Button>();
            Button discardButton = lootCard.transform.Find("DiscardButton").GetComponent<Button>();

            if (nameText != null) nameText.text = name;
            if (descriptionText != null) descriptionText.text = description;

            claimButton.onClick.AddListener(() =>
            {
                Debug.Log($"Claim clicked: {type}");
                numLootCards--;
                if (numLootCards == 0) {playerController.canExplore = true;}
                OnClaimClicked(type, lootCard, name, description, item);
            });
            discardButton.onClick.AddListener(() => 
            {
                numLootCards--;
                if (numLootCards == 0) {playerController.canExplore = true;}
                Destroy(lootCard);
            });
        }
    }

    private void OnClaimClicked(GearType type, GameObject lootCard, string name, string description, object item)
    {
        // Remove the old card for this slot only
        if (equippedCards.TryGetValue(type, out var old) && old != null)
            Destroy(old);

        EquipGearCard(type, name, description);

        switch (type)
        {
            case GearType.Weapon:
                var w = (Weapon)item;
                playerController.playerWeapon = new Weapon(w.name, w.weaponDie, w.weaponSound);
                break;
            case GearType.Armor:
                var a = (Armor)item;
                playerController.playerArmor = new Armor(a.name, a.armorDie); // adjust to your class
                break;
        }

        Destroy(lootCard);
    }

// -- CHARACTER ANIMATION --------------------

    public void attackAnimation(bool isPlayer)
    {
        int direction;
        Image character;

        if (isPlayer) 
        {
            direction = 1;
            character = playerImage;
        } else {
            direction = -1;
            character = enemyImage;
        }

        // Vector3 origPosition = character.transform.position;
        // Vector3 origScale = character.transform.localScale;

        RectTransform rect = character.rectTransform;
        Vector2 origPosition = rect.anchoredPosition;
        Vector3 origScale = rect.localScale;
        float lunge = 100f * direction;

        // Sequence seq = DOTween.Sequence();
        // seq.Append(character.transform.DOMove(character.transform.position + new Vector3(100 * direction, 0, 0), ATTACK_ANIM_DURATION/2).SetEase(Ease.InOutQuad));
        // seq.Join(character.transform.DOScale(origScale * ATTACK_ANIM_SIZE_MULT, ATTACK_ANIM_DURATION/2));
        // seq.Append(character.transform.DOMove(origPosition, ATTACK_ANIM_DURATION/2).SetEase(Ease.InOutQuad));
        // seq.Join(character.transform.DOScale(origScale, ATTACK_ANIM_DURATION/2));

        Sequence seq = DOTween.Sequence();
        seq.Append(rect.DOAnchorPos(origPosition + new Vector2(lunge, 0), ATTACK_ANIM_DURATION / 2).SetEase(Ease.InOutQuad));
        seq.Join(rect.DOScale(origScale * ATTACK_ANIM_SIZE_MULT, ATTACK_ANIM_DURATION / 2));
        seq.Append(rect.DOAnchorPos(origPosition, ATTACK_ANIM_DURATION / 2).SetEase(Ease.InOutQuad));
        seq.Join(rect.DOScale(origScale, ATTACK_ANIM_DURATION / 2));

        seq.OnComplete(() => {
            canCombat = true;
        });
    }

    private void characterWalk(Image character, float targetX, float groundY, int numHops, float hopHeight, float duration, bool isWalkingIn)
    {
        if (numHops <= 0) return;

        DisableAllCombatButtons();

        RectTransform rect = character.rectTransform;
        rect.DOKill(); // kill any walk already running on this character

        float startX = rect.anchoredPosition.x;
        float hopDuration = duration / numHops;

        Sequence seq = DOTween.Sequence();

        float volume = 0f;

        if (isWalkingIn) {
            volume = -.5f;
        } else {
            volume = .5f;
        }

        for (int i = 1; i <= numHops; i++)
        {
            int hopIndex = i; // Capture the current index for the callback

            float hopStartX = Mathf.Lerp(startX, targetX, (i - 1) / (float)numHops);
            float hopEndX   = Mathf.Lerp(startX, targetX, i / (float)numHops);

            Tween hopTween = DOTween.To(
                () => 0f,
                t => rect.anchoredPosition = new Vector2(
                    Mathf.Lerp(hopStartX, hopEndX, t),
                    groundY + Mathf.Sin(t * Mathf.PI) * hopHeight),
                1f,
                hopDuration)
                .SetEase(Ease.Linear);

            // Only attach the bounce sound to hops before the last one
            if (hopIndex < numHops)
            {
                hopTween.OnComplete(() => 
                {
                    audioManager.PlayAudio("Bounce", volume);
                    if (isWalkingIn) {
                        volume += 0.2f;
                    } else {
                        volume -= 0.2f;
                    }
                });
            }

            seq.Append(hopTween);
        }

        seq.SetTarget(rect);                  // lets rect.DOKill() find it
        seq.SetLink(character.gameObject);
        seq.OnComplete(() => 
        {
            EnableAllCombatButtons();
            rect.anchoredPosition = new Vector2(targetX, groundY); // snaps to the ground
            canCombat = true;
        });
    }

    public void resetEnemyImage()
    {
        enemyImage.DOKill();                      // kills the death sequence (targets the Image)
        enemyImage.rectTransform.DOKill();        // kills walk/attack tweens on the rect

        enemyImage.rectTransform.anchoredPosition = enemyImageOrigPos;
        enemyImage.rectTransform.localRotation    = enemyImageOrigRot;

        // enemyImage.color = enemyImageOrigColor;
        // enemyImage.color = playerController.getCurrentHexColor();

        Color c = playerController.getCurrentHexColor();
        c.a = 1f;                                 // undo any fade from the death animation
        enemyImage.color = c;
    }

    public void enemyWalkOffscreen() {characterWalk(enemyImage,  CharOffscreenX,  enemyImageOrigPos.y, 7, 30f, CHAR_WALK_DURATION, false);}
    public void playerWalkOffscreen() {characterWalk(playerImage, -CharOffscreenX, playerImageOrigPos.y, 7, 30f, CHAR_WALK_DURATION, false);}

// -- COMBAT UI --------------------

    public async void disableCombatUI() 
    {
        playerController.canExplore = true;

        int myVersion = ++combatUIVersion;

        // enables the exploration ui
        explorationUI.enabled = true;

        // moves the combat ui offscreen
        moveCombatUIOffscreen();

        // waits for the combat ui to be onscreen then disables it
        await Awaitable.WaitForSecondsAsync(CHAR_WALK_DURATION, destroyCancellationToken);

        if (myVersion != combatUIVersion) return;

        toolbarPanel.SetActive(false);
        enemyHealthSlider.gameObject.SetActive(false);
        enemyImage.enabled = false;
        playerImage.enabled = false;
        backgroundPanel.SetActive(false);

        // moves all ui onscreen instantly
        // enemyImage.rectTransform.DOKill();
        // playerImage.rectTransform.DOKill();
        // toolbarPanel.transform.position = toolbarPanelOrigPos;
        // enemyHealthSlider.transform.position = enemyHealthSliderOrigPos;
        // enemyImage.rectTransform.anchoredPosition  = enemyImageOrigPos;
        // playerImage.rectTransform.anchoredPosition = playerImageOrigPos;
        // backgroundPanel.GetComponent<CanvasGroup>().alpha = 1f;

        toolbarRect.DOKill();
        enemySliderRect.DOKill();
        enemyImage.rectTransform.DOKill();
        playerImage.rectTransform.DOKill();

        toolbarRect.anchoredPosition     = toolbarPanelOrigPos;
        enemySliderRect.anchoredPosition = enemyHealthSliderOrigPos;
        enemyImage.rectTransform.anchoredPosition  = enemyImageOrigPos;
        playerImage.rectTransform.anchoredPosition = playerImageOrigPos;
        backgroundPanel.GetComponent<CanvasGroup>().alpha = 1f;
    }

    public void enableCombatUI()
    {
        if (isTutorialActive)
        {
            combatTutorialUI.SetActive(true);
            isTutorialActive = false;
        }

        canCombat = false;
        playerController.canExplore = false;

        combatUIVersion++;

        combatManager.setNewEnemy(playerController.getCurrentHex());
        loadCharacterSprites(combatManager.enemy.name);

        // enables all the combat ui
        toolbarPanel.SetActive(true);
        enemyHealthSlider.gameObject.SetActive(true);
        enemyImage.enabled = true;
        playerImage.enabled = true;
        backgroundPanel.SetActive(true);
        explorationUI.enabled = false;

        // stops anything still running from the last fight
        toolbarRect.DOKill();
        enemySliderRect.DOKill();
        enemyImage.rectTransform.DOKill();
        playerImage.rectTransform.DOKill();

        // moves all ui offscreen instantly
        // enemyImage.rectTransform.DOKill();
        // playerImage.rectTransform.DOKill();
        // toolbarPanel.transform.position = toolbarPanelOrigPos + new Vector3(0, -UI_MOVE_DISTANCE, 0);
        // enemyHealthSlider.transform.position = enemyHealthSliderOrigPos + new Vector3(UI_MOVE_DISTANCE, 0, 0);
        // enemyImage.rectTransform.anchoredPosition  = new Vector2( CHAR_OFFSCREEN_X, enemyImageOrigPos.y);
        // playerImage.rectTransform.anchoredPosition = new Vector2(-CHAR_OFFSCREEN_X, playerImageOrigPos.y);
        // backgroundPanel.GetComponent<CanvasGroup>().alpha = 0f;

        float charOffX = CharOffscreenX;
        toolbarRect.anchoredPosition     = toolbarPanelOrigPos + new Vector2(0, -OffscreenY);
        enemySliderRect.anchoredPosition = enemyHealthSliderOrigPos + new Vector2(OffscreenX, 0);
        enemyImage.rectTransform.anchoredPosition  = new Vector2( charOffX, enemyImageOrigPos.y);
        playerImage.rectTransform.anchoredPosition = new Vector2(-charOffX, playerImageOrigPos.y);
        backgroundPanel.GetComponent<CanvasGroup>().alpha = 0f;

        // animates the ui onto the screen
        moveCombatUIOnscreen();
    }

/*
    private void moveCombatUIOffscreen() 
    {
        // toolbarPanel.transform.DOMove(toolbarPanel.transform.position + new Vector3(0, -UI_MOVE_DISTANCE, 0), UI_MOVE_DURATION).SetEase(Ease.InOutQuad);
        // enemyHealthSlider.transform.DOMove(enemyHealthSlider.transform.position + new Vector3(UI_MOVE_DISTANCE, 0, 0), UI_MOVE_DURATION).SetEase(Ease.InOutQuad);
        // float offscreenX = ((RectTransform)explorationUI.transform).rect.width; // or the combat canvas
        // //characterWalk(enemyImage,  offscreenX,  enemyImageOrigPos.y, 7, 30f, CHAR_WALK_DURATION);
        // //characterWalk(playerImage, -offscreenX, playerImageOrigPos.y, 7, 30f, CHAR_WALK_DURATION);

        // CanvasGroup canvasGroup = backgroundPanel.GetComponent<CanvasGroup>();
        // canvasGroup.DOKill();
        // canvasGroup.DOFade(0f, UI_MOVE_DURATION).SetEase(Ease.OutQuad);

        toolbarRect.DOAnchorPos(toolbarPanelOrigPos, UI_MOVE_DURATION).SetEase(Ease.InOutQuad);
        enemySliderRect.DOAnchorPos(enemyHealthSliderOrigPos, UI_MOVE_DURATION).SetEase(Ease.InOutQuad);
        characterWalk(enemyImage,  enemyImageOrigPos.x,  enemyImageOrigPos.y,  7, 30f, CHAR_WALK_DURATION, true);
        characterWalk(playerImage, playerImageOrigPos.x, playerImageOrigPos.y, 7, 30f, CHAR_WALK_DURATION, true);

        CanvasGroup canvasGroup = backgroundPanel.GetComponent<CanvasGroup>();
        canvasGroup.DOKill();
        canvasGroup.DOFade(1f, UI_MOVE_DURATION).SetEase(Ease.OutQuad);
    }

    private void moveCombatUIOnscreen() 
    {
        toolbarPanel.transform.DOMove(toolbarPanelOrigPos, UI_MOVE_DURATION).SetEase(Ease.InOutQuad);
        enemyHealthSlider.transform.DOMove(enemyHealthSliderOrigPos, UI_MOVE_DURATION).SetEase(Ease.InOutQuad);
        characterWalk(enemyImage,  enemyImageOrigPos.x,  enemyImageOrigPos.y,  7, 30f, CHAR_WALK_DURATION, true);
        characterWalk(playerImage, playerImageOrigPos.x, playerImageOrigPos.y, 7, 30f, CHAR_WALK_DURATION, true);

        CanvasGroup canvasGroup = backgroundPanel.GetComponent<CanvasGroup>();
        canvasGroup.DOKill();
        canvasGroup.DOFade(1f, UI_MOVE_DURATION).SetEase(Ease.OutQuad);
    }
    */

    private void moveCombatUIOffscreen()
    {
        toolbarRect.DOKill();
        enemySliderRect.DOKill();

        toolbarRect.DOAnchorPos(toolbarPanelOrigPos + new Vector2(0, -OffscreenY), UI_MOVE_DURATION).SetEase(Ease.InOutQuad);
        enemySliderRect.DOAnchorPos(enemyHealthSliderOrigPos + new Vector2(OffscreenX, 0), UI_MOVE_DURATION).SetEase(Ease.InOutQuad);

        CanvasGroup canvasGroup = backgroundPanel.GetComponent<CanvasGroup>();
        canvasGroup.DOKill();
        canvasGroup.blocksRaycasts = false;   
        canvasGroup.DOFade(0f, UI_MOVE_DURATION).SetEase(Ease.OutQuad);
    }

    private void moveCombatUIOnscreen()
    {
        toolbarRect.DOAnchorPos(toolbarPanelOrigPos, UI_MOVE_DURATION).SetEase(Ease.InOutQuad);
        enemySliderRect.DOAnchorPos(enemyHealthSliderOrigPos, UI_MOVE_DURATION).SetEase(Ease.InOutQuad);
        characterWalk(enemyImage,  enemyImageOrigPos.x,  enemyImageOrigPos.y,  7, 30f, CHAR_WALK_DURATION, true);
        characterWalk(playerImage, playerImageOrigPos.x, playerImageOrigPos.y, 7, 30f, CHAR_WALK_DURATION, true);

        CanvasGroup canvasGroup = backgroundPanel.GetComponent<CanvasGroup>();
        canvasGroup.DOKill();
        canvasGroup.blocksRaycasts = true;   
        canvasGroup.DOFade(1f, UI_MOVE_DURATION).SetEase(Ease.OutQuad);
    }

    private void HideCombatUI ()
    {
        toolbarPanel.SetActive(false);
        enemyHealthSlider.gameObject.SetActive(false);
        enemyImage.enabled = false;
        playerImage.enabled = false;
        backgroundPanel.SetActive(false);   
    }

    public void lootEnemy()
    {
        playerController.canExplore = false;

        createLootCard(GearType.Weapon, combatManager.enemy.weapon.name,
            $"Deals 1 to {combatManager.enemy.weapon.weaponDie} Damage", combatManager.enemy.weapon);
        createLootCard(GearType.Armor, combatManager.enemy.armor.name,
            $"Protects against 1 to {combatManager.enemy.armor.armorDie} Damage", combatManager.enemy.armor);

        lootCanvas.DOKill();

        if (numLootCards == 0)
        {
            lootCanvas.alpha = 0f;
            playerController.canExplore = true;
            return;
        }

        lootCanvas.alpha = 0f;          // start from invisible every time
        lootCanvas.DOFade(1f, 1f);
    }

    public void characterDeath(Image characterImage) {

        Sequence seq = DOTween.Sequence();

        seq.Append(characterImage.DOColor(Color.red, DEATH_DURATION));
        seq.Join(characterImage.rectTransform.DOLocalRotate(new Vector3(0, 0, -90f), DEATH_DURATION));
        seq.Append(characterImage.DOFade(0f, DEATH_DURATION));

        seq.SetTarget(characterImage);            // lets characterImage.DOKill() find it
        seq.SetLink(characterImage.gameObject);
    }

    private void SetPivotWithoutMoving(RectTransform rect, Vector2 newPivot)
    {
        Vector2 size = rect.rect.size;
        Vector2 deltaPivot = rect.pivot - newPivot;
        Vector3 deltaPosition = new Vector3(deltaPivot.x * size.x, deltaPivot.y * size.y);
        
        rect.pivot = newPivot;
        rect.localPosition -= deltaPosition;
    }

// -- MESSAGE UI --------------------

    public void SendMessage(string message, int fontSize, Color fontColor, float xPosition, float yPositionOffset)
    {
        Vector2 screenCenter = new Vector2(Screen.width / 2f, Screen.height / 2f);
        Vector2 startPosition = new Vector2(xPosition, -Screen.height - messageUI.bounds.size.y);
        Vector2 endPosition = new Vector2(xPosition, screenCenter.y + yPositionOffset);

        TMP_Text newMessage = Instantiate(messageUI, combatUI.transform);

        // never let the message catch clicks
        newMessage.raycastTarget = false;
        foreach (var g in newMessage.GetComponentsInChildren<Graphic>(true))
            g.raycastTarget = false;

        newMessage.gameObject.SetActive(true);
        newMessage.text = message;
        newMessage.fontSize = fontSize;
        newMessage.color = fontColor;
        newMessage.transform.position = startPosition;

        Sequence seq = DOTween.Sequence();
        seq.Append(newMessage.transform.DOMove(endPosition, UI_MOVE_DURATION).SetEase(Ease.InOutQuad));
        seq.AppendInterval(3f);
        seq.Append(newMessage.DOFade(0f, 0.5f));
        seq.SetLink(newMessage.gameObject);
        seq.OnComplete(() => Destroy(newMessage.gameObject)); // clean up the invisible clone
    }

// -- CHARACTER UI --------------------

    public void loadCharacterSprites(string enemyName)
    {
        playerImage.sprite = Resources.Load<Sprite>("Graphics/Characters/Player");
        enemyImage.sprite = Resources.Load<Sprite>($"Graphics/Characters/{enemyName}");
    }

// -- Pause --------------------

    public void PauseGame()
    {
        pauseUI.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
        playerController.canExplore = false;

        Transform weaponNameText = pauseWeaponCardUI.transform.Find("Name");
        Transform weaponDescText = pauseWeaponCardUI.transform.Find("Description");

        if (weaponNameText.TryGetComponent<TMP_Text>(out TMP_Text nameTextW)) {nameTextW.text = playerController.playerWeapon.name;}
        if (weaponDescText.TryGetComponent<TMP_Text>(out TMP_Text descTextW)) {descTextW.text = $"Deals 1 to {playerController.playerWeapon.weaponDie} damage";}

        Transform armorNameText = pauseArmorCardUI.transform.Find("Name");
        Transform armorDescText = pauseArmorCardUI.transform.Find("Description");

        if (armorNameText.TryGetComponent<TMP_Text>(out TMP_Text nameTextA)) {nameTextA.text = playerController.playerArmor.name;}
        if (armorDescText.TryGetComponent<TMP_Text>(out TMP_Text descTextA)) {descTextA.text = $"Protects against 1 to {playerController.playerWeapon.weaponDie} damage";}
    }

    public void ResumeGame()
    {
        pauseUI.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
        playerController.canExplore = true;
    }

// -- Compass UI --------------------

    public void SetCompassDirection(string compassDir)
    {
        // "N", "NE", "SE", "S", "SW", "NW"
        switch (compassDir)
        {
            case "N":
                rotateCompass(0f);
                break;
            case "NE":
                rotateCompass(315);
                break;
            case "SE":
                rotateCompass(225f);
                break;
            case "S":
                rotateCompass(180f);
                break;
            case "SW":
                rotateCompass(135f);
                break;
            case "NW":
                rotateCompass(45f);
                break;
            default:
                // Runs if none of the above cases match
                Debug.Log("Unknown state.");
                break;
        }
    }

    private void rotateCompass(float rotation)
    {
        compassArrowUI.SetActive(true);
        compassUI.transform.DOLocalRotate(new Vector3(0, 0, rotation), 0.5f); 
    }

// -- Death UI --------------------

    public void enableDeathUI(Enemy enemy)
    {
        if (!isDeathUIActive)
        {
            isDeathUIActive = true;
            deathUI.gameObject.SetActive(true);
            deathUI.DOKill();
            deathUI.alpha = 0;
            audioManager.SetBackgroundMusic("WalkingHomeAtMidnight");

            if (enemy.name == "") {deathText.text = "You have Fallen";}
            else {deathText.text = $"You Have Fallen to {enemy.name}";}

            deathUI.DOFade(1f, 2f).OnComplete(() =>
            {
                deathUI.interactable = true;
                deathUI.blocksRaycasts = true;
                deathUI.alpha = 1;
            });
        }
    }

// -- Victory UI --------------------

    public void enableVictoryUI()
    {
        victoryUI.gameObject.SetActive(true);
        victoryUI.DOKill();
        victoryUI.alpha = 0;
        dataManager.ResetData();
        audioManager.SetBackgroundMusic("MerryOnTheMoor");

        victoryUI.DOFade(1f, 2f).OnComplete(() =>
        {
            victoryUI.interactable = true;
            victoryUI.blocksRaycasts = true;
            victoryUI.alpha = 1;
        });
    }

// -- Prologue UI --------------------

    public void DisablePrologue(CanvasGroup prologue)
    {
    // Immediately stop clicks while it fades out
    prologue.interactable = false;
    prologue.blocksRaycasts = false;

    prologue.DOFade(0f, 2f)
        .SetUpdate(true) // Optional: keeps fading even if Time.timeScale is 0
        .OnComplete(() =>
        {
            prologue.alpha = 0f;
            audioManager.SetMusicWithHex(playerController.getHexNameFromLocation());
            playerController.canExplore = true;
            isPrologueActive = false;
        });
    }

// -- Buttons UI --------------------

    public void DisableButton(Button button)
    {
        foreach (Graphic graphic in button.GetComponentsInChildren<Graphic>())
        {
            graphic.raycastTarget = false;
        }

        CanvasGroup canvasGroup = button.GetComponent<CanvasGroup>();
        canvasGroup.DOFade(.65f, 1f);
    }

    public void EnableButton(Button button)
    {
        foreach (Graphic graphic in button.GetComponentsInChildren<Graphic>())
        {
            graphic.raycastTarget = true;
        }

        CanvasGroup canvasGroup = button.GetComponent<CanvasGroup>();
        canvasGroup.DOFade(1f, 1f);
    }

    public void EnableAllCombatButtons()
    {
        if (combatManager.enemy.name != "Slumbering Giant") {EnableButton(convinceButton);}
        EnableButton(fleeButton);
        EnableButton(combatButton);
    }

    public void DisableAllCombatButtons()
    {
        DisableButton(convinceButton);
        DisableButton(fleeButton);
        DisableButton(combatButton);
    }
}


