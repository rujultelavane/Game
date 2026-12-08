using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlantScript : MonoBehaviour
{
    /*
     * Controls an individual plant's vertical growth, Animation-driven swaying, 
     * and right click pruning.
     */
    public float growthSpeed = 0.2f;
    public float maxHeight = 2.0f;
    public float swaySpeed = 1.0f;
    public float swayAngle = 5.0f; //basically unnecessary but kept if referenced somewhere else
    public SoilTileScript assignedTile; //which tile the plant is on

    //private float swayPhase;
    private float speedMultiplier = 1.0f;
    private Animator animator;

    /*Updates plant's speed multiplier and syncs sway animation speed*/
    public void SetSpeedMultiplier(float multiplier)
    {
        speedMultiplier = Mathf.Clamp(multiplier, 0.2f, 3.0f);
        SyncAnimatorSpeed();
    }

    /*Configure seed-specific growth rate, height limit, and sway speed*/
    public void ConfigureSeed(SeedType seedType, float growthMultiplier = 1.0f)
    {
        //swayPhase = Random.Range(0f, Mathf.PI * 2f);

        switch (seedType)
        {
            case SeedType.BlueFlowers:
                growthSpeed = 0.55f;
                swaySpeed = 3.2f;
                swayAngle = 7.0f;
                if (maxHeight <= 0f)    maxHeight = 1.7f;
                break;

            case SeedType.RedFlowers:
                growthSpeed = 0.35f;
                if (maxHeight <= 0f) maxHeight = 2.0f;
                swaySpeed = 2.0f;
                swayAngle = 4.0f;
                break;

            case SeedType.Mushroom:
                growthSpeed = 0.22f;
                if (maxHeight <= 0f) maxHeight = 2.5f;
                swaySpeed = 1.2f;
                swayAngle = 2.5f;
                break;
        }
        SetSpeedMultiplier(growthMultiplier);
    }

    private void SyncAnimatorSpeed()
    {
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }
        if (animator != null)
        {
            animator.speed = swaySpeed * speedMultiplier;
        }
    }

    void Start()
    {
        animator = GetComponentInChildren<Animator>();

        if (swaySpeed <= 0f)
        {
            swaySpeed = UnityEngine.Random.Range(0.5f, 2.0f);
        }
        SyncAnimatorSpeed();

    }

    void Update()
    {
        //growing until maxHeight (vertical scale)
        if (transform.localScale.y < maxHeight)
        {
            float step = growthSpeed * speedMultiplier * Time.deltaTime;
            float nextY = Mathf.Min(transform.localScale.y + step, maxHeight);
            float nextX = Mathf.Min(transform.localScale.x + step, maxHeight);
            float nextZ = Mathf.Min(transform.localScale.z + step, maxHeight);
            transform.localScale = new Vector3(nextX, nextY, nextZ);
        }

        ////swaying -- commented because now handled through Animation
        //float zRotation = Mathf.Sin(Time.time * swaySpeed + swayPhase) * swayAngle;
        //transform.localRotation = Quaternion.Euler(0, 0, zRotation);

    }

    /*right click for pruning/deleting plant and frees assigned soil tile*/
    void OnMouseOver()
    {
        if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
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
