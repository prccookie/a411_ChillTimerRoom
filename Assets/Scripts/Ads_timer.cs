using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Ads_timer : MonoBehaviour
{
    private TextMeshProUGUI TXadsTimer;
    // Start is called before the first frame update
    void Start()
    {
        TXadsTimer = GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        //TXadsTimer.text = string.Format("{0:000.0}"+","+"{1}", GameManager.Instance.Ads_Timer, GameManager.Instance.Ads_Flag);
    }
}
