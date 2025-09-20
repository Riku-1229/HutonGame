using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public static class RankingManager
{
    private const string RANKING_KEY = "high_scores";

    public static void AddRecord(float score)
    {
        // 既存のランキングデータを取得
        string json = PlayerPrefs.GetString(RANKING_KEY, "{}");
        RankingData rankingData = JsonUtility.FromJson<RankingData>(json);

        // 新しいスコアを追加
        rankingData.scores.Add(score);

        // スコアを降順でソート
        rankingData.scores = rankingData.scores.OrderByDescending(s => s).ToList();

        // 上位10位のみを保持
        if (rankingData.scores.Count > 10)
        {
            rankingData.scores = rankingData.scores.Take(10).ToList();
        }

        // 新しいランキングデータを保存
        string newJson = JsonUtility.ToJson(rankingData);
        PlayerPrefs.SetString(RANKING_KEY, newJson);
        PlayerPrefs.Save();
        Debug.Log("さいしゅうけっか: " + score.ToString("F2") + "m");
    }

    public static List<float> GetRanking()
    {
        string json = PlayerPrefs.GetString(RANKING_KEY, "{}");
        RankingData rankingData = JsonUtility.FromJson<RankingData>(json);
        return rankingData.scores;
    }

    // ランキングをリセットするメソッド
    public static void ResetRanking()
    {
        // PlayerPrefsからランキングデータを削除
        PlayerPrefs.DeleteKey(RANKING_KEY);
        // 変更を保存
        PlayerPrefs.Save();
        Debug.Log("ランキングをリセットしました。");
    }
}

