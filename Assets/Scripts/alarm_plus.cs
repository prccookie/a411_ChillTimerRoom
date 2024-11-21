using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class alarm_plus : MonoBehaviour, IPointerClickHandler
{
    private string myname;
    private int myplus;
    private Image myimage;
    // Start is called before the first frame update
    void Start()
    {
        myname = this.gameObject.name;

        myplus = int.Parse(myname);
        myimage = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!GameManager.Instance.alarm01_on)
        {
            myimage.color = new Color(myimage.color.r, myimage.color.g, myimage.color.b, 1.0f);
        }
        else
        {
            myimage.color = new Color(myimage.color.r, myimage.color.g, myimage.color.b, 0.7f);
        }
    }
    public void OnPointerClick(PointerEventData pointerData)
    {
        if (!GameManager.Instance.alarm01_on)
        {
            if (myname == "+600" && GameManager.Instance.alarm01 >= 1200) 
            { GameManager.Instance.alarm01 -= 1200; }
            else if (myname == "-600" && GameManager.Instance.alarm01 < 600)
            { GameManager.Instance.alarm01 += 1200; }
            else GameManager.Instance.alarm01 = (GameManager.Instance.alarm01 + myplus + 1440)%1440;

            GameManager.Instance.slider_alarm01.value = GameManager.Instance.alarm01;
        }
    }
}
