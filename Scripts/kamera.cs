using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class kamera : MonoBehaviour
{
    public Transform target;

    public Vector3 offset;

    private void LateUpdate()
    {
        transform.position = target.TransformDirection(offset);

        transform.rotation = Quaternion.LookRotation((target.position - transform.position), target.forward);


    }
}
