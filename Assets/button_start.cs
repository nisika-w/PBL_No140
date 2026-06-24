using UnityEngine; // Unityの機能を使うため

public class NewEmptyCSharpScript : MonoBehaviour
{
    // サイコロのRigidbodyを格納する
    [SerializeField]
    private Rigidbody dice_rb;

    // サイコロを配置する位置(ここでは高さを)
    [SerializeField]
    private Vector3 throw_dice = new Vector3(0, 8, 0);

    // 投げる強さ
    [SerializeField]
    private Vector2 throw_power = new Vector2(100, 200);

    // 回転する強さの最小値~最大値
    [SerializeField]
    private Vector2 torqueForce = new Vector2(300, 400);

    private void Start()
    {
        // サイコロを指定した位置へ移動
        transform.position = throw_dice;

        // Rigidbodyが空きの場合
        if (dice_rb == null)
        {
            // このオブジェクトのRigidbodyを取得
            dice_rb = GetComponent<Rigidbody>();
        }

        // 重力を無効化
        // これによりサイコロは落下しなくなる
        dice_rb.useGravity = false;

        // サイコロを回転させる
        RollDice();
    }

    // サイコロを回転させる処理
    private void RollDice()
    {
        // サイコロの移動速度を0にする
        dice_rb.linearVelocity = Vector3.zero;

        // サイコロの回転速度を0にする
        dice_rb.angularVelocity = Vector3.zero;

        // サイコロの中からランダムな方向を取得
        Vector3 randomTorque = Random.insideUnitSphere.normalized;

        // 回転する強さをランダムに決定
        float torque = Random.Range(torqueForce.x, torqueForce.y);

        // サイコロに回転の力を加える
        dice_rb.AddTorque(randomTorque * torque);
    }

    // 毎回実行される
    private void Update()
    {
        // スペースキーが押された瞬間
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // 重力を有効化
            dice_rb.useGravity = true;
        }

        //----------------------
        //左シフトでリスタート N
        //----------------------
        if (Input.GetKeyDown(KeyCode.LeftShift))        //もし左シフト押されたら
        {

            Debug.Log("リスタート！！");
            dice_rb.linearVelocity = Vector3.zero;
            dice_rb.angularVelocity = Vector3.zero;
            dice_rb.useGravity = false; //重力消す
            dice_rb.position = new Vector3(0, 23, 0);   //サイコロのポジションを
                                                        //最初の位置に戻す
            RollDice();

        }
    }
}