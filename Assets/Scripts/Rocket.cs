using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rocket : MonoBehaviour
{
    [SerializeField] float boostPower = 1000f; 
    [SerializeField] float rotationSpeed = 300f;
    Rigidbody rb;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Thrust()
    {
        if(Input.GetKey(KeyCode.Space))
        {
            rb.AddRelativeForce(Vector3.up * boostPower * Time.deltaTime);
        }
    }
    void Rotate()
    {
        float deltaZ = -Input.GetAxis("Horizontal") * rotationSpeed * Time.deltaTime;
        if (deltaZ != 0)
        {
            rb.freezeRotation = true;
            transform.Rotate(new Vector3(0, 0, deltaZ));
            rb.freezeRotation = false;
        }
    }
    void Update()
    {
        Thrust();
        Rotate();
    }
}
