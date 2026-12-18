using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class playerMovement : MonoBehaviour
{
    //player movement variables \ speed doesnt change in script, must change in inspector
    public float hp = 100f;
    public float maxhp = 100f;
    public float agility = 1f;
    public float endurance = 1f;
    public float strength = 1f;

    public int moneyCount = 0;
    public int playerRoomNum;
    public int bankMoney = 0;

    public string foundWeapon;
    public string[] weaponsKnown;
    public string[] gate;
    public string findingGate;
    public string weaponHeld;
    public string currentArmor = "none";
    public string armorType = "none";
    public string fireArmor = "fire";
    public string waterArmor = "water";
    public string natureArmor = "nature";

    public bool isWeaponHeld = false;

    /*
    the current armor system works by colliding with a armor stand to swap between armor sets.
    Once it collides with an amror stand, it updates "currentArmor" to the corisponding armor and the booligan 
    "armorFlag" turns true and alows an if statement to be run which activates the fuction "armorUpdate". 
    in armorUpdate, its basically a giant if statement that currentlyonly applies an increase in max health, 
    it would be hard to have it affect the damage buffs/debuffs becausethe statement that effects 
    enemy's health and player's health isn't within "playerMovement". For having the armor being upgraded, 
    we change the name of the armor veriable's into something like "advancedFire" and a if statement within armorUpdate
    has its corresponding effects.
    */
    public bool armorFlag = false;
    public bool isAttacking = false;
    public bool canAttack = false;
    public bool playaudio = false;
    public bool stopaudio = false;

    
    public GameObject loadWeapon;
    public GameObject currentWeaponObj;
    public GameObject findingWeapon;
    public GameObject spawnPoint;
    public Collider2D currentWeaponCol;

    public GameObject audiosource;
    public gameManager gm;
    public WeaponScript weapon;
    public roomDetection roomDec;

    Camera cam;
    Transform weaponSlot;
    public Rigidbody2D rb;
    public Vector2 moveInput;
    public Canvas canvas;

    //initializes variables
    void Start()
    {
        hp = 100;
        maxhp = 100;
        gameObject.transform.position = spawnPoint.transform.position;
        DontDestroyOnLoad(gm);
        DontDestroyOnLoad(gameObject);
        DontDestroyOnLoad(canvas);
        weaponSlot = transform.GetChild(0);
        rb.GetComponent<Rigidbody2D>();
        weaponsKnown = new string[3];
        gate = new string[3];
        weaponsKnown[0] = "sword";
        weaponsKnown[1] = "spear";
        weaponsKnown[2] = "bow";
        gate[0] = "fireGate";
        gate[1] = "waterGate";
        gate[2] = "natureGate";
    }

    //defines the velocity
    void Update()
    {
        rb.linearVelocity = moveInput * agility;
        rb.rotation = Mathf.Atan2(Camera.main.ScreenToWorldPoint(Input.mousePosition).y - transform.position.y, Camera.main.ScreenToWorldPoint(Input.mousePosition).x - transform.position.x) * Mathf.Rad2Deg;

        if (armorFlag == true)
        {
            armorFlag = false;
            armorUpdate();
        }
    }

    //moves the player
    public void Move(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public string findWeaponName()
    {
        for (int i = 0; i < weaponsKnown.Length; i++)
        {
            if (findingWeapon.tag == weaponsKnown[i])
            {
                foundWeapon = weaponsKnown[i];
            }
        }
        return foundWeapon;
    }

    public string findGate()
    {
        for (int i = 0; i < gate.Length; i++)
        {
            if (findingGate == gate[i])
            {
                findingGate = gate[i]; ;
            }
        }
        return findingGate;
    }

    public void attack()
    {
        if (isWeaponHeld)
        {
            weapon.Attack();
        }
    }

    public void interact(InputAction.CallbackContext context)
    {
        if (context.ReadValueAsButton())
        {

        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        findingWeapon = collision.gameObject;
        if (currentWeaponObj == null)
        {
            if (collision.gameObject.tag == findWeaponName())
            {
                collision.gameObject.transform.SetPositionAndRotation(weaponSlot.position, weaponSlot.rotation);

                weaponHeld = collision.gameObject.tag;

                collision.gameObject.transform.SetParent(weaponSlot);

                collision.rigidbody.bodyType = RigidbodyType2D.Kinematic;

                collision.collider.enabled = false;

                collision.rigidbody.linearVelocity = Vector3.zero;

                currentWeaponObj = collision.gameObject;
                currentWeaponCol = currentWeaponObj.GetComponent<Collider2D>();
                weapon = currentWeaponObj.GetComponent<WeaponScript>();
                canAttack = true;

                isWeaponHeld = true;
            }
        }
        findingGate = collision.gameObject.tag;
        if (collision.gameObject.tag == findGate())
        {
            if (findGate() == "fireGate")
            {
                SceneManager.LoadScene(1);
            }
            else if (findGate() == "waterGate")
            {
                SceneManager.LoadScene(3);
            }
            else if (findGate() == "natureGate")
            {
                SceneManager.LoadScene(2);
            }
            if (collision.gameObject.tag == "dungonExit")
            {
                SceneManager.LoadScene(4);
            }
        }

        if (collision.gameObject.tag == "fireArmorStand")
        {
            armorFlag = true;
            currentArmor = fireArmor;
            armorType = "fire";
        }
        else if (collision.gameObject.tag == "waterArmorStand")
        {
            armorFlag = true;
            currentArmor = waterArmor;
            armorType = "water";
        }
        else if (collision.gameObject.tag == "natureArmorStand")
        {
            armorFlag = true;
            currentArmor = natureArmor;
            armorType = "nature";
        }
        else if (collision.gameObject.tag == "emptyArmorStand")
        {
            armorFlag = true;
            currentArmor = "none";
            armorType = "none";
        }
        if (collision.gameObject.tag == "coin")
        {
            moneyCount++;
        }
        if (collision.gameObject.tag == "blacksmithDoor")
        {
            SceneManager.LoadScene(6);
        }
        if(collision.gameObject.tag == "bankDoor")
        {
            SceneManager.LoadScene(7);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "room")
        {
            playerRoomNum = other.GetComponent<roomDetection>().roomNum;
        }

        if (other.gameObject.tag == "Boss trigger");
        {
            gameObject.tag = "RoomMusic"; stopaudio = true;
            gameObject.tag = "BossMusic"; playaudio = true;

        
        }
    }
    public void Drop()
    {
        if (currentWeaponObj != null)
        {
            currentWeaponCol.enabled = true;
            weaponSlot.DetachChildren();
            weapon.weaponRb.linearVelocity = Vector2.zero;
            currentWeaponObj = null;

            isWeaponHeld = false;
        }
    }
    public void armorUpdate()
    {
        if (currentArmor == "none")
        {
            maxhp = 100;
        }

        else if (currentArmor == "fire")
        {
            maxhp = 125;
        }
        else if (currentArmor == "advancedFire")
        {
            maxhp = 150;
        }
        else if (currentArmor == "masterFire")
        {
            maxhp = 200;
        }

        else if (currentArmor == "water")
        {
            maxhp = 125;
        }
        else if (currentArmor == "advancedWater")
        {
            maxhp = 150;
        }
        else if (currentArmor == "masterWater")
        {
            maxhp = 200;
        }

        else if (currentArmor == "nature")
        {
            maxhp = 125;
        }
        else if (currentArmor == "advancedNature")
        {
            maxhp = 150;
        }
        else if (currentArmor == "masterNature")
        {
            maxhp = 200;
        }
    }

    public void openStatScreen()
    {
        if (gm.statScreenOpen == false)
        {
            gm.statScreen.SetActive(true);
            gm.statScreenOpen = true;
        }
        else
        {
            gm.statScreen.SetActive(false);
            gm.statScreenOpen = false;
        }
    }
}

