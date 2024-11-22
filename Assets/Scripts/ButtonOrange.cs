using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ButtonOrange : MonoBehaviour
{
    private string myname;
    private string parentname;
    private bool myswitch;
    private Image myimage;
    // Start is called before the first frame update
    void Awake()
    {
        myname = this.gameObject.name;
        parentname = transform.parent.gameObject.name;

        myimage = this.GetComponent<Image>();

        if (parentname.Substring(0, 6) == "dial (")
            parentname = transform.parent.transform.parent.transform.parent.gameObject.name;
        if (parentname == "Timer01") return;
        else if (parentname == "Alarm01") return;
        else Destroy(this);
    }

    // Update is called once per frame
    void Update()
    {
        if (parentname == "Timer01") myswitch = GameManager.Instance.timer01_on;
        else if (parentname == "Alarm01") myswitch = GameManager.Instance.alarm01_on;
        else Destroy(this);

        if (myname == "BG_Dial") myswitch = !myswitch;

        if (myname == "BG_Button")
        {
            if (myswitch)
            {
                myimage.sprite = GameManager.Instance.button_o;
            }
            else myimage.sprite = GameManager.Instance.button_t;
        }
        else
        {
            if (myswitch) {
                myimage.color = new Color32(255, 255, 255, 255);
            }
            else
            {
                myimage.color = new Color32(51, 51, 51, 255);
            }
        }
    }
}
