using UnityEngine;
using UnityEngine.InputSystem;

/*
 * Handles tile-level planting filtered by layer and tag
 * so clicks only plant seeds on valid soil tiles
 */
public class SoilTileScript : MonoBehaviour
{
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
            if (Camera.main == null) return;

            Vector2 mousePos = Mouse.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(mousePos);

            if (Physics.Raycast(ray, out RaycastHit hit))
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