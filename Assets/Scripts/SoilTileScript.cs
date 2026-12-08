using UnityEngine;
using UnityEngine.InputSystem;

/*
 * Handles tile-level planting filtered by layer and tag
 * so clicks only plant seeds on valid soil tiles
 */
public class SoilTileScript : MonoBehaviour
{
    [Header("Interaction Filtering")]
    /*Restricts raycasts so only objects on the SoilTile layer are hit*/
    public LayerMask soilTileLayer;

    public bool isOccupied = false;
    public GameObject plantPrefab;
    public GameManagerScript gameManager;

    void Awake()
    {
        if(gameManager == null)
        {
            gameManager = FindFirstObjectByType<GameManagerScript>();
        }
    }

    void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) //left click
        {
            if (Camera.main == null) return; //edge case: camera doesnt exist

            Vector2 mousePos = Mouse.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(mousePos);

            //raycast only against colliders on the assigned SoilTile layer
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, soilTileLayer))
            {
                SoilTileScript hitTile = hit.collider.GetComponent<SoilTileScript>();
                if (hitTile == this && !isOccupied && gameManager != null)
                {
                    gameManager.SpawnPlantAt(hit.point, plantPrefab, this);
                }
            }
        }
    }
}