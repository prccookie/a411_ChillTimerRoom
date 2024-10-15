using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ChangeRoom : MonoBehaviour, IPointerClickHandler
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
        GameManager.Instance.mainpage.SetActive(false);
        GameManager.Instance.calepage.SetActive(false);
        GameManager.Instance.helppage.SetActive(false);
        if (myname == "GotoMain")
        {
            GameManager.Instance.mainpage.SetActive(true);
        }
        if (myname == "GotoCalender")
        {
            GameManager.Instance.calepage.SetActive(true);
        }
        if (myname == "GotoHelp")
        {
            GameManager.Instance.helppage.SetActive(true);
        }
        GameManager.Instance.memosave();
    }
}
