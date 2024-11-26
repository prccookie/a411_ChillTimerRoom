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
    private Image childimage0;
    private Image childimage1;
    // Start is called before the first frame update
    void Start()
    {
        myname = this.gameObject.name;

        myplus = int.Parse(myname);
        childimage0 = transform.GetChild(0).gameObject.GetComponent<Image>();
        childimage1 = transform.GetChild(1).gameObject.GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!GameManager.Instance.timer01_on)
        {
            childimage0.color = new Color(childimage0.color.r, childimage0.color.g, childimage0.color.b, 1.0f);
            childimage1.color = new Color(childimage1.color.r, childimage1.color.g, childimage1.color.b, 1.0f);
        }
        else
        {
            childimage0.color = new Color(childimage0.color.r, childimage0.color.g, childimage0.color.b, 0.7f);
            childimage1.color = new Color(childimage1.color.r, childimage1.color.g, childimage1.color.b, 0.7f);
        }
    }
    public void OnPointerClick(PointerEventData pointerData)
    {
        if (!GameManager.Instance.timer01_on) 
        {
            //GameManager.Instance.timer01r = Mathf.Clamp(GameManager.Instance.timer01r + myplus, 0, 3600);
            //double型にはClampがなかった
            GameManager.Instance.timer01r = GameManager.Instance.timer01r + myplus;
            if (GameManager.Instance.timer01r < 0) GameManager.Instance.timer01r = 0;
            if (GameManager.Instance.timer01r > 3600) GameManager.Instance.timer01r = 3600;
            GameManager.Instance.timer01 = (float)(GameManager.Instance.timer01r / 60);
            GameManager.Instance.slider_timer01.value = GameManager.Instance.timer01;
        }
    }
}
