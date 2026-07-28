using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private void Start()
    {
        Time.timeScale = 1;
    }

    public void Stop_Game()
    {
        Time.timeScale = 0;
    }

    public void play_Game()
    {
        Time.timeScale = 1;
    }

    public void myLoad_Scene()
    {

    }

    public void Restat_Game()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
