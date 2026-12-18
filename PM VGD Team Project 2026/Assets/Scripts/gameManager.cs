using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using Unity.Cinemachine;
using System;
using System.Text;

public class gameManager : MonoBehaviour
{
    public playerMovement player;
    public WeaponScript weapon;

    public TextMeshProUGUI gelors;
    public TextMeshProUGUI agiScore;
    public TextMeshProUGUI endScore;
    public TextMeshProUGUI strScore;

    public GameObject deathScreen;
    public GameObject upgradeScreen;
    public GameObject statScreen;
    public GameObject bankScreen;

    public bool statScreenOpen = false;
    public bool agiClicked = false;
    public bool endClicked = false;
    public bool strClicked = false;
    public bool depositClicked = false;
    public bool withdrawClicked = false;

    public Image healthBar;
    public GameObject Coin;
    public CinemachineCamera camera;
    public Camera mainCamera;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        if (SceneManager.GetActiveScene().buildIndex != 5)
        {
            deathScreen = GameObject.Find("DeathScreen");
            deathScreen.SetActive(false);
            upgradeScreen = GameObject.Find("upgradeScreen");
            upgradeScreen.SetActive(false);
            statScreen = GameObject.Find("statScreen");
            statScreen.SetActive(false);
            bankScreen = GameObject.Find("bankMenu");
            bankScreen.SetActive(false);
            
            DontDestroyOnLoad(camera);
            mainCamera = Camera.main;
            DontDestroyOnLoad(mainCamera);
            Time.timeScale = 1;
            Coin = GameObject.Find("CoinSFX");

            player = GameObject.Find("player").GetComponent<playerMovement>();

            healthBar = GameObject.Find("HealthBar").GetComponent<Image>();

            gelors = GameObject.Find("gelors").GetComponent<TextMeshProUGUI>();
            //agiScore = GameObject.Find("agilityText").GetComponent<TextMeshProUGUI>();
            //strScore = GameObject.Find("strengthText").GetComponent<TextMeshProUGUI>();
            //endScore = GameObject.Find("enduranceText").GetComponent<TextMeshProUGUI>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        gelors.text = "Gelors: " + player.moneyCount;
        agiScore.text = "Agility: " + player.agility;
        endScore.text = "Endurance: " + player.endurance;
        strScore.text = "Strength: " + player.strength;

        if (healthBar != null)
        {
            healthBar.fillAmount = (float)player.hp / (float)player.maxhp;
        }

        if (player.hp <= 0f)
        {
            Console.WriteLine("yourbad");
            Time.timeScale = 0;
            deathScreen.SetActive(true);
        }
    }

    public void LoadLevel(int levelID)
    {
        if (levelID >= SceneManager.sceneCountInBuildSettings)
            Debug.Log("Level ID is too high: " + levelID);
        else
            SceneManager.LoadScene(levelID);
    }

    public void LoadCity()
    {
        LoadLevel(0);
        deathScreen.SetActive(false);
        player.hp = player.maxhp;
    }

    public void quit()
    {
        Application.Quit();
    }

    public void closeOut()
    {
        upgradeScreen.SetActive(false);
        bankScreen.SetActive(false);
        Time.timeScale = 1;
    }

    public void agiClick()
    {
        agiClicked = true;

    }

    public void endClick()
    {
        endClicked = true;
    }

    public void strClick()
    {
        strClicked = true;
    }
    public void depositClick()
    {
        depositClicked = true;
        Coin.SetActive(true);
    }
    public void withdrawClick()
    {
        withdrawClicked = true;
        Coin.SetActive(true);
    }
}
