using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class Pumping : MonoBehaviour
{
    public Sprite Empty;
    public Sprite Medium;
    public Sprite Full;
    Stopwatch stopwatch = new Stopwatch();
    int Count = 0;
    
    public void Start()
    {
        stopwatch.Start();
    }
    public void Update()
    {
        if(stopwatch.ElapsedMilliseconds % 100 == 0)
        {
          Count += 1;
          UnityEngine.Debug.Log(Count);
        } 
  


        if(Count == 0) gameObject.GetComponent<SpriteRenderer>().sprite = Empty;
        if(Count == 1) gameObject.GetComponent<SpriteRenderer>().sprite = Medium;
        if(Count == 2) gameObject.GetComponent<SpriteRenderer>().sprite = Full;
        if(Count > 2) Count = 0;
    }
}
