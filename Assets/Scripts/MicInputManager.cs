using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Android;

public class MicInputManager : MonoBehaviour
{
    public float volumeThreshold = 0.5f;
    public PlayerController playerController;
    public Slider volumeSlider;

    private AudioSource audioSource;
    private float[] sampleBuffer = new float[1024];
    private string microphoneDeviceName;

    void Start()
    {
#if UNITY_ANDROID
        if (!Permission.HasUserAuthorizedPermission(Permission.Microphone))
        {
            Permission.RequestUserPermission(Permission.Microphone);
        }
#endif
        StartMicrophone();
    }

    void Update()
    {
        if (audioSource != null && audioSource.clip != null)
        {
            float currentVolume = GetAverageVolume();
            
            if (volumeSlider != null)
            {
                volumeSlider.value = currentVolume;
            }

            if (currentVolume > volumeThreshold)
            {
                if (playerController != null && !playerController.isFlying)
                {
                    // 声の入力によって発射がトリガーされることはなくなった
                    // この部分はゲームの初期設定やデバッグにのみ使用
                }
            }
        }
    }

    private void StartMicrophone()
    {
        if (Microphone.devices.Length > 0)
        {
            microphoneDeviceName = Microphone.devices[0];
            audioSource = GetComponent<AudioSource>();
            audioSource.clip = Microphone.Start(microphoneDeviceName, true, 1, AudioSettings.outputSampleRate);
            audioSource.loop = true;
            while (Microphone.GetPosition(microphoneDeviceName) <= 0) {}
            audioSource.Play();
        }
        else
        {
            Debug.LogError("マイクデバイスが見つかりません。");
        }
    }

    private float GetAverageVolume()
    {
        audioSource.GetOutputData(sampleBuffer, 0);
        float sum = 0;
        foreach (float sample in sampleBuffer)
        {
            sum += Mathf.Abs(sample);
        }
        return sum / sampleBuffer.Length;
    }
}