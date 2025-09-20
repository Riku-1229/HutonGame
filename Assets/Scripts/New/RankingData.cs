using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class RankingData
{
    public List<float> scores;

    public RankingData()
    {
        scores = new List<float>();
    }
}