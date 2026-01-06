using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorMove : MonoBehaviour
{
    public float speed = 5f;

     void Update()
    {
        transform.position += Vector3.left * speed * GameManager.Instance.gameSpeed*Time.deltaTime;   
    }
}
