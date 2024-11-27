using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Stamp_on : MonoBehaviour
{
    private string myname;
    private int myid;
    private Image myimage;
    private Sprite mysprite;
    private Sprite notsprite;
    // Start is called before the first frame update
    void Start()
    {
        myname = this.gameObject.name;
        myid = int.Parse(myname.Substring(7,1));
        myname = myname.Substring(0, 5);
        myimage = GetComponent<Image>();
        mysprite = myimage.sprite;
        notsprite = GameManager.Instance.notyet;
        if (myname == "badge")
            myimage.sprite = null;
        else
            myimage.color = Color.clear;
    }

    // Update is called once per frame
    void Update()
    {
        if (myname == "badge")
        {
            if (GameManager.Instance.score / 10 > myid)
            {
                myimage.sprite = mysprite;
            }
            else
            {
                myimage.sprite = notsprite;
            }
        }
        else
        {
            if (GameManager.Instance.score > 89)
            {
                myimage.color = Color.white;
            }
            else if (GameManager.Instance.score % 10 > myid)
            {
                myimage.color = Color.white;
            }
            else
            {
                myimage.color = Color.clear;
            }
        }
    }
}
