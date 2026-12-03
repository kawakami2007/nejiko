using UnityEngine;

public class NejikoMove : MonoBehaviour
{
    // 目的：ねじ子の移動を制御するスクリプト
    // ねじ子の移動
    // -> 1mをmoveSpeed秒で移動する
    [SerializeField]
    private float moveSpeed = 1.0f; 

    [SerializeField]
    private PlayerInput playerInput = null;

    // 移動制限用のbool
    private bool isMoveKeyInput = false;
    // 左右移動用の値
    private int axisMovePower = 1;
    // ねじこが飛んでいる最中かどうかの判定
    private bool isFlyFlag = false;
    // ねじこが最初にいたY座標(高さ)
    private float initialHeight = 0f;
    // 落下速度
    [SerializeField]
    private float fallSpeed = 10f;
    // 落下速度制御のための変数
    private float totalTime = 0f;
    // ジャンプの高さ
    [SerializeField]
    private float jumpPower = 2f;

    // ゲーム開始時にねじこの高さ(y)を取得
    void Start()
    {
        initialHeight = this.transform.position.y;
    }

    // ねじ子の移動は毎フレーム必ず行われる

    // データ型 = void(戻り値が無い時のメソッドのデータ型)
    void Update()
    {
        if (nejikoData.GetIsNejikoMove() == false)
        {
            Debug.Log("止まったよ");
            return;
        }

        // 1mをmoveSpeed秒で移動するための移動量を計算
        float movePower = Time.deltaTime * moveSpeed;
        /*
        // 1秒間に60fps -> 10fps
        // 1fps -> 1m
        // 1秒間に60fps -> 1m*60fps = 60m
        // 1秒間に10fps -> 1m*10fps = 10m
        // Time.deltaTimeは前フレームからの経過時間を返す
        // 1秒間に60fps -> 1/60 
        // 1秒間に10fps -> 1/10
        // moveSpeed = 10;
        // 1秒間に60fps -> 1/60秒 / 10 = 1/600
        // 1秒間に10fps -> 0.1 / 10 = 1/100
        // Time.deltaTimeを使うとスペックに関係なく移動量を一定に出来る
        // Vector3 ( X, Y, Z)*/
        transform.Translate(0,0,movePower);


        // アニメーションの遷移
        if (movePower > 0)
        {
            NejikoData.GetNejikoAnimator().RunStatAnimation();
        }else
        {
            NejikoData.GetNejikoAnimator().RunStopAnimation();
        }

        // プレイヤーがキー入力をしていない場合
        if (playerInput.inputMove.x == 0)
        {
            isMoveKeyInput = false;
        }
        // 左右移動
        if(playerInput.inputMove.x > 0 && isMoveKeyInput == false)// inputMove.xが正の値 ＝ 右キーの入力
        {
            Debug.Log("右キー入力");
            // 右キー入力されたら現状の位置+1
            // キーが押された瞬間、X＋1
            transform.Translate(axisMovePower,0,0);
            isMoveKeyInput = true;

        }else if(playerInput.inputMove.x < 0 && isMoveKeyInput == false)
        {
            Debug.Log("左キー入力");
            // キーが押された瞬間、Xー1
            transform.Translate(axisMovePower*-1,0,0);
            isMoveKeyInput = true;
        }

        // isJumpTriggerがtrueの時のみJumpの処理を行う
        if(playerInput.isJumpTrigger)
        {
            Debug.Log("ジャンプキー入力");
            // 目的：ねじこにジャンプさせる
            this.transform.position += Vector3.up * jumpPower; // new Vector3(0,1,0)
            // isFlyFlagがtrueならジャンプ中
            isFlyFlag = true;
        }
        if(isFlyFlag == true)
        {
            // もしも ねじこ の現在のY座標(高さ)がinitialHeight(初期の初期の高さ)
            // よりも低くなったら処理をやめる
            if(this.transform.position.y < initialHeight)
            {
                // ねじこの座標を初期の高さに戻す
                this.transform.position = new Vector3(this.transform.position.x,
                                                      initialHeight,
                                                      this.transform.position.z);
                isFlyFlag = false;
                totalTime = 0f;
                return;
            }

            // ねじこを徐々に下げる処理
            // - Vector3.up / fallSpeed * 経過時間（空中にいる時間）
            totalTime += Time.deltaTime;
            this.transform.position -= Vector3.up / fallSpeed * totalTime;
        }
    }
}