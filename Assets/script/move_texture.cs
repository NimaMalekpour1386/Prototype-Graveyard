using UnityEngine;

public class move_texture : MonoBehaviour
{
    Renderer my_render;
    public float offset_speed;
    float speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        my_render = GetComponent<Renderer>();
    }

    // Update is called once per frame
    void Update()
    {
        speed += offset_speed * Time.deltaTime;
        my_render.material.mainTextureOffset = new Vector2(speed, my_render.material.mainTextureOffset.y);
    }
}
