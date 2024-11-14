using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class SafeAreaAdjuster : MonoBehaviour
{
    //セーフエリアに合わせたい箇所をtrueにする。
    [SerializeField] bool left;
    [SerializeField] bool right;
    [SerializeField] bool top;
    [SerializeField] bool bottom;

    private RectTransform panel;
    private Rect area;
    private Rect area2;
    private Vector2 anchorMin;
    private Vector2 anchorMax;
    private float aspect;

    private void Start()
    {
        panel = GetComponent<RectTransform>();
    }
    void Update()
    {
        area = Screen.safeArea;
        area2.height = area.height;
        area2.width = area2.height * 2;
        area2.center = area.center;
        anchorMin = area.position;
        anchorMax = area.position + area.size;
        //セーフエリアのアスペクト比ごとに対応を変える
        aspect = 1.0f * Screen.safeArea.width / Screen.safeArea.height;
        //1.3未満：セーフエリア外を認める（何もしない）
        if (aspect < 1.3f) 
        {
            anchorMin.x = 0;
            anchorMax.x = 1;
            anchorMin.y = 0;
            anchorMax.y = 1;
        }
        //1.3～2：セーフエリア内に収める
        else if (aspect < 2.0f)
        {
            if (left) anchorMin.x /= Screen.width;
            else anchorMin.x = 0;
            if (right) anchorMax.x /= Screen.width;
            else anchorMax.x = 1;
            if (bottom) anchorMin.y /= Screen.height;
            else anchorMin.y = 0;
            if (top) anchorMax.y /= Screen.height;
            else anchorMax.y = 1;
        }
        //2以上：アスペクト比を2に固定（セーフエリアを狭める）
        else
        {
            if (left) anchorMin.x = area2.position.x / Screen.width;
            else anchorMin.x = 0;
            if (right) anchorMax.x = (area2.position + area2.size).x / Screen.width;
            else anchorMax.x = 1;
            if (bottom) anchorMin.y = area2.position.y / Screen.height;
            else anchorMin.y = 0;
            if (top) anchorMax.y = (area2.position + area2.size).y / Screen.height;
            else anchorMax.y = 1;
        }

        panel.anchorMin = anchorMin;
        panel.anchorMax = anchorMax;
    }
}
