using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MusicManager : SingletonMonoBehaviour<MusicManager>
{
    private bool _bgm = true;//trueのとき音が出る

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
        if (_bgm)
            audioSource.Play();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void MusicChange(int n)
    {
        audioSource.Stop();
        audioSource = bgm[n].GetComponent<AudioSource>();
        if (_bgm)
            audioSource.Play();
    }
    public void MusicStop()
    {
        audioSource.Stop();
    }
}
