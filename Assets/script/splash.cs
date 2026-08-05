using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class splash : MonoBehaviour
{
    public int scene;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(start_game());
    }

    public void skip()
    {
        SceneManager.LoadScene(scene);
    }

    IEnumerator start_game()
    {
        yield return new WaitForSeconds(25);
        SceneManager.LoadScene(scene);
    }


}
