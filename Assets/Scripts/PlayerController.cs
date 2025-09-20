using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    // 公開変数
    public float launchForce = 200f; // はっしゃのきほんちから
    public TextMeshProUGUI speedText; // かいてんそくどをひょうじするゆーあいテキスト
    public TextMeshProUGUI maxAltitudeText; // さいこうこうどひょうじようのゆーあいテキスト
    public TextMeshProUGUI countdownText; // かうんとだうんひょうじようゆーあい
    public GameObject kotatsuFuton; // こたつのふとんおぶじぇくと
    public float futonLaunchForce = 50f; // ふとんをとばすちから
    public float countdownTime = 3f; // はっしゃふぇーずのかうんとだうんじかん
    public float processingTime = 20f; // じゅんびふぇーずのじかん
    
    // かこうちからのかけいすう
    public float shakeForceMultiplier = 10f; // ふるちから
    public float pinchScaleMultiplier = 1f; // ぴんちそうさのきょりかんけい

    // ひこうかいへんすう
    private Rigidbody rb;
    public bool isFlying = false; // ひこうちゅうかどうかのふらぐ
    private bool isReadyToLaunch = false; // はっしゃじゅんびかんりょうのふらぐ
    private float highestAltitude = 0f; // さいこうこうどをきろく
    private float processingTimer; // じゅんびふぇーずののこりじかん
    private bool isProcessing = false; // じゅんびふぇーずかどうかのふらぐ
    private int shakeCount = 0; // しぇいくかいすうをかうんと

    // じゅんびふぇーずでのかこうぱらめーたー
    private float processedGravity = 1.0f;

    // にゅうりょくようへんすう
    private Vector2 swipeStartPos;
    private float initialPinchDistance;
    private Vector3 initialScale;
    private float initialMass;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("りじっどぼでぃーこんぽーねんとがみつかりません。");
        }
        
        if (speedText != null) { speedText.text = "0.0°/s"; }
        if (maxAltitudeText != null) { maxAltitudeText.text = "さいこうこうど: 0.0m"; }
        if (countdownText != null) { countdownText.text = ""; }

        isProcessing = true;
        processingTimer = processingTime;
    }

    void Update()
    {
        if (isFlying && transform.position.y > highestAltitude)
        {
            highestAltitude = transform.position.y;
        }

        // かいてんかんれんのゆーあいひょうじをさくじょ
        if (!isFlying)
        {
            if (rb != null && speedText != null)
            {
                speedText.text = "0.0ど";
            }
        }
        
        if (isProcessing)
        {
            HandleProcessingInputs();
            processingTimer -= Time.deltaTime;
            
            if (countdownText != null)
            {
                countdownText.text = "じゅんびたいむ: " + Mathf.Ceil(processingTimer).ToString() + "びょう";
            }
            
            if (processingTimer <= 0)
            {
                isProcessing = false;
                StartCoroutine(StartCountdown());
            }
        }
        
        if (isReadyToLaunch)
        {
            HandleLaunchInput();
        }
    }

    private void HandleProcessingInputs()
    {
        // しぇいく（ふる）
        Vector3 acceleration = Input.acceleration;
        if (acceleration.sqrMagnitude > 2.0f)
        {
            // しぇいくによって、はっしゃちからがぞうか
            shakeCount++;
        }

        // すわいぷ
        if (Input.GetMouseButtonDown(0))
        {
            swipeStartPos = Input.mousePosition;
        }

        if (Input.GetMouseButtonUp(0))
        {
            Vector2 swipeEndPos = Input.mousePosition;
            Vector2 swipeVector = swipeEndPos - swipeStartPos;
            
            // たてすわいぷ（ぺちゃんこ/ひきのばし、じゅうりょくこうか）
            if (Mathf.Abs(swipeVector.y) > Mathf.Abs(swipeVector.x) && Mathf.Abs(swipeVector.y) > 20f)
            {
                if (swipeVector.y > 0)
                {
                    transform.localScale = new Vector3(0.5f, 2.0f, 0.5f);
                    processedGravity = 0.5f;
                }
                else
                {
                    transform.localScale = new Vector3(1.5f, 0.5f, 1.5f);
                    processedGravity = 1.5f;
                }
            }
        }

        // ぴんちそうさ
        if (Input.touchCount == 2)
        {
            Touch touch0 = Input.GetTouch(0);
            Touch touch1 = Input.GetTouch(1);

            if (touch0.phase == TouchPhase.Began || touch1.phase == TouchPhase.Began)
            {
                initialPinchDistance = Vector2.Distance(touch0.position, touch1.position);
                initialScale = transform.localScale;
                initialMass = rb.mass;
            }

            if (touch0.phase == TouchPhase.Moved || touch1.phase == TouchPhase.Moved)
            {
                float currentPinchDistance = Vector2.Distance(touch0.position, touch1.position);
                float pinchRatio = currentPinchDistance / initialPinchDistance;

                transform.localScale = initialScale * pinchRatio * pinchScaleMultiplier;
                rb.mass = initialMass * pinchRatio;
                rb.mass = Mathf.Clamp(rb.mass, 1.0f, 100f);
            }
        }
    }

    private void HandleLaunchInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            swipeStartPos = Input.mousePosition;
        }
        
        if (Input.GetMouseButtonUp(0))
        {
            Vector2 swipeEndPos = Input.mousePosition;
            Vector2 swipeVector = swipeEndPos - swipeStartPos;

            // はっしゃふぇーずでは、うわむきすわいぷではっしゃ
            if (swipeVector.y > Mathf.Abs(swipeVector.x) && swipeVector.y > 20f)
            {
                Launch();
            }
        }
    }

    IEnumerator StartCountdown()
    {
        float timer = countdownTime;
        while(timer > 0)
        {
            if (countdownText != null)
            {
                countdownText.text = "はっしゃまで: " + Mathf.Ceil(timer).ToString();
            }
            yield return new WaitForSeconds(1.0f);
            timer--;
        }

        if (countdownText != null)
        {
            countdownText.text = "とべー！";
        }
        
        isReadyToLaunch = true;
        yield return new WaitForSeconds(1.0f);
        if (countdownText != null)
        {
            countdownText.text = "";
        }
    }

    public void Launch()
    {
        if (rb == null || isFlying) return;
        
        isFlying = true;
        isReadyToLaunch = false;
        
        // じゅんびふぇーずでかこうしたぱらめーたーをはっしゃにりよう
        float finalLaunchForce = launchForce + (shakeCount * shakeForceMultiplier);
        ChangeGravity(processedGravity);

        rb.AddForce(transform.forward * finalLaunchForce, ForceMode.Impulse);
    }
    
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground") && isFlying)
        {
            isFlying = false;
            if (maxAltitudeText != null)
            {
                maxAltitudeText.text = "さいこうこうど: " + highestAltitude.ToString("F1") + "めーとる";
            }
        }
    }
    
    private void ChangeGravity(float gravityMultiplier)
    {
        Physics.gravity = new Vector3(0, -9.81f * gravityMultiplier, 0);
    }
}