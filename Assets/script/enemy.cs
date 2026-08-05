using System.Collections;
using UnityEngine;

public class eney : MonoBehaviour
{
    public Vector2 speed;
    void Start()
    {
        StartCoroutine(kill());
    }

    
    void Update()
    {
        transform.Translate(new Vector2 (speed.x * Time.deltaTime, speed.y * Time.deltaTime));
    }

    IEnumerator kill()
    {
        yield return new WaitForSeconds(10);
        Destroy(gameObject);
        
    }
    

}
