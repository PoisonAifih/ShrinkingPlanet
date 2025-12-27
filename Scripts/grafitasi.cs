using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class grafitasi : MonoBehaviour
{
    public GameObject target;
    public GameObject mitior;
    public GameObject crater;

    public float speed = 100f;

    // Update is called once per frame
    void Update()
    {
        transform.LookAt(target.transform.position);
        transform.Translate(0, 0, speed * Time.deltaTime);
    }

    void OnCollisionEnter(Collision collider)
    {
        if (collider.gameObject.tag == "planet")
        {
            Destroy(gameObject);
            GameObject krater = Instantiate(crater, transform.position, mitior.transform.rotation);
            StartCoroutine(wait(krater));
        }
    }

 
    IEnumerator wait(GameObject krater)
    {
        int wait_time = Random.Range(3, 7);
        yield return new WaitForSeconds(wait_time);
        Destroy(krater);
    }

}
