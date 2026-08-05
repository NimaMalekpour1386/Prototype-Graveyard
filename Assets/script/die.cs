using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

public class die : MonoBehaviour
{
    public float metr, metr_save;
    public GameObject player;
    public Slider mySlider;
    player myPlayer;

    private void Start()
    {
        myPlayer = GameObject.FindGameObjectWithTag("Player").GetComponent<player>();
        
    }

    private void Update()
    {
        metr = math.lerp(metr, myPlayer.last_position, 1f * Time.deltaTime);
        mySlider.value = metr / metr_save;
        
    }



}
