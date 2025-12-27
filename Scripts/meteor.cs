using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class meteor : MonoBehaviour
{

    public GameObject meteorprefab;
    public Transform meteor_spawner;
    public float distance;
    public GameObject mitior;

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(SpawnMeteor());
    }

    IEnumerator SpawnMeteor()
    {
        Vector3 pos = Random.onUnitSphere * distance;
        GameObject mitior =  Instantiate(meteorprefab, pos, Quaternion.identity);
        mitior.transform.parent = meteor_spawner;

        yield return new WaitForSeconds(2f);
        
        StartCoroutine(SpawnMeteor());
    }

 

}
