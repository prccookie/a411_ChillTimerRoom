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
    private float lastupdate;//Time.time、5分以上経過しているとスタンプ追加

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
    /*
    public int life;
    public int score;
    public int Hscore;
    public int charge;
    //[System.NonSerialized]
    public int GamePlay = 0;//0:タイトル画面 1:プレイ中 2:ポーズ中 3:ゲームオーバー（リザルト画面）
    //public bool Pouse;//ポーズ中はon
    public bool HVshoot;//高速連射開始でon
    public bool HVshoot_off;//高速連射終了でon
    public int score_atHVS;//高速連射中の獲得点
    public int hit_atHVS;//高速連射中の撃破数

    public Sprite[] enemy_sprite = new Sprite[5];
    public Sprite HVbullet_sprite;
    public Sprite HVshootButtom_sprite;
    public Sprite HVshootPlayer_sprite;

    [SerializeField]
    private GameObject TextScore;
    [SerializeField]
    private GameObject TextLife;
    [SerializeField]
    private GameObject TextCharge;
    [SerializeField]
    private GameObject TextHiScore;
    [SerializeField]
    private GameObject TextScore_res;
    [SerializeField]
    private GameObject TextHiScore_res;
    private TextMeshProUGUI TXScore;
    private TextMeshProUGUI TXLife;
    private TextMeshProUGUI TXCharge;
    //    private TextMeshProUGUI TXResult;
    public Slider slider_charge;
    private TextMeshProUGUI TXHiScore;
    private TextMeshProUGUI TXScore_res;
    private TextMeshProUGUI TXHiScore_res;

    public GameObject TextScore2pos;//4:3用のTXScore位置
    private Vector2 PosScore;
    private Vector2 PosScore2;

    public GameObject canvus0;//GamePlay = 0 のときに 表示されるcanvus
    public GameObject canvus0_title;//GamePlay = 0 のときに 表示されるcanvus1
    public GameObject canvus0_howto;//GamePlay = 0 のときに 表示されるcanvus2
    public GameObject canvus0_reset;//GamePlay = 0 のときに 表示されるcanvus3
    public GameObject canvus1;//GamePlay = 1 のときに 表示されるcanvus
    public GameObject pause_board;
    public GameObject result_board;
    public GameObject gameover_logo;
    public GameObject enemy_kaboon;

    public float EnemyTimer = 0.0f;
    private bool replay_flag;
    private float ReplayTimer = 0.0f;
    public float GameoverTimer = 0.0f;

    //[System.NonSerialized]
    public bool dameged_flag;
    public bool gameover_flag;
    public bool del_enemys;

    [System.NonSerialized]
    public int pageNO;
    [System.NonSerialized]
    public float starttime;
    */
    //[System.NonSerialized]
    //public static int AdsCount = 0;//動画広告用カウント
    //[System.NonSerialized]
    //public bool Ads_Mobvie;//動画広告用boolカウント
    //[System.NonSerialized]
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
        /*
        TXScore = TextScore.GetComponent<TextMeshProUGUI>();
        TXLife = TextLife.GetComponent<TextMeshProUGUI>();
        TXCharge = TextCharge.GetComponent<TextMeshProUGUI>();
        PosScore = TextScore.transform.position;
        PosScore2 = TextScore2pos.transform.position;
        TXHiScore = TextHiScore.GetComponent<TextMeshProUGUI>();
        TXScore_res = TextScore_res.GetComponent<TextMeshProUGUI>();
        TXHiScore_res = TextHiScore_res.GetComponent<TextMeshProUGUI>();

        canvus1.SetActive(false);
        */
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
        colorstr = new Color(1, 1, 1) * System.Convert.ToInt32(GameManager.Instance.nightTime);
        colorstr.a = 1;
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
        //if (!timer01_on)
        //timer01 = slider_timer01.value;
        /*
        TXScore.text = string.Format("Score:{0:000000}", score);
        TXLife.text = string.Format("LIFE:{0}", life);
        TXCharge.text = string.Format("charges:{0}", charge/10);
        //TXScore.text = Mathf.Clamp(mode1 - score, 0, 100) + "";
        //TXTime2.text = string.Format("<color=#E6E6E600>0</color><size=7>{0}</size>", time002[1]);
        //TXResult.text = string.Format("{0}<color=#ECC37B00>{1}</color>", str1, str2);
        TXHiScore.text = string.Format("{0:000000}", Hscore);
        TXScore_res.text = string.Format("      Score     :{0:000000}", score);
        TXHiScore_res.text = string.Format("HighScore:{0:000000}", Hscore);

        slider_charge.value = charge;

        if(1.0f * Screen.width/Screen.height > 1.5f)
        {
            TextScore.transform.position = PosScore;
        }
        else
        {
            TextScore.transform.position = PosScore2;
        }

        if (score > Hscore)
        {
            Hscore = score;
            PlayerPrefs.SetInt("HIGHSCORE", Hscore);
        }

        if(replay_flag)
        {
            ReplayTimer += Time.deltaTime;
            if (ReplayTimer > 0.1f)
            {
                replay_flag = false;
                ReplayTimer = 0;
                maingame();
            }
        }
        if (gameover_flag && GamePlay == 3)
        {
            gameover_logo.SetActive(true);
            GameoverTimer += Time.deltaTime;
            if(GameoverTimer > 2.0f)
            {
                gameover_logo.SetActive(false);
                result_board.SetActive(true);
                gameover_flag = false;
                GameoverTimer = 0.0f;
                MusicManager.Instance.MusicChange(2);
            }
        }
        */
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
        if ((lastupdate - Time.time) > 300.0f)
        {
            score++;
            score = Mathf.Clamp(score, 0, 89);
            PlayerPrefs.SetInt("SCORE", score);
            lastupdate = Time.time;
        }
    }
    public void alarmsave()
    {
        PlayerPrefs.SetInt("Alarm", alarm01);
        PlayerPrefs.SetFloat("Timer", (float)timer01r);
    }
    /*
    //タイトル画面でStartを選択したとき
    public void maingame()
    {
        life = 3;
        score = 0;
        charge = 0;
        HVshoot = false;
        HVshoot_off = true;
        score_atHVS = 0;
        hit_atHVS = 0;
        EnemyTimer = 25.0f;
        GameoverTimer = 0.0f;

        GamePlay = 1;
        Time.timeScale = 1.0f;
        canvus0.SetActive(false);
        canvus1.SetActive(true);
        pause_board.SetActive(false);
        result_board.SetActive(false);
        gameover_logo.SetActive(false);
        MusicManager.Instance.MusicChange(1);
    }
    //タイトル画面で遊び方を選択したとき
    public void howto()
    {
        canvus0_howto.SetActive(true);
        canvus0_title.SetActive(false);
    }
    //遊び方画面で戻るを選択したとき
    public void howtoend()
    {
        canvus0_title.SetActive(true);
        canvus0_howto.SetActive(false);
        canvus0_reset.SetActive(false);
    }
    //ゲーム画面でポーズを選択したとき
    public void pause()
    {
        SoundManager.Instance.Play("ポーズ");
        pause_board.SetActive(true);
        GamePlay = 2;
        Time.timeScale = 0.0f;
    }
    //ポーズ画面でReturnToGameを選択したとき
    public void pause_off()
    {
        GamePlay = 1;
        Time.timeScale = 1.0f;
        SoundManager.Instance.Play("ボタン");
        pause_board.SetActive(false);
    }
    //ポーズ画面でReturnToTitleを選択したとき
    public void returntitle()
    {
        life = 3;
        score = 0;
        charge = 0;
        HVshoot = false;
        HVshoot_off = true;
        score_atHVS = 0;
        hit_atHVS = 0;
        EnemyTimer = 0.0f;

        GamePlay = 0;
        Time.timeScale = 1.0f;
        canvus0.SetActive(true);
        canvus1.SetActive(false);
        MusicManager.Instance.MusicChange(0);
    }
    //ポーズ画面でReplayを選択したとき
    public void replay()
    {
        Time.timeScale = 1.0f;
        GamePlay = 0;
        canvus1.SetActive(false);
        replay_flag = true;
        MusicManager.Instance.MusicChange(1);
    }
    //life=0になったとき
    public void gameover()
    {
        AdsCount++;
        GamePlay = 3;
        gameover_flag = true;
        MusicManager.Instance.MusicStop();
    }
    //タイトル画面で記録消去を選択したとき
    public void scorereset()
    {
        canvus0_reset.SetActive(true);
        canvus0_title.SetActive(false);
    }
    */
}
