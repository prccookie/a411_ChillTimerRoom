using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CanvasKeep : MonoBehaviour
{
    private RectTransform myRect;

    public float a01;
    public float a02;
    public float a03;
    public float a04;
    public float a05;
    public float a06;
    public float a07;
    public float a08;

    // Start is called before the first frame update
    void Start()
    {
        myRect = GetComponent<RectTransform>();
    }

    // Update is called once per frame
    void Update()
    {
        a01 = myRect.anchoredPosition.x;
        a02 = myRect.anchoredPosition.y;
        a03 = Screen.width;
        a04 = Screen.height;
        a05 = a03/a04;
    }
}
