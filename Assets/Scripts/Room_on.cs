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

    }
    public void OnPointerClick(PointerEventData pointerData)
    {
        Debug.Log(!room.activeSelf);
        room.SetActive(!room.activeSelf);
        button_on.SetActive(room.activeSelf);
        button_off.SetActive(!room.activeSelf);
    }
}
