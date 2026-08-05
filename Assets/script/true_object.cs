using UnityEngine;

public class true_object : MonoBehaviour
{
    public GameObject[] my_true_object;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            for (int  i = 0; i < my_true_object.Length; i++)
            {
                my_true_object[i].gameObject.SetActive(true);
            }
            Destroy(gameObject);
        }
    }

}
