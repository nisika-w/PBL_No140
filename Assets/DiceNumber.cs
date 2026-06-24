using UnityEngine;

public class Dice : MonoBehaviour
{
    // サイコロの6面
    public Transform[] faces;

    private bool hasResult = false;

    void Update()
    {
        // サイコロが止まったら判定
        if (GetComponent<Rigidbody>().IsSleeping())
        {
            // すでに表示済みなら何もしない
            if (hasResult)
            {
                //----------------------
                //左シフトでリスタート N
                //----------------------
                if (Input.GetKeyDown(KeyCode.LeftShift))        //もし左シフト押してる間
                {
                    hasResult = false;   //出目表示のカウントを０に戻す
                }
                return;
            }
            int top = 0;
            float maxY = faces[0].position.y;

            // 一番高い面を探す
            for (int i = 1; i < faces.Length; i++)
            {
                if (faces[i].position.y > maxY)
                {
                    maxY = faces[i].position.y;
                    top = i;
                }
            }
            // 出目表示（1回だけ）
            Debug.Log("出目 : " + (top + 1));

            hasResult = true;
        }
    }
}