using UnityEngine;
using TMPro; // TextMeshProを使う場合は必須

public class GameStatusUI : MonoBehaviour
{
    public TextMeshProUGUI statusText; // UIのテキストコンポーネントをアサイン

    // 準備フェーズの残り時間を表示
    public void UpdatePrepareTime(float time)
    {
        if (time > 0)
        {
            statusText.text = "準備フェーズ中...\n残り " + time.ToString("F1") + "秒";
        }
        else
        {
            statusText.text = "発射！";
        }
    }

    // カウントダウンを表示
    public void UpdateCountdown(int count)
    {
        statusText.text = "発射まで " + count.ToString() + "...";
    }

    // 最高到達地点の記録を表示
    public void DisplayRecord(float altitude)
    {
        statusText.text = "最高到達地点: " + altitude.ToString("F2") + "m";
    }
}