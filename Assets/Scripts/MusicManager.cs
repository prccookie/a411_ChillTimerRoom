using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MusicManager : SingletonMonoBehaviour<MusicManager>
{
    //private bool _bgm = true;//trueのとき音が出る

    private GameObject[] bgm = new GameObject[10];
    private AudioSource audioSource = null;

    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < bgm.Length; i++)
        {
            bgm[i] = transform.GetChild(i).gameObject;
        }
        
        audioSource  = bgm[GameManager.Instance.bgmNum].GetComponent<AudioSource>();
        audioSource.volume = GameManager.Instance.slider_bgmVol.value;
        if (GameManager.Instance.bgmPlay)
            audioSource.Play();
    }

    // Update is called once per frame
    void Update()
    {
        audioSource.volume = GameManager.Instance.slider_bgmVol.value;
        audioSource.loop = GameManager.Instance.bgmloop;
        GameManager.Instance.bgmisplaying = audioSource.isPlaying;
        GameManager.Instance.bgmTime = audioSource.time;
        GameManager.Instance.bgmLength = audioSource.clip.length;
    }
    public void MusicChange(int n)
    {
        audioSource.Stop();
        audioSource = bgm[n].GetComponent<AudioSource>();
        if (GameManager.Instance.bgmPlay)
            audioSource.Play();
    }
    public void MusicStop()
    {
        audioSource.Stop();
        GameManager.Instance.bgmPlay = false;
    }
    public void MusicPause()
    {
        audioSource.Pause();
        GameManager.Instance.bgmPlay = false;
    }
    public void MusicPlay()
    {
        audioSource.Play();
        GameManager.Instance.bgmPlay = true;
    }
}
