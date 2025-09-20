using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // 追従するオブジェクト
    public Vector3 offset; // ターゲットからのオフセット
    public float smoothSpeed = 0.125f; // 追従の滑らかさ

    private bool isFollowing = false;
    private Vector3 initialPosition;

    void Start()
    {
        // ゲーム開始時のカメラの初期位置をオフセットに設定し固定する
        if (target != null)
        {
            initialPosition = target.position + offset;
            transform.position = initialPosition;
        }
    }

    void LateUpdate()
    {
        // isFollowingがtrueになるまで追従しない
        if (target == null || !isFollowing)
        {
            return;
        }

        // 目標位置を計算（ターゲットの位置 + オフセット）
        Vector3 desiredPosition = target.position + offset;

        // 現在位置から目標位置へ滑らかに移動
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;

        // カメラの向きをターゲットに向ける
        transform.LookAt(target);
    }
    
    /// <summary>
    /// カメラ追従を開始します。
    /// LaunchPhaseControllerから呼び出されます。
    /// </summary>
    public void StartFollowing()
    {
        isFollowing = true;
    }
}