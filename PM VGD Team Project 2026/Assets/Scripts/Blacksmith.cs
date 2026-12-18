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
        if (player.moneyCount >= agiCost && gm.agiClicked == true)
        {
            player.moneyCount -= agiCost;
            player.agility += 1;
            agiCost += 2;
            gm.agiClicked = false;
        }
        if (player.moneyCount >= strCost && gm.strClicked == true)
        {
            player.moneyCount -= strCost;
            player.strength += 1;
            strCost += 2;
            gm.strClicked = false;
        }
        if (player.moneyCount >= endCost && gm.endClicked == true)
        {
            player.moneyCount -= endCost;
            player.endurance += 1;
            endCost += 2;
            player.hp += player.endurance * 5;
            player.maxhp = player.hp;
            gm.endClicked = false;
        }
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
