using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ScoreController : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI _redScoreText = null;
    private TextMeshProUGUI RedScoreText => _redScoreText;

    [SerializeField]
    private TextMeshProUGUI _blueScoreText = null;
    private TextMeshProUGUI BlueScoreText => _blueScoreText;


    void Start()
    {
        RedScoreText.text = "0";
        BlueScoreText.text = "0";
    }

    public void UpdateBlueScore(int newScore)
    {
        BlueScoreText.text = newScore.ToString();
    }

    public void UpdateRedScore(int newScore)
    {
        RedScoreText.text = newScore.ToString();
    }
}
