using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class BoyGirl : MonoBehaviour, IPointerClickHandler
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
        if (myname == "boy")
        {
            GameManager.Instance.sex = 1;
        }
        if (myname == "girl")
        {
            GameManager.Instance.sex = 2;
        }
        if (myname == "GotoTitle")
        {
            GameManager.Instance.sex = 0;
        }
    }
}
