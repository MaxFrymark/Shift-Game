using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    [SerializeField] private Obstacle[] obstaclePrefabs;
    [SerializeField] private GameObject playerExplosionPrefab;
    
    private List<Obstacle> obstacles = new List<Obstacle>();

    public Obstacle GetObstacle(string tag)
    {
        Obstacle ob = null;
        Debug.Log("Tag: " + tag);
        foreach (var obstacle in obstacles)
        {
            if (obstacle.CompareTag(tag) && !obstacle.gameObject.activeSelf)
            {
                ob = obstacle;
                break;
            }
        }

        if (ob == null)
        {
            ob = SpawnNewObstacle(tag);
        }

        return ob;
    }
    
    public Obstacle SpawnNewObstacle(string tag)
    {
        Obstacle prefab = null;
        foreach (Obstacle obPrefab in obstaclePrefabs)
        {
            if (obPrefab.CompareTag(tag))
            {
                prefab = obPrefab;
                break;
            }
        }

        if (prefab == null)
        {
            Debug.LogError("Invalid Obstacle Tag: " + tag);
            return null;
        }

        Obstacle ob = Instantiate(prefab);
        ob.gameObject.SetActive(false);
        obstacles.Add(ob);
        return ob;
    }

    public void SpawnPlayerExplosion(Vector3 position)
    {
        GameObject explosion = Instantiate(playerExplosionPrefab, position, Quaternion.identity);
        Destroy(explosion, 2f);
    }
}
