using System.Collections.Generic;
using UnityEngine;

public class TileManager : MonoBehaviour
{
    public GameObject[] tilePrefabs; //array to hold references to our tile prefabs
    public float zSpawn = 0f; //z position where the next tile will spawn
    public float tileLength = 30f; //length of each tile segment (must match your prefab size)
    public int numberOfTiles = 5; //number of tiles to keep active in the scene
    public Transform playerTransform; //reference to the player for position tracking
    private List<GameObject> activeTiles = new List<GameObject>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < numberOfTiles; i++)
        {
            if (i == 0)
            {
                //first tile is always the safe/empty tile
                SpawnTile(0);
            }
            else
            {
            //random tiles for other positions
            int randomIndex = Random.Range(0, tilePrefabs.Length);
            SpawnTile(randomIndex);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        // Safe zone buffer (35 units behind player)
        float safeZone = 35f;
        
        // Calculate threshold with safe zone
        float threshold = zSpawn - (numberOfTiles * tileLength);
        
        // Check if player (minus safe zone) has passed threshold
        if (playerTransform.position.z - safeZone > threshold)
        {
            // Spawn new tile
            int randomIndex = Random.Range(0, tilePrefabs.Length);
            SpawnTile(randomIndex);
            
            // Delete the oldest tile
            DeleteTile();
        }
    }

    public void SpawnTile(int tileIndex)
    {
        // Instantiate and store reference to the new tile
        GameObject go =  Instantiate(
            tilePrefabs[tileIndex], //which prefab to spawn
            transform.forward * zSpawn, //position along z-axis
            transform.rotation //keep default rotation
        );
        // Add to our tracking list
        activeTiles.Add(go);
        
        // Update spawn position for next tile
        zSpawn += tileLength;
    }

    private void DeleteTile()
    {
        // Destroy the oldest tile (first in list)
        Destroy(activeTiles[0]);
        
        // Remove it from our tracking list
        activeTiles.RemoveAt(0);
    }

}
