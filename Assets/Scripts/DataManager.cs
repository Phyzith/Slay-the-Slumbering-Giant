using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class DataManager : MonoBehaviour
{
    public GameObject player;
    public bool isRunActive = true;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private UIManager uiManager;

    void Start()
    {
        Debug.Log("The player joined the game!");
        LoadData();
    }


    void OnApplicationQuit()
    {
        Debug.Log("The player is leaving the game!");
        SaveData();
    }

    void SaveData() 
    {
        Data data = new Data();
        data.health = playerController.health;
        data.playerPosition = player.transform.position;
        data.playerRotation = player.transform.rotation;
        data.movement = playerController.playerMovement;
        data.playerWeapon = playerController.playerWeapon;
        data.playerArmor = playerController.playerArmor;
        data.isTutorialActive = uiManager.isTutorialActive;
        data.isRunActive = isRunActive;

        string json = JsonUtility.ToJson(data);
        File.WriteAllText(Application.dataPath + "/playerData.json", json);
    }
    
    public void ResetData() {
        Data data = new Data();
        data.health = 5;
        data.playerPosition = player.transform.position;
        data.playerRotation = player.transform.rotation;
        data.playerWeapon = Gear.shortSword;
        data.playerArmor = Gear.leatherArmor;
        data.movement = playerController.maxPlayerMovement;
        data.isTutorialActive = true;
        data.isRunActive = true;

        string json = JsonUtility.ToJson(data);
        File.WriteAllText(Application.dataPath + "/playerData.json", json);
    }

    void LoadData() 
    {
        string json = File.ReadAllText(Application.dataPath + "/playerData.json");
        Data data = JsonUtility.FromJson<Data>(json);

        playerController.health = data.health;
        player.transform.position = data.playerPosition;
        player.transform.rotation = data.playerRotation;
        playerController.playerMovement = data.movement;
        playerController.playerWeapon = data.playerWeapon;
        playerController.playerArmor = data.playerArmor;
        uiManager.isTutorialActive = data.isTutorialActive;
        isRunActive = data.isRunActive;
    }
}
