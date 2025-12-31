using UnityEngine;
using UnityEngine.UI; // Required for accessing Button components
using CesiumForUnity;

public class CityMenuController : MonoBehaviour
{
    [Header("Cesium Components")]
    [Tooltip("Cesium Georeference Object")]
    public CesiumGeoreference georeference;

    // We define a struct to pair a Button directly with its Location data
    [System.Serializable]
    public class CityTarget
    {
        public string name;
        public Button button; // Reference the Button-TextMeshPro here
        public double latitude;
        public double longitude;
        public double height = 200.0f;
    }

    [Header("City Configurations")]
    // This allows you to set up the button link and coordinates in one place in the Inspector
    public CityTarget newYork;
    public CityTarget amsterdam;
    public CityTarget jakarta;
    public CityTarget venice;
    public CityTarget singapore;

    private void Start()
    {
        // Check for Georeference
        if (georeference == null)
        {
            Debug.LogError("Cesium Georeference is not assigned in the Inspector.");
            return;
        }

        // Initialize all buttons
        SetupCityButton(newYork);
        SetupCityButton(amsterdam);
        SetupCityButton(jakarta);
        SetupCityButton(venice);
        SetupCityButton(singapore);
    }

    private void SetupCityButton(CityTarget city)
    {
        if (city.button != null)
        {
            // Remove existing listeners to prevent duplicates if Start is called again
            city.button.onClick.RemoveAllListeners();

            // Add the new listener
            city.button.onClick.AddListener(() => TeleportTo(city));
        }
        else
        {
            Debug.LogWarning($"Button for city '{city.name}' is not assigned in the Inspector.");
        }
    }

    private void TeleportTo(CityTarget loc)
    {
        if (georeference == null) return;

        georeference.SetOriginLongitudeLatitudeHeight(
            loc.longitude,
            loc.latitude,
            loc.height
        );

        Debug.Log($"Teleported to {loc.name} at ({loc.latitude}, {loc.longitude}, {loc.height})");
    }
}