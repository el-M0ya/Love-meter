using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NextPanel : MonoBehaviour
{
    public GameObject Panel1;
    public GameObject Panel2;
    public void Next()
    {
        Panel1.gameObject.SetActive(false);
        Panel2.gameObject.SetActive(true);
    }
}
