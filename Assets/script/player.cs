using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class player : MonoBehaviour
{
    public SpriteRenderer[] myPlayerSprite;
    public float health = 100;
    public Image health_image;
    public Rigidbody2D myRig;
    BoxCollider2D myBoxCollider;
    public Animator cam_anim, player_anim;
    public Animator item_animation;
    public float jump_rate, speed, last_position;
    public GameObject myCamera;
    public float speed_camera;
    public GameObject umbrella_on, umbrella_off;
    public bool is_jump, live, damage, item_show, game_start;
    public GameObject background, canves_game;
    AudioSource myAudio;
    public AudioClip umbrella_off_sound, umbrella_on_sound, damage_taken_sound, heal_sound;
    


    void Start()
    {
        myRig = GetComponent<Rigidbody2D>();
        player_anim = GetComponent<Animator>();
        myAudio = GetComponent<AudioSource>();
        myBoxCollider = GetComponent<BoxCollider2D>();
    }

    void Update()
    {

        

        if (health <= 0)
        {
            live = false;
            player_anim.Play("death");
            last_position = transform.position.x;
            myRig.gravityScale = 4;
            myBoxCollider.isTrigger = true;
            StartCoroutine(death());

        }
        else 
        {
            live = true;
        }
        if (health > 100) 
        {
            health = 100;
        }

        health_image.fillAmount = health / 100;

       if (game_start)
       {
            health -= 1 * Time.deltaTime;
            if (live)
            {
                myRig.simulated = true;
                if (Input.GetKey(KeyCode.Space) || is_jump == true)
                {
                    player_anim.SetBool("up", true);
                    myRig.linearVelocity = new Vector2(myRig.linearVelocity.x, jump_rate);
                    umbrella_on.SetActive(true);
                    umbrella_off.SetActive(false);
                }
                else if (is_jump == false)
                {
                    player_anim.SetBool("up", false);
                    umbrella_off.SetActive(true);
                    umbrella_on.SetActive(false);
                }

                transform.Translate(new Vector2(speed * Time.deltaTime, 0));
                
            }
            myCamera.transform.position = new Vector3(transform.position.x, myCamera.transform.position.y, myCamera.transform.position.z);
            background.transform.position = new Vector2(transform.position.x, background.transform.position.y);

        }
        
        
        else
        {
            myRig.simulated = false;
            transform.position = Vector3.MoveTowards(transform.position, new Vector3(1.1f, transform.position.y, transform.position.z), 5.3f*Time.deltaTime);
            umbrella_off.SetActive(false);

        }

        if (transform.position.x == 1.1f)
        {
            game_start = true;
        }

        if (transform.position.y > 0.5f)
        {
            myCamera.transform.position = new Vector3(myCamera.transform.position.x, Mathf.Lerp(myCamera.transform.position.y, 3.4f, speed_camera * Time.deltaTime), myCamera.transform.position.z);
            cam_anim.SetBool("zoom", true);
        }
        else
        {
            myCamera.transform.position = new Vector3(myCamera.transform.position.x, Mathf.Lerp(myCamera.transform.position.y, 0, speed_camera * Time.deltaTime), myCamera.transform.position.z);
            cam_anim.SetBool("zoom", false);
        }
        
    }

    public void Click_Donw()
    {
        is_jump = true;
        if (game_start)
        {
            myAudio.PlayOneShot(umbrella_on_sound);
        }
    }

    public void Click_Up()
    {
        is_jump = false;
        if (game_start)
        {
            myAudio.PlayOneShot(umbrella_off_sound);
        }
    }
     
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "enemy" && damage == false)
        {
            if (PlayerPrefs.GetInt("difficulty") == 0)
            {
                health -= 10;
            }

            if (PlayerPrefs.GetInt("difficulty") == 1)
            {
                health -= 25;
            }

            if (PlayerPrefs.GetInt("difficulty") == 2)
            {
                health -= 35;
            }

            StartCoroutine(Hit());
            myAudio.PlayOneShot(damage_taken_sound);
            
        }

        if (collision.tag == "item")
        {

            item_animation.Play("show");
            health += 10;
            myAudio.PlayOneShot(heal_sound);

        }
        
    }
    public void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.tag == "damage colider" && damage == false)
        {
            if (PlayerPrefs.GetInt("difficulty") == 0)
            {
                health -= 10;
            }

            if (PlayerPrefs.GetInt("difficulty") == 1)
            {
                health -= 25;
            }

            if (PlayerPrefs.GetInt("difficulty") == 2)
            {
                health -= 50;
            }
            
            StartCoroutine(Hit());
            myAudio.PlayOneShot(damage_taken_sound);
        }
    }

    IEnumerator Hit()
    {
        damage = true;
        for (int i = 0; i < myPlayerSprite.Length; i++)
        {
            myPlayerSprite[i].enabled = false;
        }
        yield return new WaitForSeconds(0.1f);
        for (int i = 0; i < myPlayerSprite.Length; i++)
        {
            myPlayerSprite[i].enabled = true;
        }
        yield return new WaitForSeconds(0.1f);
        for (int i = 0; i < myPlayerSprite.Length; i++)
        {
            myPlayerSprite[i].enabled = false;
        }
        yield return new WaitForSeconds(0.1f);
        for (int i = 0; i < myPlayerSprite.Length; i++)
        {
            myPlayerSprite[i].enabled = true;
        }
        yield return new WaitForSeconds(0.1f);
        for (int i = 0; i < myPlayerSprite.Length; i++)
        {
            myPlayerSprite[i].enabled = false;
        }
        yield return new WaitForSeconds(0.1f);
        for (int i = 0; i < myPlayerSprite.Length; i++)
        {
            myPlayerSprite[i].enabled = true;
        }
        yield return new WaitForSeconds(0.1f);
        for (int i = 0; i < myPlayerSprite.Length; i++)
        {
            myPlayerSprite[i].enabled = false;
        }
        yield return new WaitForSeconds(0.1f);
        for (int i = 0; i < myPlayerSprite.Length; i++)
        {
            myPlayerSprite[i].enabled = true;
        }
        for (int i = 0; i < myPlayerSprite.Length; i++)
        {
            myPlayerSprite[i].enabled = false;
        }
        yield return new WaitForSeconds(0.1f);
        for (int i = 0; i < myPlayerSprite.Length; i++)
        {
            myPlayerSprite[i].enabled = true;
        }
        yield return new WaitForSeconds(0.1f);
        for (int i = 0; i < myPlayerSprite.Length; i++)
        {
            myPlayerSprite[i].enabled = false;
        }
        yield return new WaitForSeconds(0.1f);
        for (int i = 0; i < myPlayerSprite.Length; i++)
        {
            myPlayerSprite[i].enabled = true;
        }
        yield return new WaitForSeconds(0.1f);
        for (int i = 0; i < myPlayerSprite.Length; i++)
        {
            myPlayerSprite[i].enabled = false;
        }
        yield return new WaitForSeconds(0.1f);
        for (int i = 0; i < myPlayerSprite.Length; i++)
        {
            myPlayerSprite[i].enabled = true;
        }
        yield return new WaitForSeconds(0.1f);
        for (int i = 0; i < myPlayerSprite.Length; i++)
        {
            myPlayerSprite[i].enabled = false;
        }
        yield return new WaitForSeconds(0.1f);
        for (int i = 0; i < myPlayerSprite.Length; i++)
        {
            myPlayerSprite[i].enabled = true;
        }
        damage = false;

    }

    IEnumerator death()
    {
        yield return new WaitForSeconds(4);
        Destroy(gameObject);
            
    }

}
