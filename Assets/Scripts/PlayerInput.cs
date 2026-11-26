using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    // InputActionから入力を受け取る
    private InputAction jumpAction;
    private InputAction moveAction;

    // 左右キー入力をVector2として外部に提供
    public Vector2 inputMove = Vector2.zero;// new Vector2(0,0);
    // ジャンプキー入力をboolとして外部に提供
    public bool isJumpTrigger = false;

    // 各actionのバインド
    private void Start()
    {
        // 変数jumpActionにJumpに登録されたボタンが押されたら反応する機能の追加
        jumpAction = InputSystem.actions.FindAction("Jump");
        moveAction = InputSystem.actions.FindAction("Move");
    }

    // バインドしたActionの実行
    private void Update()
    {
        //50分目安
        // 1. moveActionの値をVector2に変換
        inputMove = moveAction.ReadValue<Vector2>();
        
        //ジャンプキーの押された瞬間をboolに変換
        if(jumpAction.triggered)
        {
            isJumpTrigger = true;
        }else
        {
            isJumpTrigger = false;
        }
        // 2. moveActionの値を参考にして左右に移動（1の応用）（transform.Translate）
    }
}
