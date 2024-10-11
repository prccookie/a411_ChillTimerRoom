using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Daylight_on : MonoBehaviour, IPointerClickHandler
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnPointerClick(PointerEventData pointerData)
    {
        if (GameManager.Instance.nightTime)
        {
            GameManager.Instance.nightTime = false;
        }
        else
        {
            GameManager.Instance.nightTime = true;
        }
    }
}
