using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneChanger : MonoBehaviour
{
    // 再生するAudioSourceコンポーネント
    public AudioSource audioSource;
    
    // --- シーンごとに専用の関数を定義 ---

    public void ToMainScene()
    {
        StartCoroutine(PlaySoundAndLoadScene("Main"));
    }

    public void ToRankingScene()
    {
        StartCoroutine(PlaySoundAndLoadScene("Ranking"));
    }

    public void ToTitleScene()
    {
        StartCoroutine(PlaySoundAndLoadScene("Title"));
    }

    // --- 汎用的なコルーチン ---

    private IEnumerator PlaySoundAndLoadScene(string nextSceneName)
    {
        // 1. 音を鳴らす
        if (audioSource != null && audioSource.clip != null)
        {
            audioSource.Play();
            
            // 2. 音が鳴り終わるまで待つ
            yield return new WaitForSeconds(audioSource.clip.length);
        }
        
        // 3. シーンを遷移させる
        SceneManager.LoadScene(nextSceneName);
    }
}