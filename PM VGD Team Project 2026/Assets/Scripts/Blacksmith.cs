using UnityEngine;

public class Blacksmith : MonoBehaviour
{
    public playerMovement player;
    gameManager gm;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("player").GetComponent<playerMovement>();
        gm = GameObject.Find("gameManager").GetComponent<gameManager>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "player")
        {
            Time.timeScale = 0;
            gm.upgradeScreen.SetActive(true);
        }
    }
}
