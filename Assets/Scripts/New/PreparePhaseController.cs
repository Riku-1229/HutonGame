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
    public float volumeThreshold = 0.7f;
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
        // 共通の入力処理（タップ、縦スワイプ、加速度センサー、マイク）
        if (Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began))
        {
            if (shakeCoroutine != null)
            {
                StopCoroutine(shakeCoroutine);
            }
            shakeCoroutine = StartCoroutine(ShakePlayerObject());
            tapCount++;
            statusText.text = "タップすう: " + tapCount;
        }
        
        if (isGameStarted && Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Moved)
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
        }
        
        if (Input.acceleration.y < -0.9f)
        {
            float newYScale = playerObject.localScale.y + 0.05f;
            newYScale = Mathf.Min(newYScale, maxSize);
            playerObject.localScale = new Vector3(playerObject.localScale.x, newYScale, playerObject.localScale.z);
            statusText.text = "のびる";
        }

        if (Input.acceleration.sqrMagnitude > 2.0f)
        {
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

        // --- ここから横スワイプの分岐処理 ---
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                lastSwipePosition = touch.position;
            }
            else if (touch.phase == TouchPhase.Ended)
            {
                float swipeX = touch.position.x - lastSwipePosition.x;
                
                // 布団がまだ飛んでいない場合
                if (!hasFlown)
                {
                    float swipeSpeed = Mathf.Abs(swipeX) / touch.deltaTime;
                    if (swipeSpeed > swipeSpeedThreshold)
                    {
                        strongSwipeCount++;
                        statusText.text = "スワイプ！\nあと " + (strongSwipeThresholdCount - strongSwipeCount) + "かい";
                        if (strongSwipeCount >= strongSwipeThresholdCount)
                        {
                            Vector3 targetPos = childObject1.position;
                            if (swipeX > 0) targetPos.z += zMoveDistance;
                            else targetPos.z -= zMoveDistance;
                            StartCoroutine(MoveObjectSmoothly(childObject1, targetPos, 0.5f));
                            childObject1.gameObject.SetActive(false);
                            statusText.text = "ふとんがふっとんだ";
                            hasFlown = true;
                            // 布団が飛んだら、回転抵抗を減らす
                            playerObject.GetComponent<Rigidbody>().angularDamping = 0.05f; 
                            strongSwipeCount = 0;
                        }
                    }
                    else if (Mathf.Abs(swipeX) > 100f)
                    {
                        childObject1.gameObject.SetActive(false);
                        statusText.text = "かるくなった";
                    }
                }
                // 布団が飛んだ後
                else
                {
                    // 指を離した瞬間に回転力を加える
                    float swipeForce = swipeX * spinForce;
                    playerObject.GetComponent<Rigidbody>().AddTorque(Vector3.up * -swipeForce);
                    statusText.text = "まわる";
                }
            }
        }
        // --- 横スワイプの分岐処理ここまで ---
    }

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