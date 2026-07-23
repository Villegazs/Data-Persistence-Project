using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class DataManager : MonoBehaviour
{
    public static DataManager Instance
    {
        get; private set;
    }
    public PlayerData playerData = new PlayerData();
    
    public string actualPlayerName;

    private void Awake()
    {
        if (Instance == null)
        {
            LoadData();
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    [System.Serializable]
    public class PlayerData
    {
        public string playerName;
        public int score;
    }

    public void LoadData()
    {
        string path = Application.persistentDataPath + "/playerData.json";
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            playerData = JsonUtility.FromJson<PlayerData>(json);
        }
    }

    public virtual void SaveData(string playerName, int score)
    {
        playerData.playerName = playerName;
        playerData.score = score;
        string path = Application.persistentDataPath + "/playerData.json";
        string json = JsonUtility.ToJson(playerData);
        File.WriteAllText(path, json);
    }
    public string SavePlayerName(string playerName)
    {
        playerName = playerName.ToLower();
        actualPlayerName = playerName;
        return  actualPlayerName;
    }
}
