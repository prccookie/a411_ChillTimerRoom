using System.Collections;
using System.Collections.Generic;
using System.Data.SqlTypes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : SingletonMonoBehaviour<GameManager>
{
    [System.NonSerialized]
    public float timer01;//スライダーと対応するタイマー、分単位
    public double timer01r;//内部データのタイマー、秒単位
    public System.DateTime timer01dt;//実時間参照のタイマー
    private System.DateTime timer01f;//実時間参照のタイマー1フレーム後
    private System.TimeSpan timer01delta;//timer01f - timer01dt
    private int timer01m;//表示用タイマー、timer01rの分部分
    private int timer01s;//表示用タイマー、timer01rの秒部分
    [System.NonSerialized]
    public int alarm01;//ボタンと対応するアラーム、分単位
    private int alarm01h;//alarm01の時部分
    private int alarm01m;//alarm01の分部分
    [SerializeField]
    private TextMeshProUGUI TXTimer01;
    public Slider slider_timer01;
    public bool timer01_on;
    public Slider slider_alarm01;
    public bool alarm01_on;
    [SerializeField]
    private TextMeshProUGUI TXAlarm01;
    [SerializeField]
    private GameObject AlarmObject;
    [SerializeField]
    private GameObject TimerObject;
    [SerializeField]
    private TextMeshProUGUI TXClock01;
    [SerializeField]
    private Image IMClock01;
    public int score;

    public bool nightTime;//背景用bool変数、trueだと夜にする
    public int sex;//性別 0:タイトル画面、1:boy、2:girl
    public int action;//作業
    private Color colorstr;
    private float lastupdate;//Time.time、前回から10秒未満のときはスタンプ追加されない

    [System.NonSerialized]
    public int bgmNum;//BGM番号
    public float bgmTime;//BGM経過時間
    public float bgmLength;//BGM収録時間
    public Slider slider_bgmVol;//BGM音量
    public Slider slider_bgmTime;//BGM時間
    [System.NonSerialized]
    public bool bgmPlay = true;//BGM再生中
    public bool bgmisplaying;
    public float bgmstop = 0.0f;
    public bool bgmloop;//BGMループ再生
    public bool bgmshuffle;//BGMランダム再生
    [SerializeField]
    private TextMeshProUGUI TXbgmNum;
    [SerializeField]
    private TextMeshProUGUI TXbgmTime;
    [SerializeField]
    private TextMeshProUGUI TXbgmLength;

    public string[] memos = new string[8];//予定表入力内容

    public GameObject mainpage;//メイン画面
    public GameObject calepage;//予定表画面
    public GameObject helppage;//遊び方画面

    public System.DateTime dt;
    public Sprite notyet;

    public Sprite button_t;
    public Sprite button_b;
    public Sprite button_o;
    public Sprite button_o2;
    public float Ads_Timer;//動画広告用タイマー、600(10分)で広告再生

    // Start is called before the first frame update
    void Awake()
    {
        Application.targetFrameRate = 30; // 30fpsに設定
        
        score = PlayerPrefs.GetInt("SCORE", 0);
        bgmNum = PlayerPrefs.GetInt("BGMnum", 0);
        slider_bgmVol.value = PlayerPrefs.GetFloat("BGMvol", 0.6f);
        bgmloop = System.Convert.ToBoolean(PlayerPrefs.GetInt("BGMset", 0) % 2);
        bgmshuffle = System.Convert.ToBoolean(PlayerPrefs.GetInt("BGMset", 0) / 2);
        alarm01 = PlayerPrefs.GetInt("Alarm", 0);
        slider_alarm01.value = alarm01;
        timer01r = (double)PlayerPrefs.GetFloat("Timer", 0.0f);
        timer01 = (float)timer01r / 60;
        slider_timer01.value = timer01;

        lastupdate = Time.time;

        for (int i = 0; i < memos.Length; i++)
        {
            memos[i] = PlayerPrefs.GetString("text" + i, /*"No" + i*/"");
        }
    }

    // Update is called once per frame
    void Update()
    {
        dt = System.DateTime.Now;
        Ads_Timer += Time.deltaTime;
        //TXTimer01.text = string.Format("{0:00.00}", timer01);
        timer01m = (int)(timer01r / 60);
        timer01s = (int)(timer01r % 60);
        alarm01h = (alarm01 / 60);
        alarm01m = (alarm01 % 60);
        //timer01m = (int)(timer01);
        //timer01s = (int)((timer01 - timer01m) * 60);
        TXTimer01.text = string.Format("{0:00}:{1:00}", timer01m, timer01s);
        TXAlarm01.text = string.Format("{0:00}:{1:00}", alarm01h, alarm01m);
        TXClock01.text = string.Format("{0:00}:{1:00}", dt.Hour, dt.Minute);

        //昼夜で色を変える
        //colorstr = new Color(1, 1, 1) * System.Convert.ToInt32(GameManager.Instance.nightTime);
        //colorstr.a = 1;
        byte clr = (byte)(204 * System.Convert.ToInt32(GameManager.Instance.nightTime) + 51);
        colorstr = new Color32(clr, clr, clr, 255);
        //TXTimer01.color = colorstr; 
        //TXAlarm01.color = colorstr;
        TXClock01.color = colorstr;
        IMClock01.color = colorstr;

        //タイマーセット
        if (timer01_on )
        {
            //timer01 -= Time.deltaTime / 60;
            timer01f = System.DateTime.Now;
            timer01delta = timer01f - timer01dt;
            timer01r -= timer01delta.TotalSeconds;
            //timer01r -= Time.deltaTime;
            timer01dt = timer01f;
            timer01 = (float)timer01r / 60;
            slider_timer01.value = timer01;
            if (timer01r <= 0) 
            {
                timer01r = 0;
                TimerObject.SetActive(true);
                timer01_on = false;
                scoreup();
            }
        }
        slider_timer01.interactable = !timer01_on;

        //音楽プレイヤー
        TXbgmNum.text = string.Format(".{0:0}", bgmNum);
        TXbgmTime.text = string.Format("{0:00}:{1:00}", ((int)bgmTime) / 60, ((int)bgmTime) % 60);
        TXbgmLength.text = string.Format("{0:00}:{1:00}", ((int)bgmLength) / 60, ((int)bgmLength) % 60);
        slider_bgmTime.value = bgmTime;
        slider_bgmTime.maxValue = bgmLength;
        //次の曲またはシャッフル再生
        if (!bgmloop) 
        {
            if (!bgmisplaying && bgmPlay)
            {
                bgmstop += Time.deltaTime;
            }
            else
            {
                bgmstop = 0.0f;
            }

            if ((bgmstop > 0.1f) && bgmPlay)
            {
                int x;
                if (bgmshuffle) { x = Random.Range(1, 10); }
                else { x = 1; }
                bgmNum = (bgmNum + x) % 10;
                MusicManager.Instance.MusicChange(bgmNum);
                PlayerPrefs.SetInt("BGMnum", bgmNum);
            }
        }

        //アラームセット
        if (alarm01_on) 
        {
            if ((dt.Hour == alarm01h) && (dt.Minute == alarm01m))
            {
                AlarmObject.SetActive(true);
                alarm01_on = false;
                scoreup();
            }
        }
        slider_alarm01.interactable = !alarm01_on;
    }
    //予定表の内容を記録
    public void memosave()
    {
        for (int i = 0; i < memos.Length; i++)
        {
            PlayerPrefs.SetString("text"+i, memos[i]);
        }
        PlayerPrefs.SetInt("BGMnum", bgmNum);
        PlayerPrefs.SetFloat("BGMvol", slider_bgmVol.value);
    }
    public void scoreup()
    {
        if ((Time.time - lastupdate) > 10.0f)
        {
            score++;
            score = Mathf.Clamp(score, 0, 99);
            PlayerPrefs.SetInt("SCORE", score);
            lastupdate = Time.time;
        }
    }
    public void alarmsave()
    {
        PlayerPrefs.SetInt("Alarm", alarm01);
        PlayerPrefs.SetFloat("Timer", (float)timer01r);
    }
}
