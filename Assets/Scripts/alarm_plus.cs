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
        if (!GameManager.Instance.alarm01_on)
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
        if (!GameManager.Instance.alarm01_on)
        {
            GameManager.Instance.alarm01 = (GameManager.Instance.alarm01 + myplus + 1440)%1440;

            GameManager.Instance.slider_alarm01.value = GameManager.Instance.alarm01;
            GameManager.Instance.alarmsave();
        }
    }
}
