using System;
using UnityEngine;
using UnityEngine.UI;

public class ButtonSelecter : MonoBehaviour
{
    [SerializeField] private Button[] _infoButtons;
    [SerializeField] private GameObject[] _infoPanels;
    void Start()
    {
        foreach (Button button in _infoButtons)
        {
            button.onClick.AddListener(() => ShowInfoText(Array.IndexOf(_infoButtons, button)));
        }
    }
    private void ShowInfoText(int index)
    {
        foreach (GameObject info in _infoPanels)
        {
            if (Array.IndexOf(_infoPanels, info) == index)
                info.SetActive(true);
            else
                info.SetActive(false);
        }
    }
}
