using UnityEngine;

public class CameraMove : MonoBehaviour
{
    // ねじこの位置情報を取得する変数
    [SerializeField]
    private Transform nejikoTransform;
    private float cameraRockAt = 5f;

    void Update()
    {
        // this.transform.position(カメラの位置)をz軸だけねじこに追従する
        this.transform.position = new Vector3(this.transform.position.x,
                                              this.transform.position.y,
                                              nejikoTransform.position.z - cameraRockAt);
    }
}
