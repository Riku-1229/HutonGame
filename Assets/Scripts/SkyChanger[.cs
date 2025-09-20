using UnityEngine;

public class SkyChanger : MonoBehaviour
{
    // オブジェクトのTransform
    public Transform targetObject;
    // 高さが0mの時の空の色
    public Color lowColor = Color.blue;
    // 高さが100mの時の空の色
    public Color highColor = Color.white;
    // 色の補間に使う最大の高さ
    public float maxAltitude = 100f;

    void Update()
    {
        // オブジェクトの現在の高さ（y座標）を取得
        float currentAltitude = targetObject.position.y;
        
        // 高さを0から1の範囲に正規化
        float normalizedAltitude = Mathf.Clamp01(currentAltitude / maxAltitude);

        // 正規化された高さに基づいて色を補間
        Color newColor = Color.Lerp(lowColor, highColor, normalizedAltitude);

        // Skyboxの色を変更
        RenderSettings.skybox.SetColor("_SkyTint", newColor);
    }
}