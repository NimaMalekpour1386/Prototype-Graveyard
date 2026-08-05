using UnityEngine;

public class move_texture : MonoBehaviour
{
    Renderer my_render;
    public float offset_speed;
    float speed;
    player myPlayer;

   
    void Start()
    {
        my_render = GetComponent<Renderer>();
        myPlayer = GameObject.FindGameObjectWithTag("Player").GetComponent<player>();
    }

    private void Update()
    {
        
       
        
        

        if (myPlayer.live == true && myPlayer.game_start == true)
        {
            speed += offset_speed * Time.deltaTime;
            my_render.material.mainTextureOffset = new Vector2(speed, my_render.material.mainTextureOffset.y);
        }
    }

}
