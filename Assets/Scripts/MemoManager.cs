using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MemoManager : MonoBehaviour
{
    //[SerializeField]
    //private string[] memos = new string[8];
    [SerializeField]
    private TMP_InputField[] InputFields = new TMP_InputField[8];
    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < GameManager.Instance.memos.Length; i++) 
        {
            InputFields[i] = transform.GetChild(i).gameObject.GetComponent<TMP_InputField>();
            InputFields[i].text = GameManager.Instance.memos[i];
        }
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < GameManager.Instance.memos.Length; i++)
        { GameManager.Instance.memos[i] = InputFields[i].text; }
        //PlayerPrefs.SetString("text"+i, memos[i]);
    }
}
