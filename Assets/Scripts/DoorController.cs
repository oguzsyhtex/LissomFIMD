using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorController : MonoBehaviour
{
   public bool IsVertical()
    {
        float x = transform.eulerAngles.x % 180;
        return Mathf.Abs(x) < 45f || Mathf.Abs(x) > 135f;
    }
}
