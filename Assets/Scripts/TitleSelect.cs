using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TitleSelect : MonoBehaviour
{
    private GameObject[] selected = new GameObject[2];
    // Start is called before the first frame update
    void Start()
    {
        selected[0] = transform.GetChild(0).gameObject;
        selected[1] = transform.GetChild(1).gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.Instance.sex == 1 || GameManager.Instance.sex == 2)
        {
            selected[1].SetActive(true);
            selected[0].SetActive(false);
        }
        else
        {
            selected[0].SetActive(true);
            selected[1].SetActive(false);
        }
    }
}
