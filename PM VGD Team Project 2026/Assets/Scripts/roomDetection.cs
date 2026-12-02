using UnityEngine;

public class roomDetection : MonoBehaviour
{
    public int roomNum;
    public bool playerEntered;

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "player")
        {
            playerEntered = true;
        }
    }
    public void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "player")
        {
            playerEntered = false;
        }
    }
}
