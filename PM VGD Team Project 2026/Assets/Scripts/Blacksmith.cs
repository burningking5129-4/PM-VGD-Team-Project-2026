using UnityEngine;

public class Blacksmith : MonoBehaviour
{
    public int agiCost = 1;
    public int endCost = 1;
    public int strCost = 1;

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

    public void upgradeAGI()
    {
        player.agility += 1;
        agiCost += 2;
    }

    public void upgradeSTR()
    {
        player.strength += 1;
        agiCost += 2;
    }

    public void upgradeEND()
    {
        player.endurance += 1;
        endCost += 2;
    }
}
