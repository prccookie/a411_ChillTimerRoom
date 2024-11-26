using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Timer_on : MonoBehaviour, IPointerClickHandler, IPointerDownHandler, IDragHandler
{
    private string myname;
    private Slider slider;
    private Image myimage;
    // Start is called before the first frame update
    void Start()
    {
        myname = this.gameObject.name;
        if (myname == "Clock_Timer01")
        {
            myimage = GetComponent<Image>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (myname == "Hand_Timer01")
        {
            this.transform.rotation = Quaternion.Euler(0, 0, GameManager.Instance.timer01 * -6);
        }
        if (myname == "Clock_Timer01")
        {
            myimage.fillAmount =GameManager.Instance.timer01 / 60;
        }
        if (myname == "HandS_Clock01")
        {
            this.transform.rotation = Quaternion.Euler(0, 0, ((GameManager.Instance.dt.Hour)%12 * -30 - GameManager.Instance.dt.Minute * 0.5f));
        }
        if (myname == "HandL_Clock01")
        {
            this.transform.rotation = Quaternion.Euler(0, 0, GameManager.Instance.dt.Minute * -6);
        }
        if (myname == "HandS_Alarm01")
        {
            this.transform.rotation = Quaternion.Euler(0, 0, (GameManager.Instance.alarm01 * -0.5f));
        }
        if (myname == "HandL_Alarm01")
        {
            this.transform.rotation = Quaternion.Euler(0, 0, (GameManager.Instance.alarm01 % 60) * -6);
        }
    }
    public void OnPointerClick(PointerEventData pointerData)
    {
        if (myname == "Button_Timer01")
        {
            if (!GameManager.Instance.timer01_on && GameManager.Instance.timer01r > 0)
            {
                GameManager.Instance.timer01_on = true;
                GameManager.Instance.timer01dt = System.DateTime.Now;
            }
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
        if (myname == "Button_Alarm01")
        {
            GameManager.Instance.alarm01_on = !GameManager.Instance.alarm01_on;
        }
        if (myname == "Slider_Alarm01")
        {
            if (!GameManager.Instance.alarm01_on)
            {
                GameManager.Instance.alarm01 = (int)GameManager.Instance.slider_alarm01.value;
            }
        }
        GameManager.Instance.alarmsave();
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
        if (myname == "Slider_Alarm01")
        {
            if (!GameManager.Instance.alarm01_on)
            {
                GameManager.Instance.alarm01 = (int)GameManager.Instance.slider_alarm01.value;
            }
        }
        GameManager.Instance.alarmsave();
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
        if (myname == "Slider_Alarm01")
        {
            if (!GameManager.Instance.alarm01_on)
            {
                GameManager.Instance.alarm01 = (int)GameManager.Instance.slider_alarm01.value;
            }
        }
        GameManager.Instance.alarmsave();
    }
}
