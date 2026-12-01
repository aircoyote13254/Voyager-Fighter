public class GameManager
{
    private static GameManager instance;
    public static GameManager Instance
    {
        get => instance ??= new GameManager();
    }

    private GameManager(){ }

    public bool GameOver = false;
}