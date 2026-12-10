using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using UnityEngine.UI; 
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [Header("Other Scripts")]
    [SerializeField] private UIManager uiManager;
    [SerializeField] private GiantManager giantManager;
    [SerializeField] private CombatManager combatManager;
    [SerializeField] private DataManager dataManager;
    [SerializeField] private AudioManager audioManager;

    [Header("Player Settings")]
    public int maxHealth = 5;
    public int health = 5;
    public int maxPlayerMovement = 2;
    public int playerMovement = 2;
    public float moveTime = 1f;
    public Weapon playerWeapon;
    public Armor playerArmor;

    [Header("Hex Settings")]
    public int pathMovementCost = 0;
    public int plainsMovementCost = 1;
    public int forestMovementCost = 2;
    public int seaMovementCost = 2;
    public string currentHexType = "PathHex";

    [Header("Highlighted Sprites")]
    public TileBase plainsHex_H;
    public TileBase forestHex_H;
    public TileBase seaHex_H;
    public TileBase pathHex_H;
    public TileBase cityHex_H;

    [Header("Other Settings")]
    public Tilemap targetTilemap;
    public Camera mainCamera;
    private Vector3 currentVelocity = Vector3.zero;
    private Vector3 targetPosition = Vector3.zero;
    public Vector3Int currentCellPos;
    public bool canExplore = false;

    [Header("Buttons")]
    [SerializeField] private Button stayButton;

    private Dictionary<Vector3Int, TileBase> originalTiles = new Dictionary<Vector3Int, TileBase>();
    private string[] walkSounds = {"Walk1", "Walk2", "Walk3", "Walk4"};

    static readonly Vector3Int[] EvenColDirs =
    {
        new Vector3Int( 0,  1, 0), // North
        new Vector3Int( 1,  0, 0), // North-East
        new Vector3Int( 1, -1, 0), // South-East
        new Vector3Int( 0, -1, 0), // South
        new Vector3Int(-1, -1, 0), // South-West
        new Vector3Int(-1,  0, 0), // North-West
    };

    static readonly Vector3Int[] OddColDirs =
    {
        new Vector3Int( 0,  1, 0), // North
        new Vector3Int( 1,  1, 0), // North-East
        new Vector3Int( 1,  0, 0), // South-East
        new Vector3Int( 0, -1, 0), // South
        new Vector3Int(-1,  0, 0), // South-West
        new Vector3Int(-1,  1, 0), // North-West
    };

    void Awake()
    {

    }

    void Start()
    {
        stayButton.onClick.AddListener(stay);
        if (mainCamera == null) {mainCamera = Camera.main;}
        targetPosition = transform.position;
        currentCellPos = targetTilemap.WorldToCell(transform.position);
        setGear();
    }

    void Update()
    {
        if (health <= 0) {
            if (dataManager != null) dataManager.ResetData();
            uiManager.enableDeathUI(combatManager.enemy);
        }

        // all functions that trigger upon a mouseclick
        if (Input.GetMouseButtonDown(0) && canExplore) {
            Vector3Int selectedHexPos = getSelectedHexCellPos();
            Vector3 selectedHexWorldCenter = targetTilemap.GetCellCenterWorld(selectedHexPos);
            CustomHex selectedHex = targetTilemap.GetTile<CustomHex>(selectedHexPos);

            if (selectedHex != null && isHexAdjacent(selectedHexPos) && selectedHex.isTraversable && playerMovement >= selectedHex.movementCost) 
            {
                targetPosition = new Vector3(selectedHexWorldCenter.x, selectedHexWorldCenter.y, transform.position.z);
                playerMovement -= selectedHex.movementCost;

                currentCellPos = selectedHexPos;
            }
        }

        MovePlayer(targetPosition);
    }

    public TileBase getCurrentHex()
    {
        return targetTilemap.GetTile(currentCellPos);
    }

    public Color getCurrentHexColor()
    {
        return targetTilemap.GetColor(currentCellPos);
    }

    Vector3Int getSelectedHexCellPos() 
    {
        Vector3 mouseScreenPos = Input.mousePosition;
        mouseScreenPos.z = Mathf.Abs(mainCamera.transform.position.z);
        Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(mouseScreenPos);

        Vector3Int cellPos = targetTilemap.WorldToCell(mouseWorldPos);

        TileBase clickedTile = targetTilemap.GetTile(cellPos);

        if (clickedTile != null)
        {
            Vector3 cellWorldCenter = targetTilemap.GetCellCenterWorld(cellPos);
            //Debug.Log($"Selected Tile: {clickedTile.name} | Grid Coords: {cellPos} | World Center: {cellWorldCenter}");
            return cellPos;
        }
        else
        {
            Debug.Log($"Clicked empty cell at Grid Coords: {cellPos}");
        }

        return new Vector3Int(0,0,0);
    }

    public string getHexNameFromLocation()
    {
        Vector3Int cellPosition = targetTilemap.WorldToCell(transform.position);
        TileBase tile = targetTilemap.GetTile(cellPosition);

        return tile.name;
    }

    bool isHexAdjacent(Vector3Int cellPos) 
    {
        bool isAdjacentHex = false;

        if (cellPos == currentCellPos) return false;

        Vector3 from = targetTilemap.GetCellCenterWorld(currentCellPos);
        Vector3 to = targetTilemap.GetCellCenterWorld(cellPos);

        // (0,1) is always a direct neighbor on a flat-top grid, so use it as the reference distance
        float neighborDist = Vector3.Distance(from, targetTilemap.GetCellCenterWorld(currentCellPos + Vector3Int.up));

        if (Vector3.Distance(from, to) < neighborDist * 1.1f)
        {
            isAdjacentHex = true;
            audioManager.PlayAudio(walkSounds);
            Debug.Log($"You are in {targetTilemap.GetTile(cellPos).name}");
            audioManager.SetMusicWithHex(targetTilemap.GetTile(cellPos).name);

        }

        return isAdjacentHex;
    } 

    void MovePlayer(Vector3 hexPos) 
    {
        transform.position = Vector3.SmoothDamp(transform.position, hexPos, ref currentVelocity, moveTime);

        bool hasArrived = Vector3.Distance(transform.position, hexPos) < 0.05f;

        if (hasArrived) {HighlightValidHexes(GetAdjacentTiles(currentCellPos));}

        if (hasArrived && currentCellPos == giantManager.giantCell && !combatManager.hasStartedBossFight)
        {
            //Debug.Log("THE GIANT IS HERE NO WAY!!!");
            combatManager.GiantCombat();
        }
    }

    void setGear() 
    {
        if (playerWeapon == null || string.IsNullOrEmpty(playerWeapon.name)) {
            playerWeapon = new Weapon(Gear.shortSword);
        }

        if (playerArmor == null || string.IsNullOrEmpty(playerArmor.name)) {
            playerArmor = new Armor(Gear.leatherArmor);
        }
    }

    void stay()
    {
        health = Mathf.Min(health + playerMovement, maxHealth);
        uiManager.enableCombatUI();
    }

// -- HiGHLIGHT VALID ADJACENT TILES --------------------

    private List<Vector3Int> GetAdjacentTiles(Vector3Int origin)
    {
        List<Vector3Int> candidates = new List<Vector3Int>();
        List<float> distances = new List<float>();
        Vector3 originWorld = targetTilemap.GetCellCenterWorld(origin);

        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                if (dx == 0 && dy == 0) continue;

                Vector3Int cell = new Vector3Int(origin.x + dx, origin.y + dy, origin.z);
                candidates.Add(cell);
                distances.Add(Vector3.Distance(originWorld, targetTilemap.GetCellCenterWorld(cell)));
            }
        }

        float nearest = Mathf.Min(distances.ToArray());
        List<Vector3Int> adjacentHexes = new List<Vector3Int>();

        for (int i = 0; i < candidates.Count; i++)
        {
            if (distances[i] < nearest * 1.1f)
                adjacentHexes.Add(candidates[i]);
        }

        return adjacentHexes;
    }

    private void HighlightValidHexes(List<Vector3Int> adjacentHexes)
    {
        ClearHighlights();

        foreach (Vector3Int hex in adjacentHexes)
        {
            TileBase highlightTile = null;

            TileBase currentTile = targetTilemap.GetTile(hex);
            if (currentTile == null) continue;

            if (targetTilemap.GetTile(hex).name == "PlainsHex" && playerMovement >= plainsMovementCost)
            {
                highlightTile = plainsHex_H;
            } else if (targetTilemap.GetTile(hex).name == "ForestHex" && playerMovement >= forestMovementCost)
            {
                highlightTile = forestHex_H;
            } else if (targetTilemap.GetTile(hex).name == "SeaHex" && playerMovement >= seaMovementCost)
            {
                highlightTile = seaHex_H;
            } else if (targetTilemap.GetTile(hex).name == "PathHex" && playerMovement >= pathMovementCost)
            {
                highlightTile = pathHex_H;
            } else if (targetTilemap.GetTile(hex).name == "CityHex" && playerMovement >= pathMovementCost)
            {
                highlightTile = cityHex_H;
            }

            if (highlightTile != null && currentTile.name != "VoidHex")
            {
                originalTiles[hex] = currentTile;
                targetTilemap.SetTile(hex, highlightTile);
            }
        }
    }

    public void ClearHighlights()
    {
        foreach (KeyValuePair<Vector3Int, TileBase> entry in originalTiles)
        {
            targetTilemap.SetTile(entry.Key, entry.Value);
        }

        originalTiles.Clear();
    }
}
