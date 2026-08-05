using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class End_Game : MonoBehaviour
{
    public GameObject EndTimeLine, music_object;
    player myPlayer;
    AudioSource music, win_music;
    public AudioClip win_sound;
    public int number_level;
    

    void Start()
    {
        myPlayer = GameObject.FindGameObjectWithTag("Player").GetComponent<player>();
        music = music_object.GetComponent<AudioSource>();
        win_music = GetComponent<AudioSource>();

    }

    // Update is called once per frame
    void Update()
    {
          
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            EndTimeLine.SetActive(true);
            myPlayer.myRig.simulated = false;
            myPlayer.GetComponent<BoxCollider2D>().enabled = false;
            myPlayer.canves_game.SetActive(false);
            music.mute = true;
            win_music.PlayOneShot(win_sound);
            StartCoroutine(Go_to_menu());
        }

        IEnumerator Go_to_menu()
        {
            yield return new WaitForSeconds(15);
            PlayerPrefs.SetInt("level", number_level);
            SceneManager.LoadScene(number_level);
        }
    }

}
