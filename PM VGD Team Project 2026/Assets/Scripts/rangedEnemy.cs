using System.Collections;
using TMPro;
using Unity.Cinemachine;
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
    public bool vunerable = false;

    public playerMovement player;
    public WeaponScript weapon;

    public Collider2D runDectCollider;
    public Collider2D enemyCollider;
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
        runDectCollider = GetComponent<BoxCollider2D>();
        enemyCollider = GetComponent<Collider2D>();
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
        if (other.gameObject.tag == "player" || other.gameObject.tag == "spear" || other.gameObject.tag == "bow" || other.gameObject.tag == "sword")
        {
            GetComponent<BoxCollider2D>().enabled = false;
            rb.linearVelocity = new Vector2(moveAim.x, moveAim.y) * -speed;
            playerAround = true;
            vunerable = true;
            StartCoroutine("detection");
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
       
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
            p.GetComponent<Rigidbody2D>().AddForce(destination.transform.forward * projVelocity);
            Destroy(p, projLifespan);
        }

    }
    IEnumerator detection()
    {
        yield return new WaitForSeconds(5);
        GetComponent<BoxCollider2D>().enabled = true;
    }
}
