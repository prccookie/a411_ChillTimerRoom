using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class TimerObject : MonoBehaviour, IPointerClickHandler
{
    [SerializeField]
    private GameObject room;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(!room.activeSelf)
        {
            this.gameObject.SetActive(false);
        }
    }
    public void OnPointerClick(PointerEventData pointerData)
    {
        this.gameObject.SetActive(false);
    }
}
