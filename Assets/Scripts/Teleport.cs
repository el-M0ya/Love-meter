using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Teleport : MonoBehaviour
{
   
    public GameObject Buttom;
    System.Random random = new System.Random();
    public void Teleportation()
    { 
        int x = random.Next(-10 , 10);
        int y = random.Next(-3 , 3);
        if(x != Buttom.transform.position.x || y != Buttom.transform.position.y)
        Buttom.transform.position = new Vector3(x , y);
        else Teleportation();
    }
}
