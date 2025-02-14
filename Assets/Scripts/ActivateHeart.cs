using System.Collections;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ActivateHeart : MonoBehaviour
{
    bool Is_Move = false;
    public float start;
    public float restart;
    public List<GameObject> Hearts = new List<GameObject>();
    public Sprite Empty_Heart;
    public Sprite Full_Heart;
    public TextMeshProUGUI texto;
   public void ActiveHearts(int heartindex)
   {
        
        for (int i = 0; i < Hearts.Count; i++)
        {
            if( i <= heartindex) Hearts[i].GetComponent<Image>().sprite = Full_Heart;
            else Hearts[i].GetComponent<Image>().sprite = Empty_Heart;
        }
   }
   public void HeartClick()
   {
        texto.text = "Mira cuanto te quiero yo";
        
        foreach (GameObject heart in Hearts)
        {
            heart.SetActive(true);
            heart.GetComponent<Image>().sprite = Full_Heart;
            EventTrigger ET = heart.GetComponent<EventTrigger>();
            if(ET != null) Destroy(ET);
            else Debug.LogError("No se encontro ningun Componente a  Remover");
            
        }
        Is_Move = true;

   }
   public void Update()
   {
        if(Is_Move)
        {
            foreach (GameObject heart in Hearts)
            {
                heart.transform.position = Vector2.MoveTowards(heart.transform.position , new Vector2(heart.transform.position.x - 12 , heart.transform.position.y) , Time.deltaTime*4);
                if(heart.transform.position.x <= restart) heart.transform.position =   new Vector3(start , heart.transform.position.y);  
            }
        }
   }
}
