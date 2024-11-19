using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Daylight_on : MonoBehaviour, IPointerClickHandler
{
    private Image myimage;
    [SerializeField]
    private Sprite[] sprite = new Sprite[2];
    // Start is called before the first frame update
    void Start()
    {
        myimage = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnPointerClick(PointerEventData pointerData)
    {
        GameManager.Instance.nightTime = !GameManager.Instance.nightTime;
        myimage.sprite = sprite[System.Convert.ToInt32(GameManager.Instance.nightTime)];
    }
}
