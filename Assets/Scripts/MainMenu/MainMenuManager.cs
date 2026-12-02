using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : Singleton<MainMenuManager>
{
    #region Properties
    public Dictionary<Color, bool> _availableCivilizationColors = new Dictionary<Color, bool>();
    #endregion

    #region Fields
    [Header("Panels")]
    [SerializeField] private GameObject _mainMenu;
    [SerializeField] private GameObject _options;
    [SerializeField] private GameObject _guide;
    [Space]
    [SerializeField] private GameObject _gameDetails;
    [SerializeField] private GameObject _playersPanel;
    [SerializeField] private GameObject _maxTurnPanel;

    [Header("Buttons")]
    [SerializeField] private Button _startNewGameButton;
    [SerializeField] private Button _closeGameDetailsButton;
    [SerializeField] private Button _optionsButton;
    [SerializeField] private Button _closeOptionsButton;
    [SerializeField] private Button _guideButton;
    [SerializeField] private Button _closeGuideButton;
    [SerializeField] private Button _closeGameButton;
    [Space]
    [SerializeField] private Button _addPlayerButton;
    [SerializeField] private Button[] _maxTurnValueButtons; // El 0 es para -10, el 1 es para -1, el 2 es para +1 y el 3 es para +10
    [SerializeField] private Button _changeGameModeButton;
    [SerializeField] private Button _beginGameButton;
    [Space]
    [SerializeField] private Button[] _infoButtons;
    [SerializeField] private GameObject[] _hideInfoButton;
    [SerializeField] private GameObject[] _infoPanels;


    [Header("GameDetails")]
    [SerializeField] private GameObject _civilizationDetailsPrefab;
    [SerializeField] private List<Civilization> _civilizations = new List<Civilization>();
    [SerializeField] private int _maxCivilizations;
    [SerializeField] private TextMeshProUGUI _maxTurnsText;
    [SerializeField] private GameObject[] _gameModeIcons; // El 0 es para Capitals, el 1 es para Expansion, el 2 es para LastStanding y el 3 es para FreeMode

    [Header("Audio")]
    [SerializeField] private AudioSource _menuMusic;
    [SerializeField] private AudioSource _buttonClickSound;
    #endregion
    #region UnityCallbacks
    private void Start()
    {
        ShowMainMenu(true);

        _closeGameButton.onClick.AddListener(CloseGame);

        _startNewGameButton.onClick.AddListener(() => ShowGameDetails(true));
        _optionsButton.onClick.AddListener(()=> ShowOptions(true));
        _guideButton.onClick.AddListener(()=> ShowGuide(true));
        _closeGameDetailsButton.onClick.AddListener(()=> ShowGameDetails(false));
        _closeOptionsButton.onClick.AddListener(()=> ShowOptions(false));
        _closeGuideButton.onClick.AddListener(() => ShowGuide(false));


        _addPlayerButton.onClick.AddListener(() => AddCivilization());

        GameDetails.MaxTurns = 100;
        ChangeMaxTurns(0); //Para actualizar el texto de MaxTurns
        _maxTurnValueButtons[0].onClick.AddListener(() => ChangeMaxTurns(-10));
        _maxTurnValueButtons[1].onClick.AddListener(() => ChangeMaxTurns(-1));
        _maxTurnValueButtons[2].onClick.AddListener(() => ChangeMaxTurns(1));
        _maxTurnValueButtons[3].onClick.AddListener(() => ChangeMaxTurns(10));

        ChangeGameMode(); //Para actualizar el icono de GameMode
        _changeGameModeButton.onClick.AddListener(()=> ChangeGameMode());

        _beginGameButton.onClick.AddListener(()=> StartGame());

        foreach(Button button in _infoButtons)
        {
            button.onClick.AddListener(() => ShowInfoText(Array.IndexOf(_infoButtons, button)));
        }
        ShowInfoText(0); //Para mostrar el primer panel de información al abrir el menú

        _availableCivilizationColors.Add(Color.red, false);
        _availableCivilizationColors.Add(Color.blue, false);
        _availableCivilizationColors.Add(Color.green, false);
        _availableCivilizationColors.Add(Color.yellow, false);
        _availableCivilizationColors.Add(Color.cyan, false);
        _availableCivilizationColors.Add(Color.magenta, false);
        _availableCivilizationColors.Add(new Color(1f, 0.5f, 0f), false);
        _maxCivilizations = _availableCivilizationColors.Count; //No puede haber más jugadores que colores

        AddCivilization();

        //Audio
        _menuMusic.Play();
        _startNewGameButton.onClick.AddListener(() => PlayButtonClickSound());
        _closeGameDetailsButton.onClick.AddListener(() => PlayButtonClickSound());
        _optionsButton.onClick.AddListener(() => PlayButtonClickSound());
        _closeOptionsButton.onClick.AddListener(() => PlayButtonClickSound());
        _guideButton.onClick.AddListener(() => PlayButtonClickSound());
        _closeGuideButton.onClick.AddListener(() => PlayButtonClickSound());
        _closeGameButton.onClick.AddListener(() => PlayButtonClickSound());
        _addPlayerButton.onClick.AddListener(() => PlayButtonClickSound());
        foreach (Button button in _maxTurnValueButtons)
        {
            button.onClick.AddListener(() => PlayButtonClickSound());
        }
        _changeGameModeButton.onClick.AddListener(() => PlayButtonClickSound());
        _beginGameButton.onClick.AddListener(() => PlayButtonClickSound());
        foreach (Button button in _infoButtons)
        {
            button.onClick.AddListener(() => PlayButtonClickSound());
        }

    }
    #endregion

    #region Public Methods

    #region UI
    public void ShowMainMenu(bool active)
    {
        _mainMenu.SetActive(active);
        if (active) 
        { 
            ShowOptions(false);
            ShowGameDetails(false);
            ShowGuide(false);
        }

        CheckIfAnyPanelIsOpened();
    }
    public void ShowGameDetails(bool active)
    {
        _gameDetails.SetActive(active);
        if (active)
        {
            ShowMainMenu(false);
            ShowOptions(false);
            ShowGuide(false);
        }
        
        CheckIfAnyPanelIsOpened();
    }
    public void ShowOptions(bool active)
    {
        _options.SetActive(active);
        if (active)
        {
            ShowMainMenu(false);
            ShowGameDetails(false);
            ShowGuide(false);
        }

        CheckIfAnyPanelIsOpened();
    }
    public void ShowGuide(bool active)
    {
        _guide.SetActive(active);
        _infoButtons[0].onClick.Invoke();
        if (active)
        {
            ShowMainMenu(false);
            ShowGameDetails(false);
            ShowOptions(false);
        }

        CheckIfAnyPanelIsOpened();
    }
    #endregion
    public void StartGame()
    {
        GameDetails.CivilizationList = _civilizations;
        GameDetails.Updated = true;
        SceneManager.LoadScene("MapScene");
    }
    public void ChangeMaxTurns(int value)
    {
        int newMaxTurns = GameDetails.MaxTurns + value;
        if (newMaxTurns<5)
        {
            GameDetails.MaxTurns = 5;
            
        }
        else if (newMaxTurns>999)
        {
            GameDetails.MaxTurns = 999;
        }
        else
        {
            GameDetails.MaxTurns = newMaxTurns;
        }
        _maxTurnsText.text = GameDetails.MaxTurns.ToString();
    }
    public void ChangeGameMode()
    {
        switch (GameDetails.GameMode)
        {
            case GameDetails.GameModes.Capitals:
                GameDetails.GameMode = GameDetails.GameModes.Expansion;
                _gameModeIcons[0].SetActive(false);
                _gameModeIcons[1].SetActive(true);
                break;
            case GameDetails.GameModes.Expansion:
                GameDetails.GameMode = GameDetails.GameModes.LastStanding;
                _gameModeIcons[1].SetActive(false);
                _gameModeIcons[2].SetActive(true);
                break;
            case GameDetails.GameModes.LastStanding:
                GameDetails.GameMode = GameDetails.GameModes.FreeMode;
                _gameModeIcons[2].SetActive(false);
                _gameModeIcons[3].SetActive(true);
                break;
            case GameDetails.GameModes.FreeMode:
                GameDetails.GameMode = GameDetails.GameModes.Capitals;
                _gameModeIcons[3].SetActive(false);
                _gameModeIcons[0].SetActive(true);
                break;
            default:
                GameDetails.GameMode = GameDetails.GameModes.Capitals;
                _gameModeIcons[0].SetActive(true);
                _gameModeIcons[1].SetActive(false);
                _gameModeIcons[2].SetActive(false);
                _gameModeIcons[3].SetActive(false);
                break;
        }
    }
    public void AddCivilization()
    {
        if(_civilizations.Count < _maxCivilizations)
        {
            Civilization newCivilization = Instantiate(_civilizationDetailsPrefab, _playersPanel.transform).GetComponent<Civilization>();
            _civilizations.Add(newCivilization);
        }
        //TODO: Mostrar que se ha alcanzado el máximo de jugadores en pantalla
    }
    public void DeleteCivilization(Civilization civilization)
    {
        if (_civilizations.Count >= 2)
        {
            _civilizations.Remove(civilization);
            _availableCivilizationColors[civilization.CivilizationColor] = false; //Desocupa el color
            Destroy(civilization.gameObject);
        }
        //TODO: Mostrar que se ha alcanzado el mínimo de jugadores en pantalla
    }
    public void ShowInfoText(int index)
    {
        foreach (GameObject info in _infoPanels)
        {
            int currentIndex = Array.IndexOf(_infoPanels, info);
            if (currentIndex == index)
            {
                info.SetActive(true);
                _hideInfoButton[currentIndex].SetActive(true);
            }
            else
            {
                info.SetActive(false);
                _hideInfoButton[currentIndex].SetActive(false);
            }
        }
    }
    public void PlayButtonClickSound()
    {
        _buttonClickSound.Play();
    }
    #endregion

    #region Private Methods
    private void CheckIfAnyPanelIsOpened() //Seguridad para evitar un softlock
    {
        if(_mainMenu.activeSelf || _gameDetails.activeSelf || _options.activeSelf || _guide.activeSelf)
        {

        }
        else
        {
            _mainMenu.SetActive(true);
        }
    }
    private void CloseGame()
    {
        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #else
                    Application.Quit();
        #endif
    }
    #endregion
}
