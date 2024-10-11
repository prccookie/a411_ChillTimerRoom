using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BackGround : MonoBehaviour
{
    private Image myimage;
    [SerializeField]
    public Sprite bg01;
    [SerializeField]
    public Sprite bg02;
    // Start is called before the first frame update
    void Start()
    {
        myimage = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.Instance.nightTime) 
        {
            myimage.sprite = bg02;
        }
        else
        {
            myimage.sprite = bg01;
        }
    }
}
