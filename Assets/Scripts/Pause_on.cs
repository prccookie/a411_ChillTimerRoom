using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Pause_on : MonoBehaviour, IPointerClickHandler
{
    private string myname;
    // Start is called before the first frame update
    void Start()
    {
        myname = this.gameObject.name;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnPointerClick(PointerEventData pointerData)
    {
        /*
        if (GameManager.Instance.GamePlay == 1)
        {
            if (myname == "pause")
            {
                GameManager.Instance.pause();
            }
        }
        if (GameManager.Instance.GamePlay == 2)
        {
            if (myname == "pause_off")
            {
                GameManager.Instance.pause_off();
            }
            if (myname == "ReturnTitle")
            {
                GameManager.Instance.returntitle();
            }
            if (myname == "Replay")
            {
                GameManager.Instance.replay();
            }
        }
        if (GameManager.Instance.GamePlay == 3)
        {
            if (myname == "ReturnTitle")
            {
                GameManager.Instance.returntitle();
            }
            if (myname == "Replay")
            {
                GameManager.Instance.replay();
            }
        }
        */
    }
}
