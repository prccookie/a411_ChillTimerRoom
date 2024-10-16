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
    // Start is called before the first frame update
    void Start()
    {
        myname = this.gameObject.name;

        myplus = int.Parse(myname);
    }

    // Update is called once per frame
    void Update()
    {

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
