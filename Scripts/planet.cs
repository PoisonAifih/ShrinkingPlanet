using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class planet : MonoBehaviour
{
    


    public float speed = 5f;
    Vector3 temp;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine (Shrink());
    }

    // Update is called once per frame
    void Update()
    {

    }

    IEnumerator Shrink()
    {
        temp = transform.localScale;

        temp.x -= Time.deltaTime;
        temp.y -= Time.deltaTime;
        temp.z -= Time.deltaTime;

        transform.localScale = temp;
        yield return new WaitForSeconds(0.2f);
        StartCoroutine(Shrink());

    }


}
