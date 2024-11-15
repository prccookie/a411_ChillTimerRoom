using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ButtonOnOff : MonoBehaviour
{
    private string myname;
    private Image myimage;
    [SerializeField]
    private Sprite[] mysprite = new Sprite[2];
    private bool x;
    // Start is called before the first frame update
    void Start()
    {
        myname = this.gameObject.name;
        myimage = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        if (myname == "play")
        {
            x = GameManager.Instance.bgmPlay;
        }
        else if (myname == "loop")
        {
            x = GameManager.Instance.bgmloop;
        }
        else if (myname == "shuffle")
        {
            x = GameManager.Instance.bgmshuffle;
        }
        myimage.sprite = mysprite[System.Convert.ToInt32(x)];
    }
}
