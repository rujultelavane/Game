using UnityEngine;
using UnityEngine.InputSystem;

public class PlantScript : MonoBehaviour
{
    public float growthSpeed = 0.2f;
    public float maxHeight = 2.0f;
    public float swaySpeed;
    public float swayAngle;
    public SoilTileScript assignedTile; //which tile the plant is on

    private float swayPhase;
    private float speedMultiplier = 1.0f;

    public void SetSpeedMultiplier(float multiplier)
    {
        speedMultiplier = Mathf.Clamp(multiplier, 0.2f, 3.0f);
    }

    public void ConfigureSeed(SeedType seedType, float growthMultiplier = 1.0f)
    {
        SetSpeedMultiplier(growthMultiplier);
        swayPhase = Random.Range(0f, Mathf.PI * 2f);

        switch (seedType)
        {
            case SeedType.BlueFlowers:
                growthSpeed = 0.55f;
                maxHeight = 1.7f;
                swaySpeed = 3.2f;
                swayAngle = 7.0f;
                break;

            case SeedType.RedFlowers:
                growthSpeed = 0.35f;
                maxHeight = 2.0f;
                swaySpeed = 2.0f;
                swayAngle = 4.0f;
                break;

            case SeedType.Mushroom:
                growthSpeed = 0.22f;
                maxHeight = 2.5f;
                swaySpeed = 1.2f;
                swayAngle = 2.5f;
                break;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (swaySpeed <= 0f)
        {
            swaySpeed = UnityEngine.Random.Range(0.5f, 2.0f);
        }
        if (swayAngle <= 0f)
        {
            swayAngle = UnityEngine.Random.Range(1.0f, 5.0f);
        }

    }

    // Update is called once per frame
    void Update()
    {
        //growing (vertical scale)
        if (transform.localScale.y < maxHeight)
        {
            float step = growthSpeed * speedMultiplier * Time.deltaTime;
            float nextY = Mathf.Min(transform.localScale.y + step, maxHeight);
            transform.localScale = new Vector3(transform.localScale.x, nextY, transform.localScale.z);
        }

        //swaying
        float zRotation = Mathf.Sin(Time.time * swaySpeed + swayPhase) * swayAngle;
        transform.localRotation = Quaternion.Euler(0, 0, zRotation);

    }
    void OnMouseOver() //right click for pruning/deleting plant
    {
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            //free soil space so you can plant another one
            if (assignedTile != null)
            {
                //Debug.Log("Deleting Plant");
                assignedTile.isOccupied = false;
            }
            Destroy(gameObject); //delete plant
        }
    }
}
