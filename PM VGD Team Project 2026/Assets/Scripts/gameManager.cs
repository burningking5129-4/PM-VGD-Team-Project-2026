using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using Unity.Cinemachine;
using System;

public class gameManager : MonoBehaviour
{
    public playerMovement player;
    public WeaponScript weapon;

    public TextMeshProUGUI gelors;

    public GameObject deathScreen;
    public GameObject upgradeScreen;

    public Image healthBar;

    public CinemachineCamera camera;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        if (SceneManager.GetActiveScene().buildIndex != 5)
        {
            deathScreen = GameObject.Find("DeathScreen");
            deathScreen.SetActive(false);
            upgradeScreen = GameObject.Find("upgradeScreen");
            upgradeScreen.SetActive(false);
            DontDestroyOnLoad(camera);
            Time.timeScale = 1;

            player = GameObject.Find("player").GetComponent<playerMovement>();

            healthBar = GameObject.Find("HealthBar").GetComponent<Image>();

            gelors = GameObject.Find("gelors").GetComponent<TextMeshProUGUI>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        gelors.text = "Gelors: " + player.moneyCount;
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
    }

    public void quit()
    {
        Application.Quit();
    }

    public void closeOut()
    {
        upgradeScreen.SetActive(false);
        Time.timeScale = 1;
    }
}
