using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (seedDropdown != null)
        {
            seedDropdown.onValueChanged.AddListener(OnSeedDropdownChanged);
            OnSeedDropdownChanged(seedDropdown.value);
        }
    }
    public void OnSeedDropdownChanged(int index)
    {
        selectedSeed = (SeedType)index;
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

        //get all plants currently in scene
        PlantScript[] allPlants = FindObjectsByType<PlantScript>(FindObjectsSortMode.None);
        int overgrownCount = 0;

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