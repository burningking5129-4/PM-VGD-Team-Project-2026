using System.Collections;
using Unity.VisualScripting;
using UnityEngine;


public class rangedEnemy : MonoBehaviour
{
    public float health;
    public int enemyRoomNum;

    public float speed = 2f;
    public float attackCooldown = 1.5f;
    public string elementType;
    public int projLifespan;
    public int projVelocity;

    public bool isAttacking = false;
    public bool attackPlayer = false;
    public bool playerAround = false;

    public playerMovement player;
    public WeaponScript weapon;

    public GameObject projectile;
    public Transform firePoint;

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
        firePoint = transform.GetChild(0);
    }

    // Update is called once per frame
    void Update()
    {
        if (enemyRoomNum == player.playerRoomNum)
        {
            Vector3 direction = (destination.position - transform.position);
            moveAim = direction;
        }

        if (health <= 0)
        {
            Destroy(gameObject);
        }

        if (enemyRoomNum == player.playerRoomNum)
        {
            attackPlayer = true;
        }
        if (enemyRoomNum != player.playerRoomNum && playerAround == false)
        {
            attackPlayer = false;
        }

        if (attackPlayer == true && isAttacking==false)
        {
            isAttacking = true;
            StartCoroutine("attack");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "player" && GetComponent<BoxCollider2D>())
        {
            rb.linearVelocity = new Vector2(moveAim.x, moveAim.y) * -speed;
            playerAround = true;
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.tag == "player" && GetComponent<BoxCollider2D>())
        {
            rb.linearVelocity = new Vector2(moveAim.x, moveAim.y) * 0;
            playerAround = false;
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "attackBox" && GetComponent<CircleCollider2D>())
        {
            if (weapon.overlapping)
            {
                if (player.isAttacking == true)
                {
                    //this is helps the player if typing is in favor
                    if (elementType == "fire" && player.weaponHeld == "bow")
                    {
                        health -= weapon.weaponDamage * 1.5f;
                    }
                    else if (elementType == "water" && player.weaponHeld == "spear")
                    {
                        health -= weapon.weaponDamage * 1.5f;
                    }
                    else if (elementType == "nature" && player.weaponHeld == "sword")
                    {
                        health -= weapon.weaponDamage * 1.5f;
                    }

                    // this is for when the typing is not in favor for the player
                    else if (elementType == "fire" && player.weaponHeld == "spear")
                    {
                        health -= weapon.weaponDamage * 0.75f;
                    }
                    else if (elementType == "water" && player.weaponHeld == "sword")
                    {
                        health -= weapon.weaponDamage * 0.75f;
                    }
                    else if (elementType == "nature" && player.weaponHeld == "bow")
                    {
                        health -= weapon.weaponDamage * 0.75f;
                    }

                    //if typing doesn't have an effect, normal damage is dealt
                    else
                    {
                        health -= weapon.weaponDamage;
                    }
                }
            }
        }
    }

    IEnumerator attack()
    {
        yield return new WaitForSeconds(attackCooldown);
        if (isAttacking == true)
        {
            isAttacking = false;
            //this is the issue for the enemy not working, i belive its something to deal with the "destination" in "AddForce(destination.transform.forward * projVelocity)"
            GameObject p = Instantiate(projectile, firePoint.position, firePoint.rotation);
            p.GetComponent<Rigidbody>().AddForce(destination.transform.forward * projVelocity);
            Destroy(p, projLifespan);
        }

    }
}
