using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{

    public GameObject Planet;

    public float speed = 4;
    float gravity = 100;


    private UI_gm ui;
    private Rigidbody rb;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        ui = FindObjectOfType<UI_gm>();
    }
    // Update is called once per frame
    void Update()
    {

        
        float x = Input.GetAxis("Horizontal") * Time.deltaTime * speed;
        transform.Translate(x, 0, 100f * Time.deltaTime);



        Vector3 gravDirection = (transform.position - Planet.transform.position).normalized;
 
        Quaternion toRotation = Quaternion.FromToRotation(transform.up, gravDirection) * transform.rotation;
        transform.rotation = toRotation;

        rb.velocity = Vector3.zero;
        rb.AddForce(gravDirection * gravity);

    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.tag == "crater")
        {
            ui.LoseUI_show();
        }
    }


    
}