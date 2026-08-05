using System.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    player myPlayer;
    public GameObject canves_die, canves_game, player_object;
    
    private void Start()
    {
        myPlayer = GameObject.FindGameObjectWithTag("Player").GetComponent<player>();
        Time.timeScale = 1;
        
    }

    private void Update()
    {
        if (myPlayer.live == false)
        {
            canves_game.SetActive(false);
            StartCoroutine(die());
            canves_die.SetActive(true);

        }
    }

    public void Stop_Game()
    {
        Time.timeScale = 0;
    }

    public void play_Game()
    {
        Time.timeScale = 1;
    }

    public void myLoad_Scene(int scene)
    {
        SceneManager.LoadScene(scene);
    }

    public void Restat_Game()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    IEnumerator die()
    {
        yield return new WaitForSeconds(3);
        Time.timeScale = 0;
    }
}
