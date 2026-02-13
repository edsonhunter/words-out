using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ThemeController : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI _themeText = null;
    private TextMeshProUGUI ThemeText => _themeText;

    private void Start()
    {
        Hide();
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void SetText(string Theme)
    {
        ThemeText.text = Theme;
    }
}
