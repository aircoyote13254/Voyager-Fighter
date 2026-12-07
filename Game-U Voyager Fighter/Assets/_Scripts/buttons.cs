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
}   
