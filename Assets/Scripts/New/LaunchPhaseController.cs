using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class LaunchPhaseController : MonoBehaviour
{
    // 公開変数: UnityのInspectorから設定
    public CameraFollow CameraFollow;
    public Rigidbody playerRigidbody;
    public float longPressPowerFactor = 10f;
    public float swipePowerFactor = 5f;
    public float jetPowerFactor = 20f;
    public float tapBonusFactor = 0.5f;
    public Transform childObject;
    public TextMeshProUGUI statusText;
    public float groundYPosition = 0f;
    public GameObject resultUIObject; // ★追加: 結果表示用のUIオブジェクト
    public float maxTimeBeforeEnd = 100f; // ★追加: 終了までの最大時間（秒）

    // ⭐︎ 追加: オーディオ関連の変数
    public AudioSource audioSource;
    public AudioClip launchSound;
    public AudioClip rankUpdateSound;

    // 非公開変数
    private float longPressTimer;
    private bool isPressing = false;
    private Vector2 startSwipePos;
    private float maxAltitude = 0f;
    private bool isLaunched = false;
    private bool isLaunchPhase = false;
    private int finalTapCount = 0;
    private Vector3 originalPlayerPosition;
    private float launchTimer; // ★追加: 発射後の経過時間

    // PreparePhaseControllerから呼び出されるメソッド
    public void StartLaunchPhase(int tapCount, Vector3 originalPos)
    {
        isLaunchPhase = true;
        finalTapCount = tapCount;
        originalPlayerPosition = originalPos;
        playerRigidbody.transform.localPosition = originalPlayerPosition;
        
        // 念のため、UIを非アクティブに設定
        if (resultUIObject != null)
        {
            resultUIObject.SetActive(false);
        }
    }

    void Update()
    {
        if (isLaunchPhase)
        {
            if (!isLaunched)
            {
                HandleLaunchInput();
            }
            else
            {
                // 最高到達地点を更新
                if (playerRigidbody.position.y > maxAltitude)
                {
                    maxAltitude = playerRigidbody.position.y;
                    statusText.text = "こうど: " + maxAltitude.ToString("F2") + "m";
                }

                // ★追加: 100秒経過したら強制終了
                launchTimer += Time.deltaTime;
                if (launchTimer >= maxTimeBeforeEnd)
                {
                    EndLaunchPhase(maxAltitude);
                }
            }
        }
    }

    void FixedUpdate()
    {
        if (isLaunched)
        {
            // 最高到達地点を過ぎて落下に転じたことを検知
            if (playerRigidbody.linearVelocity.y < 0 && playerRigidbody.position.y < maxAltitude - 0.1f)
            {
                EndLaunchPhase(maxAltitude);
            }

            // オブジェクトが地面に接触した場合の処理（念のため残しておく）
            if (playerRigidbody.position.y < groundYPosition)
            {
                EndLaunchPhase(maxAltitude);
            }
        }
    }

    void HandleLaunchInput()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                isPressing = true;
                longPressTimer = 0;
                startSwipePos = touch.position;
            }
            else if (touch.phase == TouchPhase.Stationary)
            {
                if (isPressing)
                {
                    longPressTimer += Time.deltaTime;
                }
            }
            else if (touch.phase == TouchPhase.Ended)
            {
                isPressing = false;
                Vector2 endSwipePos = touch.position;
                float swipeDistanceY = endSwipePos.y - startSwipePos.y;

                if (swipeDistanceY > 50f)
                {
                    float swipeSpeed = swipeDistanceY / touch.deltaTime;
                    LaunchObject(swipeSpeed);
                }
            }
        }
    }

    void LaunchObject(float swipeSpeed)
    {
        float basePower = longPressTimer * longPressPowerFactor;
        float swipeBonus = swipeSpeed * swipePowerFactor;
        float jetBonus = childObject.localScale.x * jetPowerFactor;
        float tapBonus = finalTapCount * tapBonusFactor;

        Vector3 launchForce = Vector3.up * (basePower + swipeBonus + jetBonus + tapBonus);

        playerRigidbody.isKinematic = false;
        playerRigidbody.AddForce(launchForce, ForceMode.Impulse);
        isLaunched = true;
        launchTimer = 0; // ★追加: タイマーをリセット

        // ⭐︎ 追加: 発射音を再生
        if (audioSource != null && launchSound != null)
        {
            audioSource.PlayOneShot(launchSound);
        }

        if (CameraFollow != null)
        {
            CameraFollow.StartFollowing();
        }
    }

    // ★追加: 終了処理をまとめた新しいメソッド
    private void EndLaunchPhase(float finalScore)
    {
        // ⭐︎ 追加: ランキング更新音を再生
        if (audioSource != null && rankUpdateSound != null)
        {
            audioSource.PlayOneShot(rankUpdateSound);
        }

        // ランキングに追加
        statusText.text = "らんきんぐについか: " + finalScore.ToString("F2") + "m";
        RankingManager.AddRecord(finalScore);

        // 状態をリセット
        isLaunched = false;
        isLaunchPhase = false;

        // UIオブジェクトをアクティブにする
        if (resultUIObject != null)
        {
            resultUIObject.SetActive(true);
        }
    }
}