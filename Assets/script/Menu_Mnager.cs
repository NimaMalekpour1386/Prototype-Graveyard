using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Menu_Mnager : MonoBehaviour
{
   public GameObject lvl2_off, lvl2_on, player_lvl1, player_lvl2, lock_image_on, lock_imgae_off;
    public GameObject music_btn_off, music_btn_on;
    AudioSource background_music;
    public AudioClip music;
    public TextMeshProUGUI Easy_txt, Normal_txt, Hard_txt;
    private void Start()
    {
        Time.timeScale = 1;
        background_music = GetComponent<AudioSource>();
        background_music.clip = music;
        background_music.loop = true;
        background_music.Play();
        if (PlayerPrefs.GetInt("level") == 1)
        {
            lvl2_off.SetActive(false);
            lvl2_on.SetActive(true);
            player_lvl1.SetActive(false);
            player_lvl2.SetActive(true);
            lock_image_on.SetActive(true);
            lock_imgae_off.SetActive(false);
        }
    }

    private void Update()
    {
        if (PlayerPrefs.GetInt("difficulty") == 0)
        {
            Easy_txt.color = Color.green;
            Normal_txt.color = Color.white;
            Hard_txt.color = Color.white;
        }

        if (PlayerPrefs.GetInt("difficulty") == 1)
        {
            Normal_txt.color = Color.green;
            Hard_txt.color = Color.white;
            Easy_txt.color = Color.white;
        }

        if (PlayerPrefs.GetInt("difficulty") == 2)
        {
            Hard_txt.color = Color.green;
            Normal_txt.color = Color.white;
            Easy_txt.color = Color.white;
        }


    }
    public void start_lvl(int level)
    {
        SceneManager.LoadScene(level);
    }

    public void mute_music()
    {
        background_music.mute = true;
        music_btn_off.SetActive(true);
        music_btn_on.SetActive(false);

    }

    public void play_music()
    {
        background_music.mute = false;
        music_btn_off.SetActive(false);
        music_btn_on.SetActive(true);
    }

    public void Easy() 
    {
        PlayerPrefs.SetInt("difficulty", 0);
    }
    public void Normal()
    {
        PlayerPrefs.SetInt("difficulty", 1);
    }
    public void Hard()
    {
        PlayerPrefs.SetInt("difficulty", 2);
    }

}
