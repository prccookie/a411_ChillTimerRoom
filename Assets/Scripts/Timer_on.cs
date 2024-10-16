using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Timer_on : MonoBehaviour, IPointerClickHandler, IPointerDownHandler, IDragHandler
{
    private string myname;
    private Slider slider;
    // Start is called before the first frame update
    void Start()
    {
        myname = this.gameObject.name;
    }

    // Update is called once per frame
    void Update()
    {
        if (myname == "Hand_Timer01")
        {
            this.transform.rotation = Quaternion.Euler(0, 0, GameManager.Instance.timer01 * -6);
        }
    }
    public void OnPointerClick(PointerEventData pointerData)
    {
        if (myname == "Button_Timer01")
        {
            if (!GameManager.Instance.timer01_on && GameManager.Instance.timer01r > 0)
                GameManager.Instance.timer01_on = true;
            else if (GameManager.Instance.timer01_on)
                GameManager.Instance.timer01_on = false;
        }
        if (myname == "Slider_Timer01")
        {
            if (!GameManager.Instance.timer01_on)
            { 
                GameManager.Instance.timer01 = GameManager.Instance.slider_timer01.value;
                GameManager.Instance.timer01r = GameManager.Instance.timer01 * 60;
            }
        }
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
    public void OnPointerDown(PointerEventData eventData)
    {
        if (myname == "Slider_Timer01")
        {
            if (!GameManager.Instance.timer01_on)
            {
                GameManager.Instance.timer01 = GameManager.Instance.slider_timer01.value;
                GameManager.Instance.timer01r = GameManager.Instance.timer01 * 60;
            }
        }
    }
    public void OnDrag(PointerEventData eventData)
    {
        if (myname == "Slider_Timer01")
        {
            if (!GameManager.Instance.timer01_on)
            {
                GameManager.Instance.timer01 = GameManager.Instance.slider_timer01.value;
                GameManager.Instance.timer01r = GameManager.Instance.timer01 * 60;
            }
        }
    }
}
