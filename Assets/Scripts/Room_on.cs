using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Room_on : MonoBehaviour, IPointerClickHandler
{
    private string myname;
    [SerializeField]
    private GameObject room;
    [SerializeField]
    private GameObject button_on;
    [SerializeField]
    private GameObject button_off;
    // Start is called before the first frame update
    void Start()
    {
        myname = this.gameObject.name;

        button_off.SetActive(true);
        room.SetActive(false);
        button_on.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if(myname == "GotoAlarm")
        {
            if (GameManager.Instance.alarm01_on)
            {
                room.SetActive(true);
                button_on.SetActive(true);
                button_off.SetActive(false);
            }
        }
        if (myname == "GotoTimer")
        {
            if (GameManager.Instance.timer01_on)
            {
                room.SetActive(true);
                button_on.SetActive(true);
                button_off.SetActive(false);
            }
        }
    }
    public void OnPointerClick(PointerEventData pointerData)
    {
        room.SetActive(!room.activeSelf);
        button_on.SetActive(room.activeSelf);
        button_off.SetActive(!room.activeSelf);
    }
}
