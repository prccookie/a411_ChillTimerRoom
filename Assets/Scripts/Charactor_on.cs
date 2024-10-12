using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Charactor_on : MonoBehaviour
{
    private Image myimage;
    [SerializeField]
    private Sprite[] boysprite = new Sprite[6];
    [SerializeField]
    private Sprite[] girlsprite = new Sprite[6];
    private Sprite[][] mysprites = new Sprite[2][];
    // Start is called before the first frame update
    void Start()
    {
        myimage = GetComponent<Image>();
        mysprites[0] = boysprite;
        mysprites[1] = girlsprite;
    }

    // Update is called once per frame
    void Update()
    {
        myimage.sprite = mysprites[GameManager.Instance.sex -1][GameManager.Instance.action];
    }
}
