using TMPro;
using UnityEngine;
using UnityEngine.Analytics;

public class buttons : MonoBehaviour
{   
    public GameObject startMenu; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void playButton()
    {
        GameManager.Instance.GamePaused = false;
        startMenu.SetActive(false);
        Time.timeScale = 1.0f;
    }

    public void quitButton()
    {
        Application.Quit();
    }

    public void pauseButton()
    {
        GameManager.Instance.GamePaused = true;
        startMenu.SetActive(true);
        Time.timeScale = 0;
    }

    public GameObject WinScreen;
    public TextMeshProUGUI winText;

    public void winScreen(int player)
    {
        if (player == 1)
        {
            WinScreen.SetActive(true);
            winText.text = ("PLAYER 2 WINS");
        }
        else
        {
            WinScreen.SetActive(true);
            winText.text = ("PLAYER 1 WINS");
        }
    }
}