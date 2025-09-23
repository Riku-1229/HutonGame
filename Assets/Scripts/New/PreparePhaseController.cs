using UnityEngine;
using System.Collections;
using TMPro;
using System.Linq;

public class PreparePhaseController : MonoBehaviour
{
    // 公開変数: UnityのInspectorから設定
    public Transform playerObject;
    public Transform childObject1; // 横スワイプ用
    public Transform childObject2; // 音声入力用
    public TextMeshProUGUI statusText;
    public TextMeshProUGUI CountText;
    public LaunchPhaseController launchController;
    public CameraFollow CameraFollow;

    // プレイヤーのサイズ設定
    [Header("プレイヤーのサイズ設定")]
    [Tooltip("縦スワイプで変更可能なプレイヤーの最小サイズです。")]
    public float minSize = 1f;
    [Tooltip("縦スワイプで変更可能なプレイヤーの最大サイズです。")]
    public float maxSize = 3.0f;

    // プレイヤーの震え設定
    [Header("プレイヤーの震え設定")]
    public float shakeDuration = 0.5f;
    public float shakeMagnitude = 0.1f;

    // タップ回数による発射力ボーナス
    [Header("タップ設定")]
    public int tapCount = 0;
    public float tapBonusFactor = 0.5f;

    // ジェット設定
    [Header("ジェット設定")]
    [Tooltip("音声入力で到達できるジェットの最大サイズです。")]
    public float maxJetSize = 5.0f;
    [Tooltip("ジェットのサイズが拡大する速度です。")]
    public float jetSizeFactor = 0.5f;
    [Tooltip("音声入力の閾値。この値を超えるとジェットが拡大し、パーティクルが再生されます。")]
    public float volumeThreshold = 0f;
    [Tooltip("声の大きさに応じて再生されるパーティクルシステムです。")]
    public ParticleSystem jetParticleSystem;

    // スワイプ設定
    [Header("スワイプ設定")]
    public float swipeSpeedThreshold = 2000f;
    public float zMoveDistance = 10f;
    public float spinForce = 50f; // 追加: 回転を維持する力

    // 新しいスワイプ回数設定
    [Tooltip("強力な横スワイプを何回でトリガーするか")]
    public int strongSwipeThresholdCount = 3;

    // ⭐︎ 新しく追加した変数
    [Header("オーディオとバイブレーション")]
    public AudioSource soundEffectSource; // 効果音再生用のAudioSource
    public AudioClip tapSound;
    public AudioClip shakeSound;
    public AudioClip swipeSound;
    public AudioClip futonFlownSound;
    public AudioClip becomeLighterSound;

    // 非公開変数
    private Vector2 lastSwipePosition;
    private AudioSource audioSource;
    private float prepareTimer = 20f;
    private Vector3 originalPlayerPosition;
    private Coroutine shakeCoroutine;
    private Coroutine stopParticleCoroutine;
    private bool isGameStarted = false; // ゲーム開始フラグ
    private int strongSwipeCount = 0;
    private bool hasFlown = false; // 布団が吹っ飛んだかどうかのフラグ

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        statusText.text = "がめんをタップして\nはじめる";
    }

    void Update()
    {
        if (!isGameStarted)
        {
            if (Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began))
            {
                StartGame();
            }
            return;
        }

        prepareTimer -= Time.deltaTime;

        if (prepareTimer > 0)
        {
            CountText.text = "...\nのこりじかん " + prepareTimer.ToString("F1") + "s";
            HandleInput();
        }
        else
        {
            if (childObject1 != null && !childObject1.gameObject.activeInHierarchy)
            {
                playerObject.GetComponent<Rigidbody>().mass *= 0.8f;
            }
            if (CameraFollow != null)
            {
                CameraFollow.StartFollowing();
            }

            launchController.StartLaunchPhase(tapCount, originalPlayerPosition);
            statusText.text = "うえにはじけ";
            this.enabled = false;
        }
    }

    private void StartGame()
    {
        isGameStarted = true;

        if (Microphone.devices.Length > 0)
        {
            audioSource.clip = Microphone.Start(Microphone.devices[0], true, 999, 44100);
            audioSource.loop = true;
            
            while (!(Microphone.GetPosition(null) > 0)) { }
            audioSource.Play();
        }
        else
        {
            Debug.LogError("マイクが検出されません。");
        }

        if (playerObject != null)
        {
            originalPlayerPosition = playerObject.localPosition;
        }
    }

    void HandleInput()
{
    // --- タップと縦スワイプの処理 ---
    if (Input.touchCount > 0)
    {
        Touch touch = Input.GetTouch(0);

        // タップと縦スワイプはTouchPhase.BeganとTouchPhase.Movedで判定
        if (touch.phase == TouchPhase.Began)
        {
            // ⭐︎ タップ時にバイブと効果音を再生
            PlayHapticsAndSound(HapticType.LightImpact, tapSound);

            if (shakeCoroutine != null)
            {
                StopCoroutine(shakeCoroutine);
            }
            shakeCoroutine = StartCoroutine(ShakePlayerObject());
            tapCount++;
            statusText.text = "タップすう: " + tapCount;

            lastSwipePosition = touch.position; // スワイプの開始位置を記録
        }
        else if (touch.phase == TouchPhase.Moved)
        {
            float deltaY = touch.deltaPosition.y;
            float currentScale = playerObject.localScale.x;

            if (deltaY > 0)
            {
                float newScale = currentScale + deltaY * 0.01f;
                newScale = Mathf.Clamp(newScale, minSize, maxSize);
                playerObject.localScale = new Vector3(newScale, newScale, newScale);

                float newMass = playerObject.GetComponent<Rigidbody>().mass + deltaY * 0.01f;
                newMass = Mathf.Clamp(newMass, 0.7f, 4f);
                playerObject.GetComponent<Rigidbody>().mass = newMass;
            }
            else if (deltaY < 0)
            {
                float newScale = currentScale + deltaY * 0.01f;
                newScale = Mathf.Clamp(newScale, minSize, maxSize);
                playerObject.localScale = new Vector3(newScale, newScale, newScale);

                float newMass = playerObject.GetComponent<Rigidbody>().mass + deltaY * 0.01f;
                newMass = Mathf.Clamp(newMass, 0.7f, 4f);
                playerObject.GetComponent<Rigidbody>().mass = newMass;
            }
        }
        else if (touch.phase == TouchPhase.Ended)
        {
            // スワイプ処理はTouchPhase.Endedで判定
            float swipeX = touch.position.x - lastSwipePosition.x;
            float swipeSpeed = Mathf.Abs(swipeX) / Time.deltaTime;

            if (!hasFlown)
            {
                if (swipeSpeed > swipeSpeedThreshold)
                {
                    // 強力なスワイプ
                    PlayHapticsAndSound(HapticType.HeavyImpact, swipeSound);
                    strongSwipeCount++;
                    statusText.text = "スワイプ\nあと " + (strongSwipeThresholdCount - strongSwipeCount) + "かい";
                    if (strongSwipeCount >= strongSwipeThresholdCount)
                    {
                        Vector3 targetPos = childObject1.position;
                        if (swipeX > 0) targetPos.z += zMoveDistance;
                        else targetPos.z -= zMoveDistance;
                        StartCoroutine(MoveObjectSmoothly(childObject1, targetPos, 0.5f));
                        childObject1.gameObject.SetActive(false);
                        statusText.text = "ふとんがふっとんだ";
                        hasFlown = true;
                        playerObject.GetComponent<Rigidbody>().angularDamping = 0.05f; 
                        strongSwipeCount = 0;
                        PlayHapticsAndSound(HapticType.Success, futonFlownSound);
                    }
                }
                else if (Mathf.Abs(swipeX) > 100f)
                {
                    
                    childObject1.gameObject.SetActive(false);
                    statusText.text = "かるくなった";
                    PlayHapticsAndSound(HapticType.LightImpact, becomeLighterSound);
                }
            }
            else
            {
                if (swipeSpeed > swipeSpeedThreshold){
                    float swipeForce = swipeX * spinForce;
                    playerObject.GetComponent<Rigidbody>().AddTorque(Vector3.up * -swipeForce);
                    statusText.text = "まわる";
                    PlayHapticsAndSound(HapticType.Selection, swipeSound);
                }
                
            }
        }
    }
    
    // --- 加速度センサーとマイクの処理 ---
    if (Input.acceleration.y < -0.95f)
    {
        //PlayHapticsAndSound(HapticType.LightImpact, becomeLighterSound);
        Handheld.Vibrate();
        float newYScale = playerObject.localScale.y + 0.05f;
        newYScale = Mathf.Min(newYScale, maxSize);
        playerObject.localScale = new Vector3(playerObject.localScale.x, newYScale, playerObject.localScale.z);
        statusText.text = "のびる";
    }

    if (Input.acceleration.sqrMagnitude > 2.0f)
    {
        PlayHapticsAndSound(HapticType.HeavyImpact, shakeSound);
        Handheld.Vibrate();
        float newYScale = playerObject.localScale.y - 0.1f;
        newYScale = Mathf.Max(newYScale, 0f);
        playerObject.localScale = new Vector3(playerObject.localScale.x, newYScale, playerObject.localScale.z);
        playerObject.GetComponent<Rigidbody>().linearDamping += 0.1f;
        statusText.text = "つぶれる";
    }

    float rmsValue = GetAveragedVolume() * 10;
    if (rmsValue > volumeThreshold)
    {
        if (stopParticleCoroutine != null)
        {
            StopCoroutine(stopParticleCoroutine);
            stopParticleCoroutine = null;
        }
        if (jetParticleSystem != null)
        {
            if (!jetParticleSystem.isPlaying)
            {
                jetParticleSystem.Play();
            }
            var mainModule = jetParticleSystem.main;
            float particleSize = childObject2.localScale.x;
            mainModule.startSize = particleSize;
            mainModule.startSpeed = particleSize * 2;
        }
        float newSize = childObject2.localScale.x + (rmsValue - volumeThreshold) * jetSizeFactor * 2f;
        newSize = Mathf.Min(newSize, maxJetSize);
        childObject2.localScale = new Vector3(newSize, newSize, newSize);
    }
    else
    {
        if (jetParticleSystem != null && jetParticleSystem.isPlaying && stopParticleCoroutine == null)
        {
            stopParticleCoroutine = StartCoroutine(StopParticlesAfterDelay(1.0f));
        }
        float newSize = childObject2.localScale.x + rmsValue * jetSizeFactor;
        newSize = Mathf.Min(newSize, maxJetSize);
        childObject2.localScale = new Vector3(newSize, newSize, newSize);
    }
}

    // ⭐︎ 新しく追加したメソッドと列挙型
    public enum HapticType { LightImpact, MediumImpact, HeavyImpact, Success, Warning, Failure, Selection }
    
    // バイブレーションと効果音をまとめて制御するメソッド
    private void PlayHapticsAndSound(HapticType hapticType, AudioClip clip)
    {
        // Haptic feedback (vibration)
        switch (hapticType)
        {
            case HapticType.LightImpact:
                Handheld.Vibrate(); // A basic vibration
                break;
            case HapticType.HeavyImpact:
                Handheld.Vibrate(); // No built-in difference, but a plugin could do more
                break;
            // You can add more cases here for different patterns with a plugin
        }
        
        // Sound effect
        if (soundEffectSource != null && clip != null)
        {
            soundEffectSource.PlayOneShot(clip);
        }
    }
    // ⭐︎ ここまで

    IEnumerator StopParticlesAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (jetParticleSystem != null)
        {
            jetParticleSystem.Stop();
        }
        stopParticleCoroutine = null;
    }

    IEnumerator DestroyObjectAfterDelay(GameObject obj, float delay)
    {
        yield return new WaitForSeconds(delay);
        Destroy(obj);
    }

    IEnumerator MoveObjectSmoothly(Transform objectToMove, Vector3 targetPosition, float duration)
    {
        float time = 0f;
        Vector3 startPosition = objectToMove.position;

        while (time < duration)
        {
            objectToMove.position = Vector3.Lerp(startPosition, targetPosition, time / duration);
            time += Time.deltaTime;
            yield return null;
        }
        objectToMove.position = targetPosition;
    }

    IEnumerator ShakePlayerObject()
    {
        float elapsed = 0f;
        while (elapsed < shakeDuration)
        {
            float x = Random.Range(-1f, 1f) * shakeMagnitude;
            float y = Random.Range(-1f, 1f) * shakeMagnitude;
            playerObject.localPosition = originalPlayerPosition + new Vector3(x, y, 0);
            elapsed += Time.deltaTime;
            yield return null;
        }
        playerObject.localPosition = originalPlayerPosition;
    }

    private float GetAveragedVolume()
    {
        float[] data = new float[256];
        float a = 0;
        audioSource.GetOutputData(data, 0);
        foreach (float s in data)
        {
            a += Mathf.Abs(s);
        }
        return a / 256;
    }
    
}