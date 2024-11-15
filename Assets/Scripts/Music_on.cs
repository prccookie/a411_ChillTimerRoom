using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Music_on : MonoBehaviour, IPointerClickHandler
{
    private string myname;
    // Start is called before the first frame update
    void Start()
    {
        myname = this.gameObject.name;
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void OnPointerClick(PointerEventData pointerData)
    {
        if (myname == "play")
        {
            if (GameManager.Instance.bgmPlay)
            {
                MusicManager.Instance.MusicPause();
            }
            else
            {
                MusicManager.Instance.MusicPlay();
            }
        }
        else if (myname == "back" || myname == "next")
        {
            if (myname == "back")
                GameManager.Instance.bgmNum--;
            else if (myname == "next")
                GameManager.Instance.bgmNum++;
            if (GameManager.Instance.bgmNum > 9)
            {
                GameManager.Instance.bgmNum = 0;
            }
            if (GameManager.Instance.bgmNum < 0)
            {
                GameManager.Instance.bgmNum = 9;
            }

            MusicManager.Instance.MusicChange(GameManager.Instance.bgmNum);
        }
        else if (myname == "loop")
        {
            GameManager.Instance.bgmloop = !GameManager.Instance.bgmloop;
        }
        else if (myname == "shuffle")
        {
            GameManager.Instance.bgmshuffle = !GameManager.Instance.bgmshuffle;
        }
        PlayerPrefs.SetInt("BGMnum", GameManager.Instance.bgmNum);
        PlayerPrefs.SetFloat("BGMvol", GameManager.Instance.slider_bgmVol.value);
        PlayerPrefs.SetInt("BGMset", System.Convert.ToInt32(GameManager.Instance.bgmloop)+ System.Convert.ToInt32(GameManager.Instance.bgmshuffle) * 2);
    }
}
