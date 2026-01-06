using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillMove : MonoBehaviour
{
    public Transform target;
    public float speed = 5f;


    private void Update()
    {
        if (target == null) return;

        transform.position = Vector3.MoveTowards(transform.position, target.position, speed * GameManager.Instance.gameSpeed* Time.deltaTime);
    }
}
