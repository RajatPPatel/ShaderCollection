using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ball : MonoBehaviour
{
    public Rigidbody rigidbody;
    public Transform minForward;
    public Transform maxForward;
    public float minSpeed = 10f;
    public float maxSpeed = 20f;

    private Vector3 initialPosition;

    void Start()
    {
        initialPosition = transform.position;
        rigidbody.isKinematic = true;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ThrowBall();
        }
    }

    //Randomly through a ball between 2 directions. Directions are defined by 2 transform forwards.
    public void ThrowBall()
    {
        rigidbody.isKinematic = false;
        rigidbody.velocity = Vector3.zero;
        rigidbody.angularVelocity = Vector3.zero;
        transform.position = initialPosition;
        transform.rotation = Quaternion.identity;

        Vector3 direction = Vector3.zero;
        direction.x = Random.Range(minForward.forward.x, maxForward.forward.x);
        direction.y = Random.Range(minForward.forward.y, maxForward.forward.y);
        direction.z = Random.Range(minForward.forward.z, maxForward.forward.z);
        rigidbody.velocity = direction.normalized * Random.Range(minSpeed, maxSpeed);
    }
}
