using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ButtonOrange : MonoBehaviour
{
    private string myname;
    private string parentname;
    private bool myid;
    private Image myimage;
    private Sprite mysprite;
    private Sprite notsprite;
    // Start is called before the first frame update
    void Start()
    {
        myname = this.gameObject.name;
        parentname = transform.parent.gameObject.name;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
