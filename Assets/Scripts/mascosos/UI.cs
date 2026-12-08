using NUnit.Framework;
using PlayFab.ProgressionModels;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class UI : MonoBehaviour
{
    [SerializeField] private SelectionManager selectionManager;
    [SerializeField] private GameObject constructionMenu;
    [SerializeField] private GameObject upgradeMenu;

    [SerializeField] private UnityEvent MilitiaTowerButton;
    [SerializeField] private UnityEvent RangersTowerButton;
    [SerializeField] private UnityEvent MortarTowerButton;
    [SerializeField] private UnityEvent SellTowerButton;
    [SerializeField] private GameObject joystickParent;

    [Header("Leaderboard")]
    [SerializeField] private GameObject leaderboard;
    [SerializeField] private GameObject scoreEntryPrefab;
    [SerializeField] private GameObject scoreEntryParent;

    public void TowerSelectionMenu()
    {
        constructionMenu.SetActive(false);
        upgradeMenu.SetActive(false);

        Vector2 menuPosition = Input.mousePosition;

        if (!selectionManager.selectedTower.spawned)
        {
            constructionMenu.SetActive(true);
            constructionMenu.GetComponent<RectTransform>().position = menuPosition;
        }
        else
        {
            upgradeMenu.SetActive(true);
            upgradeMenu.GetComponent<RectTransform>().position = menuPosition;
        }

    }

    public void InteractedWithUI()
    {
        constructionMenu.SetActive(false);
        upgradeMenu.SetActive(false);
    }

    public void Restart()
    {
        
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }


    public void MilitiaTowerSelected()
    {
        MilitiaTowerButton.Invoke();
    }

    public void RangersTowerSelected()
    {
        RangersTowerButton.Invoke();
    }

    public void MortarTowerSelected()
    {
        MortarTowerButton.Invoke();
    }

    public void SellTowerSelected()
    {
        SellTowerButton.Invoke();
    }

    public void OpenLeaderboard()
    {
        FindAnyObjectByType<PlayfabHandler>().UpdateScore();
        FindAnyObjectByType<PlayfabHandler>().GetLeaderboard();
    }

    public void UpdateLeaderboard(List<EntityLeaderboardEntry> entries)
    {
        leaderboard.SetActive(true);

        foreach (EntityLeaderboardEntry entry in entries)
        {
            GameObject entryObject = Instantiate(scoreEntryPrefab, scoreEntryParent.transform);

            entryObject.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = entry.Rank.ToString();
            entryObject.transform.GetChild(2).GetComponent<TextMeshProUGUI>().text = entry.Entity.Id.ToString();
            entryObject.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = entry.Scores[0].ToString();
        }
    }
    private void Awake()
    {
        //if (SystemInfo.deviceType == DeviceType.Desktop)
        //{
        //    joystickParent.SetActive(false);
        //}
        //else if (SystemInfo.deviceType == DeviceType.Handheld)
        //{
        //    joystickParent.SetActive(true);
        //}

    }
}
