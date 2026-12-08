using UnityEngine;

public class enemyProjectile : MonoBehaviour
{
    public float projDamage;
    public string elementType;

    public playerMovement player;
    public void Start()
    {
        if (player == null)
        {
            player = FindAnyObjectByType<playerMovement>();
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
