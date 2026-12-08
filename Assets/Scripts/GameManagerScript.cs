using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System;

public class GameManagerScript : MonoBehaviour
{
    public int maxAllowed = 3; //only 3 plants are allowed to be overgrown
    private int previousCount = -1; //tracks last printed count
    public bool isGameOver = false;

    public TextMeshProUGUI statusText;

    [Header("Seed Selection")]
    public TMP_Dropdown seedDropdown;
    public SeedType selectedSeed = SeedType.BlueFlowers;
    public float growthSpeedMultiplier = 1.0f;

    [Header("Seed Prefabs")]
    public GameObject blueFlowersPrefab;
    public GameObject redFlowersPrefab;
    public GameObject mushroomPrefab;

    [Header("Growth Speed Slider")]
    public Slider growthSpeedSlider;
    public TextMeshProUGUI growthSpeedValueText;

    [Header("Shift Timer")]
    public float shiftDuration = 60f;
    private float remainingTime;
    public TextMeshProUGUI timerText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (growthSpeedSlider != null)
        {
            UpdateGrowthSpeedLabel(growthSpeedSlider.value);
        }
        if (seedDropdown != null)
        {
            seedDropdown.onValueChanged.AddListener(OnSeedDropdownChanged);
            OnSeedDropdownChanged(seedDropdown.value);
        }
        if (growthSpeedSlider != null)
        {
            growthSpeedSlider.minValue = 0.2f;
            growthSpeedSlider.maxValue = 3.0f;
            growthSpeedSlider.value = Mathf.Clamp(growthSpeedMultiplier, 0.2f, 3.0f);

            growthSpeedSlider.onValueChanged.AddListener(OnGrowthSpeedChanged);
            OnGrowthSpeedChanged(growthSpeedSlider.value);
        }

        remainingTime = shiftDuration;
        UpdateTimerUI();
    }
    public void TrimOvergrownPlants()
    {
        if (isGameOver) return;

        List<PlantScript> overgrownPlants = new List<PlantScript>();
        PlantScript[] allPlants = FindObjectsByType<PlantScript>(FindObjectsSortMode.None);

        foreach (PlantScript plant in allPlants)
        {
            if (plant != null && plant.transform.localScale.y >= plant.maxHeight)
            {
                overgrownPlants.Add(plant);
            }
        }

        foreach (PlantScript plant in overgrownPlants)
        {
            if (plant.assignedTile != null)
            {
                plant.assignedTile.isOccupied = false;
            }
            Destroy(plant.gameObject);
        }

        previousCount = -1;
    }

    private void UpdateTimerUI()
    {
        if (timerText != null)
        {
            int secondsLeft = Mathf.CeilToInt(remainingTime);
            timerText.text = "Shift Time: " + secondsLeft + "s";
        }
    }

    public void OnSeedDropdownChanged(int index)
    {
        selectedSeed = (SeedType)index;
    }

    public void OnGrowthSpeedChanged(float newValue)
    {
        float clampedSpeed = Mathf.Clamp(newValue, 0.2f, 3.0f);
        UpdateGrowthSpeedLabel(clampedSpeed);

        PlantScript[] activePlants = FindObjectsByType<PlantScript>(FindObjectsSortMode.None);
        foreach (PlantScript plant in activePlants)
        {
            if (plant != null)
            {
                plant.SetSpeedMultiplier(clampedSpeed);
            }
        }
    }
    private void UpdateGrowthSpeedLabel(float speedValue)
    {
        if (growthSpeedValueText != null)
        {
            growthSpeedValueText.text = "Growth Speed: "+speedValue.ToString("0.0") + "x";
        }
    }

    public void SpawnPlantAt(Vector3 position, GameObject fallbackPrefab, SoilTileScript tile)
    {
        if (isGameOver || tile == null || tile.isOccupied)
        {
            return;
        }

        GameObject prefabToSpawn = GetPrefabForSeed(selectedSeed);
        if (prefabToSpawn == null)
        {
            prefabToSpawn = fallbackPrefab;
        }

        if (prefabToSpawn == null)
        {
            return;
        }

        GameObject newPlant = Instantiate(prefabToSpawn, position, Quaternion.identity);
        tile.isOccupied = true;

        PlantScript plantScript = newPlant.GetComponent<PlantScript>();
        if (plantScript != null)
        {
            plantScript.assignedTile = tile;
            plantScript.ConfigureSeed(selectedSeed, growthSpeedMultiplier);
        }
        else
        {
            Debug.LogWarning("WARNING: PlantScript missing on spawned plant prefab!");
        }
    }

    private GameObject GetPrefabForSeed(SeedType seed)
    {
        switch (seed)
        {
            case SeedType.BlueFlowers:
                return blueFlowersPrefab;
            case SeedType.RedFlowers:
                return redFlowersPrefab;
            case SeedType.Mushroom:
                return mushroomPrefab;
            default:
                return null;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (isGameOver) return; //stop running Update() if the game is over

        remainingTime -= Time.deltaTime; //count down
        if (remainingTime <= 0f) //check if time ran out
        {
            remainingTime = 0f;
            UpdateTimerUI();
            isGameOver = true;
            Debug.Log("SHIFT COMPLETE: Time is up!");

            if (timerText != null)
            {
                timerText.text = "SHIFT COMPLETE! Time is up!";
            }
            return;
        }

        UpdateTimerUI();

        //get all plants currently in scene
        PlantScript[] allPlants = FindObjectsByType<PlantScript>(FindObjectsSortMode.None);
        int overgrownCount = 0;

        Debug.Log("Total PlantScripts found: " + allPlants.Length + " | maxAllowed: " + maxAllowed);
        foreach (PlantScript p in allPlants)
        {
            if (p != null)
            {
                Debug.Log(" - " + p.gameObject.name + " | scaleY: " + p.transform.localScale.y + " / maxHeight: " + p.maxHeight);
            }
        }

        foreach (PlantScript plant in allPlants)
        {
            //check if plant reached max height
            if (plant.transform.localScale.y >= plant.maxHeight)
            {
                overgrownCount++;
            }
        }

        if (overgrownCount != previousCount)
        {
            Debug.Log("Overgrown plants: " + overgrownCount);
            previousCount = overgrownCount;

            if (statusText != null)
            {
                statusText.text = "Overgrown: " + overgrownCount + " / " + maxAllowed;
            }
        }

        //check game over condition
        if (overgrownCount >= maxAllowed)
        {
            isGameOver = true;
            Debug.Log("GAME OVER: Too many overgrown plants!");

            if (statusText != null)
            {
                statusText.text = "GAME OVER! Too many overgrown plants!";
            }
        }
    }
}