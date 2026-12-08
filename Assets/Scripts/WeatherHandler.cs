using SimpleJSON;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class WeatherHandler : MonoBehaviour
{
    [SerializeField] private float latitude;
    [SerializeField] private float longitude;
    [SerializeField] private string url;
    [SerializeField] private string key;

    [SerializeField] private Light directionLight;
    [SerializeField] private Color color;

    [SerializeField] private WeatherData weatherData;

    private string jsonRaw;

    [SerializeField] private UnitType units;
    private void Awake()
    {
        
    }

    [SerializeField] private GameObject Panel;
    // static: conservan su valor al recargar la escena (reiniciar)
    private static bool hasLocation;
    private static float savedLatitude;
    private static float savedLongitude;

    private IEnumerator Start()
    {
        if (!hasLocation) yield break;

        // Esperar un frame para que primero se ejecute el login automatico
        yield return null;
        SelectLocation(savedLatitude, savedLongitude);
    }

    public void MexicoSelected() => SelectLocation(23.634501f, -102.552784f);
    public void ReinoUnidoSelected() => SelectLocation(55.378051f, -3.435973f);
    public void ChinaSelected() => SelectLocation(35.86166f, 104.195397f);

    private void SelectLocation(float newLatitude, float newLongitude)
    {
        latitude = savedLatitude = newLatitude;
        longitude = savedLongitude = newLongitude;
        hasLocation = true;

        url = $"https://api.openweathermap.org/data/4.0/onecall/current?lat={latitude}&lon={longitude}&appid={key}&units={units}";
        StartCoroutine(RetrieveWeather());

        Panel.SetActive(false);
        GameManager.Instance.StartGame();
    }

    private IEnumerator RetrieveWeather()
    {
        UnityWebRequest request = new UnityWebRequest(url);
        request.downloadHandler = new DownloadHandlerBuffer();
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            StopCoroutine(RetrieveWeather());
            Debug.Log(request.error);
        }
        else
        {
            jsonRaw = request.downloadHandler.text;
            DecodeJSON();
        }
    }
    private void DecodeJSON()
    {
        JSONNode json = JSON.Parse(jsonRaw);
        string timezoneString = json["timezone"];
        weatherData.city = timezoneString.Split('/')[0];
        weatherData.continent = timezoneString.Split('/')[0];
        weatherData.actualTemp = json["data"][0]["temp"];
        weatherData.description = json["data"][0]["weather"][0]["description"];
        weatherData.windSpeed = json["data"][0]["wind_speed"];

        ChangeEnviroment();
    }
    public void ChangeEnviroment()
    {
        switch (weatherData.actualTemp)
        {
            case float temp when weatherData.actualTemp < 15:
                {
                    color = new Color(0.3361072f, 0.7830189f, 1f);
                    break;
                }
            case float temp when weatherData.actualTemp < 15 && weatherData.actualTemp < 30:
                {
                    color = new Color(0.8018868f, 0.589559f, 1f);
                    break;
                }
            case float temp when weatherData.actualTemp >= 30:
                {
                    color = new Color(0.8f, 0.3047248f, 1f);
                    break;
                }
        }
        directionLight.color = color;
    }

}


[Serializable]
public struct WeatherData
{
    public string continent;
    public string city;
    public float actualTemp;
    public string description;
    public string windSpeed;
}
public enum UnitType
{
    standard,

    metric,

    imperial,

}
