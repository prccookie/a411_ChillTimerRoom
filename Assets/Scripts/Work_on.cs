using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Work_on : MonoBehaviour, IPointerClickHandler
{
    private string myname;
    private int myid;
    private Image myimage;
    private Image childimage;
    // Start is called before the first frame update
    void Start()
    {
        myname = this.gameObject.name;
        myid = int.Parse(myname.Substring(7, 1)) + 1;
        myimage = GetComponent<Image>();
        childimage = transform.GetChild(0).gameObject.GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        if (myid == GameManager.Instance.action)
        {
            myimage.color = new Color(1, 1, 1, 0);
            childimage.color = new Color(1, 1, 1, 1);
        }
        else 
        {
            myimage.color = new Color(1, 1, 1, 1);
            childimage.color = new Color(1, 1, 1, 0);
        }
    }
    public void OnPointerClick(PointerEventData pointerData)
    {
        if (myid == GameManager.Instance.action)
        {
            GameManager.Instance.action = 0;
        }
        else
        {
            GameManager.Instance.action = myid;
        }
    }
}
