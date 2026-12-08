using PlayFab;
using PlayFab.ClientModels;
using PlayFab.ProgressionModels;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SocialPlatforms;
using StatisticUpdate = PlayFab.ProgressionModels.StatisticUpdate;

public class PlayfabHandler : MonoBehaviour
{
    [Header("Info")]
    [SerializeField] private string titleID;
    [Header("Registration")]
    [SerializeField] private TMP_InputField usernameField;
    [SerializeField] private TMP_InputField emailField;
    [SerializeField] private TMP_InputField passwordField;
    [SerializeField] private TMP_InputField confirmPasswordField;
    [Header("Login")]
    [SerializeField] private TMP_InputField loginUsernameField;
    [SerializeField] private TMP_InputField loginPasswordField;
    [Header("Events")]
    [SerializeField] private UnityEvent onRegisterSuccess;
    [SerializeField] private UnityEvent onLoginSuccess;
    [SerializeField] private UnityEvent<List<EntityLeaderboardEntry>> onLeaderboardResponse;

    [Header("Statistics")]
    public int squadsDefeated;

    private void Awake()
    {
       
        PlayFabSettings.TitleId = titleID;
    }

    private void Start()
    {
        // La sesion de PlayFab es estatica y sobrevive al recargar la escena
        if (PlayFabClientAPI.IsClientLoggedIn())
        {
            onLoginSuccess.Invoke();
        }
    }

    public void RegisterUser()
    {
        if (passwordField.text != confirmPasswordField.text)
        {
            return;
        }

        RegisterPlayFabUserRequest request = new RegisterPlayFabUserRequest
        {
            Username = usernameField.text,
            Email = emailField.text,
            Password = passwordField.text,
            RequireBothUsernameAndEmail = true,
        };

        PlayFabClientAPI.RegisterPlayFabUser(request, RegisterSuccess, PlayfabError);
    }

    public void RegisterSuccess(RegisterPlayFabUserResult result)
    {
        onRegisterSuccess.Invoke();
    }

    public void LoginSuccess(LoginResult result)
    {
        onLoginSuccess.Invoke();
       
    }

    public void PlayfabError(PlayFabError error)
    {
        Debug.Log(error);
    }
    public void LoginUser()
    {
        LoginWithPlayFabRequest request = new LoginWithPlayFabRequest

        {

            Username = loginUsernameField.text,
            Password = loginPasswordField.text,
        };

        PlayFabClientAPI.LoginWithPlayFab(request, LoginSuccess, PlayfabError);
    }

    public void UpdateScore()
    {
        UpdateStatisticsRequest request = new UpdateStatisticsRequest
        {

            Statistics = new List<StatisticUpdate>
            {
                new StatisticUpdate
                {
                    Name = "SquadsDefeated",
                    Scores = new List<string>
                    {
                        squadsDefeated.ToString()
                    },
                }
            }
        };
        PlayFabProgressionAPI.UpdateStatistics(request, UpdateScoreResponse, PlayfabError);
    }
    public void GetLeaderboard()
    {
        GetEntityLeaderboardRequest request = new GetEntityLeaderboardRequest
        {
            LeaderboardName = "SquadsDefeatedLeaderboard",
            PageSize = 5,
            StartingPosition = 1,

        };

        PlayFabProgressionAPI.GetLeaderboard(request, GetLeaderboardResponse, PlayfabError);
    }
    public void GetLeaderboardResponse(GetEntityLeaderboardResponse response)
    {
        onLeaderboardResponse.Invoke(response.Rankings);
    }
    public void UpdateScoreResponse(UpdateStatisticsResponse response)
    {

    }
}

