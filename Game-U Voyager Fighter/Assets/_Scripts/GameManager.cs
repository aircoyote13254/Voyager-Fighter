using UnityEditor.Experimental.GraphView;
using UnityEngine;
using TMPro;
public class GameManager
{
    private static GameManager instance;
    public static GameManager Instance
    {
        get => instance ??= new GameManager();
    }

    private GameManager(){ }

    public bool GameOver = false;
    public bool GamePaused = true;
}