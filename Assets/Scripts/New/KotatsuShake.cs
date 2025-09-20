using System.Collections;
using UnityEngine;

public class KotatsuShake : MonoBehaviour
{
    // 公開変数: Unityエディタで調整可能
    public float shakeDuration = 0.5f; // 震えの持続時間
    public float shakeMagnitude = 0.1f; // 震えの強さ

    // 非公開変数
    private Vector3 originalPosition;
    private Coroutine shakeCoroutine;

    void Start()
    {
        // 最初の位置を保存
        originalPosition = transform.localPosition;
    }

    void Update()
    {
        // 画面がタップされたかをチェック
        if (Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began))
        {
            // 既に震えている場合は、一旦停止して再度開始
            if (shakeCoroutine != null)
            {
                StopCoroutine(shakeCoroutine);
            }
            shakeCoroutine = StartCoroutine(Shake());
        }
    }

    // コタツを震わせるコルーチン
    IEnumerator Shake()
    {
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            // ランダムな方向へ動かす
            float x = Random.Range(-1f, 1f) * shakeMagnitude;
            float y = Random.Range(-1f, 1f) * shakeMagnitude;

            transform.localPosition = originalPosition + new Vector3(x, y, 0);

            elapsed += Time.deltaTime;

            yield return null; // 1フレーム待機
        }

        // 震えが終わったら元の位置に戻す
        transform.localPosition = originalPosition;
    }
}