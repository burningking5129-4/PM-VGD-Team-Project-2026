using UnityEngine;

public class enemyProjectile : MonoBehaviour
{
    public float projDamage;
    public float projVelocity = 1f;
    public string elementType;
    public bool SHOOTME = true;

    Rigidbody2D rb;
    Transform destination;
    Vector2 moveAim;

    public playerMovement player;
    public void Start()
    {
        if (player == null)
        {
            player = FindAnyObjectByType<playerMovement>();
        }

        rb = GetComponent<Rigidbody2D>();

        destination = GameObject.Find("player").transform;
        SHOOTME = true;
        
    }
    public void Update()
    {
        if (SHOOTME == true)
        {
            SHOOTME = false;
            Vector3 direction = (destination.position - transform.position);
            moveAim = direction;
            rb.linearVelocity = new Vector2(moveAim.x, moveAim.y) * projVelocity;
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "player")
        {
            if (player.armorType == "fire" && elementType == "water")
            {
                player.hp -= projDamage * 1.5f;
            }
            else if (player.armorType == "water" && elementType == "nature")
            {
                player.hp -= projDamage * 1.5f;
            }
            else if (player.armorType == "nature" && elementType == "fire")
            {
                player.hp -= projDamage * 1.5f;
            }
            else
            {
                player.hp -= projDamage;
            }

            Destroy(gameObject);
        }
    }
}
