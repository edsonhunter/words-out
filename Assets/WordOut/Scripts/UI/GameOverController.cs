using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class GameOverController : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI _winning = null;
    private TextMeshProUGUI Winning => _winning;

    private void Start()
    {
        Winning.text = WinningWord.Word;
    }
}
