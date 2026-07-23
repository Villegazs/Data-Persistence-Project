using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
#if UNITY_EDITOR
using UnityEditor;
#endif
[DefaultExecutionOrder(1000)]
public class MenuUIHandler : MonoBehaviour
{
    [SerializeField] private Button startButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private TMP_InputField inputField;
    private string playerName;


    private void Start()
    {
        startButton.onClick.AddListener(StartGame);
        quitButton.onClick.AddListener(QuitGame);
       /* if (DataManager.Instance != null)
        {
            if (DataManager.Instance.playerData.playerName != null)
            {
                playerName = DataManager.Instance.playerData.playerName;
                inputField.text = playerName;
            }
        } */
    }

    private void StartGame()
    {
        playerName = inputField.text;
        DataManager.Instance.SavePlayerName(playerName);
        SceneManager.LoadScene(1);
    }

    private void QuitGame()
    {
        #if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
        #else
        Application.Quit();
        #endif
    }
}
