using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    public GameObject platformPrefab;

    public float levelWidth;
    public float minY = .2f;
    public float maxY = 1.5f;
    public List<GameObject> platforms ;
    public float maxHeight;

    // Start is called before the first frame update
    void Start()
    {
        //platforms = new List<GameObject>();
        maxHeight = GeneratePlatforms(0,50);
    }

    public void RefreshPlatform(float height)
    {
        int destroyedPlatforms = 0;
        for(int i = 0; i < platforms.Count; i++)
        {
            if(platforms[i].transform.position.y >= height)
            {
                break;
            }
            else
            {
                Destroy(platforms[i]);
                platforms.Remove(platforms[i]);
                destroyedPlatforms++;
            }
        }
        maxHeight = GeneratePlatforms(maxHeight, destroyedPlatforms);
    }
    private float GeneratePlatforms(float height, int numberOfPlatforms)
    {
        Vector3 spawnPosition = new Vector3(0, height, 0);
        for(int i = 0; i < numberOfPlatforms; i++)
        {
            spawnPosition.y += Random.Range(minY,maxY);
            spawnPosition.x = Random.Range(-levelWidth,levelWidth);
            platforms.Add(Instantiate(platformPrefab, spawnPosition, Quaternion.identity));
        }
        return spawnPosition.y;
    }
}
