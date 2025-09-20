using UnityEngine;
using UnityEngine.SceneManagement;

public class BGMManager : MonoBehaviour
{
    private static BGMManager instance;

    void Awake()
    {
        // シングルトンパターンを実装
        // もしすでにインスタンスが存在するなら、このオブジェクトを破棄する
        if (instance != null && instance != this)
        {
            Destroy(this.gameObject);
            return;
        }

        // このオブジェクトが唯一のインスタンスである場合
        instance = this;

        // シーンをまたいでも破棄されないようにする
        DontDestroyOnLoad(this.gameObject);
    }
}