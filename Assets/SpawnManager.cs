using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField]private int count = 10;
    [SerializeField]private float radius = 10f;
    [SerializeField]private float distance = 10f;
    [SerializeField]private GameObject enemyPrefab;
    [SerializeField]private LayerMask groundMask;
    [SerializeField]private LayerMask enemyMask;
    private List<GameObject> spawnObject = new List<GameObject>();

    private void Update() 
    {
        if (spawnObject.Count < count)
        {

            transform.position = new Vector3(Random.Range(-20f,20f), 5f, Random.Range(-20f,20f));
            Ray ray = new Ray(transform.position, Vector3.down);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, distance, groundMask))
            {
                if (Physics.OverlapSphere(hit.point, radius, enemyMask).Length == 0)
                {
                    GameObject enemyToSpawn = Instantiate(enemyPrefab, hit.point, Quaternion.identity);
                    spawnObject.Add(enemyToSpawn);
                }
            }
            else
            {
                Debug.DrawLine(ray.origin, ray.origin + ray.direction * distance, Color.red);
            }
        }
    }
}
