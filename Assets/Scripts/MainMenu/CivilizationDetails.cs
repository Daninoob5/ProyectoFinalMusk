using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class CivilizationDetails : MonoBehaviour
{
    #region Properties
    #endregion

    #region Fields
    [SerializeField] private Civilization _civilization;
    [SerializeField] private GameObject _colorButtonGO;
    private Button _colorButton;
    private Image _colorImage;
    private Dictionary<Color,bool> _availableColors;
    [SerializeField] private Button _deleteButton;
    #endregion

    #region Unity Callbacks
    private void Start()
    {
        _civilization = GetComponent<Civilization>();

        _colorImage = _colorButtonGO.GetComponent<Image>();
        _colorButton = _colorButtonGO.GetComponent<Button>();
        _availableColors = MainMenuManager.Instance._availableCivilizationColors;
        ChangeCivilizationColor();

        _deleteButton.onClick.AddListener(DeleteThisCivilization);
        _colorButton.onClick.AddListener(ChangeCivilizationColor);
    }
    #endregion

    #region Public Methods
    public void ReadCivilizationNameInput(string name)
    {
        _civilization.CivilizationName = name;
    }
    public void DeleteThisCivilization()
    {
        MainMenuManager.Instance.DeleteCivilization(_civilization);
    }
    public void ChangeCivilizationColor()
    {
        Color previousColor = _civilization.CivilizationColor;
        if (previousColor==null) //En un if diferente porque no puedo usar ContainsKey si previousColor==null
        {
            foreach(KeyValuePair<Color,bool> color in _availableColors)
            {
                if (!color.Value)
                {
                    _civilization.CivilizationColor = color.Key;
                    _colorImage.color = color.Key;
                    _availableColors[color.Key] = true;
                    return;
                }
            }     
        }
        else if (!_availableColors.ContainsKey(previousColor))
        {
            foreach (KeyValuePair<Color, bool> color in _availableColors)
            {
                if (!color.Value)
                {
                    _civilization.CivilizationColor = color.Key;
                    _colorImage.color = color.Key;
                    _availableColors[color.Key] = true;
                    return;
                }
            }
        }
        else
        {
            List<Color> colors = new List<Color>(_availableColors.Keys);
            int previousIndex = colors.IndexOf(previousColor);
            for (int i = 0; i <= _availableColors.Count; i++)
            {
                int index = (previousIndex + i) % colors.Count;
                if (!_availableColors[colors[index]]) //Si está disponible el color
                {
                    _availableColors[colors[previousIndex]] = false;
                    _civilization.CivilizationColor = colors[index];
                    _colorImage.color = colors[index];
                    _availableColors[colors[index]] = true;
                    return;
                }
            }
        }
    }
    #endregion

    #region Private Methods
    #endregion
}
