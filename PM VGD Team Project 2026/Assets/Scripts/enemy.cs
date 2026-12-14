using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class enemy : MonoBehaviour
{
    public float health;
    public int enemyRoomNum;

    public float speed = 2f;
    public float strength = 10f;
    public float attackCooldown = 1.5f;
    public string elementType;

    public bool isAttacking = false;
    public bool attackPlayer = false;
    public bool isBoss = false;

    public playerMovement player;
    public WeaponScript weapon;

    Rigidbody2D rb;
    Transform destination;
    Vector2 moveAim;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        attackPlayer = false;

        if (player == null)
        {
            // Finds the player automatically in the scene
            player = FindAnyObjectByType<playerMovement>();
        }
        //playerRoomNum = 0;
        rb = GetComponent<Rigidbody2D>();
        destination = GameObject.Find("player").transform;
        weapon = player.currentWeaponObj.GetComponent<WeaponScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if (attackPlayer == true)
        {
            Vector3 direction = (destination.position - transform.position);
            moveAim = direction;
            rb.linearVelocity = new Vector2(moveAim.x, moveAim.y) * speed;
        }

        if(health <= 0)
        {
            Destroy(gameObject);
            player.moneyCount++;
        }

        if(enemyRoomNum == player.playerRoomNum)
        {
            attackPlayer = true;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "player")
        {
            isAttacking = true;

            //this checks if the armor typing is not in favor for the player,
            //if the typing is not against the player the enemy deals their normal damage.
            //We can easly make it help the player as well if the typing is in favor,
            //but thats more of a balancing issue that we can deal with in BETA
            if (player.armorType == "fire" && elementType == "water")
            {
                player.hp -= strength * 1.5f + player.strength;
            }
            else if (player.armorType == "water" && elementType == "nature")
            {
                player.hp -= strength * 1.5f + player.strength;
            }
            else if (player.armorType == "nature" && elementType == "fire")
            {
                player.hp -= strength * 1.5f + player.strength;
            }
            else
            {
                player.hp -= strength;
            }

                StartCoroutine("damageCooldown");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        /*
        if (other.gameObject.tag == "player")
        {
            if (enemyRoomNum == player.playerRoomNum)
            {
                attackPlayer = true;
            }
        }
        */
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "attackBox")
        {
            if (weapon.overlapping)
            {
                if (player.isAttacking == true)
                {
                    //this is helps the player if typing is in favor
                    if (elementType == "fire" && player.weaponHeld == "bow")
                    {
                        health -= weapon.weaponDamage * 1.5f + player.strength;
                    }
                    else if (elementType == "water" && player.weaponHeld == "spear")
                    {
                        health -= weapon.weaponDamage * 1.5f + player.strength;
                    }
                    else if (elementType == "nature" && player.weaponHeld == "sword")
                    {
                        health -= weapon.weaponDamage * 1.5f + player.strength;
                    }

                    // this is for when the typing is not in favor for the player
                    else if(elementType == "fire" && player.weaponHeld == "spear")
                    {
                        health -= weapon.weaponDamage * 0.75f + player.strength;
                    }
                    else if (elementType == "water" && player.weaponHeld == "sword")
                    {
                        health -= weapon.weaponDamage * 0.75f + player.strength;
                    }
                    else if (elementType == "nature" && player.weaponHeld == "bow")
                    {
                        health -= weapon.weaponDamage * 0.75f + player.strength;
                    }

                    //if typing doesn't have an effect, normal damage is dealt
                    else
                    {
                        health -= weapon.weaponDamage + player.strength;
                        Debug.Log(weapon.weaponDamage + player.strength);
                    }
                }
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        StopCoroutine("damageCooldown");
        speed = 2;
    }

    IEnumerator damageCooldown()
    {
        speed = 0;
        isAttacking = false;
        yield return new WaitForSeconds(attackCooldown);

        player.hp -= strength;
        isAttacking = true;
        StartCoroutine("damageCooldown");

    }
}
