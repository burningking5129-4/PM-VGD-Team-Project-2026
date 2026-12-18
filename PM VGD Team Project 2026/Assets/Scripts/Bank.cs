using UnityEngine;

public class Bank : MonoBehaviour
{
    playerMovement player;
    gameManager gm;
    public GameObject Coin;
    public int bankMoneyCount;
    public int transferAmount;
<<<<<<< Updated upstream
    
=======
   
>>>>>>> Stashed changes
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("player").GetComponent<playerMovement>();
        gm = GameObject.Find("gameManager").GetComponent<gameManager>();
        bankMoneyCount = player.bankMoney;
        
    }

    // Update is called once per frame
    void Update()
    {
        if (player.moneyCount > 0 && gm.depositClicked == true)
        {
            bankMoneyCount = player.moneyCount;
            player.bankMoney = player.moneyCount;
            player.moneyCount = 0;
            gm.depositClicked = false;
<<<<<<< Updated upstream
            Coin.SetActive(true);
=======
           
>>>>>>> Stashed changes
        }
        if (gm.withdrawClicked == true)
        {
            player.moneyCount = bankMoneyCount;
            player.bankMoney = 0;
            bankMoneyCount = 0;
            gm.withdrawClicked = false;
            
        }
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "player")
        {
            Time.timeScale = 0;
            gm.bankScreen.SetActive(true);
        }
    }


}
