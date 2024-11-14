using System.Collections;
using System.Collections.Generic;
using NUnit.Framework.Constraints;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class Timer_plus : MonoBehaviour, IPointerClickHandler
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
        if (!GameManager.Instance.timer01_on)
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
        if (!GameManager.Instance.timer01_on) 
        {
            GameManager.Instance.timer01r = Mathf.Clamp(GameManager.Instance.timer01r + myplus, 0, 3600);
            GameManager.Instance.timer01 = GameManager.Instance.timer01r / 60;
            GameManager.Instance.slider_timer01.value = GameManager.Instance.timer01;
        }
    }
}
