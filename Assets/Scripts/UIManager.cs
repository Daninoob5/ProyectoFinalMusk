using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    #region Properties
    #endregion
    #region Fields
    [SerializeField] private AudioManager _audioManager;
    [Header("Turn")]
    [SerializeField] private Button _nextTurnButton;
    [SerializeField] private GameObject _blockNextTurnButton;
    [SerializeField] private TextMeshProUGUI _yearText;
    [Header("Quit Game Panel")]
    [SerializeField] private GameObject _quitGamePanel;
    [SerializeField] private Button _confirmToQuitGameButton;
    [SerializeField] private Button _cancelToQuitGameButton;
    [Header ("Game Ended Panel")]
    [SerializeField] private GameObject _gameEndedPanel;
    [SerializeField] private Button _closeGameEndedPanelButton;
    [SerializeField] private TextMeshProUGUI _gameEndedWinnerText;
    [SerializeField] private TextMeshProUGUI _gameEndedText;
    [Header("MessageBox")]
    [SerializeField] private GameObject _messageBox;
    [SerializeField] private TextMeshProUGUI _messageText;
    [Header("SelectedTerritoryActions")]
    [SerializeField] private GameObject _selectedTerritoryActions;
    [SerializeField] private GameObject _AttackButton;
    [SerializeField] private GameObject _ShipRouteButton;
    [SerializeField] private GameObject _WallButton;
    [SerializeField] private GameObject _CastleButton;
    [SerializeField] private GameObject _DestroyWallButton;
    [Header("BattleUI")]
    [SerializeField] private GameObject _battleCanvas;
    [SerializeField] private Button _continueButton;
    [SerializeField] private Sprite _warriorSprite;
    [SerializeField] private Sprite _archerSprite;
    [SerializeField] private Sprite _knightSprite;
    [SerializeField] private Button _warriorButton;
    [SerializeField] private Button _archerButton;
    [SerializeField] private Button _knightButton;
    [SerializeField] private TextMeshProUGUI _attackerNameText;
    [SerializeField] private TextMeshProUGUI _defenderNameText;
    [SerializeField] private Image _attackerOptionImage;
    [SerializeField] private Image _defenderOptionImage;
    [SerializeField] private GameObject _hideAttackerOption;
    [SerializeField] private GameObject _hideDefenderOption;
    [SerializeField] private Slider _powerSlider;
    [SerializeField] private Image _sliderFillArea;
    [SerializeField] private Image _sliderBackround;

    void Start()
    {
        _continueButton.onClick.AddListener(HideContinueButton);
        _confirmToQuitGameButton.onClick.AddListener(() => GameManager.Instance.ExitGame());
        _cancelToQuitGameButton.onClick.AddListener(() => ShowQuitGamePanel(false));
        _closeGameEndedPanelButton.onClick.AddListener(() => ShowGameEndedPanel(false));
    }
    void Update()
    {

    }
    #endregion
    #region Public Methods

    public void ShowMessage(string message)
    {
        _messageBox.SetActive(true);
        _messageText.text = message;
    }
    public void HideMessage()
    {
        _messageBox.SetActive(false);
        _messageText.text = "";
    }
    public void ShowQuitGamePanel(bool active)
    {
        _quitGamePanel.SetActive(active);
    }
    public void ShowGameEndedPanel(bool active, string winnerText = null, string messageText = null)
    {
        _gameEndedPanel.SetActive(active);
        _gameEndedWinnerText.text = winnerText;
        _gameEndedText.text = messageText;
        _blockNextTurnButton.SetActive(true);
    }
    public void ShowSelectedTerritoryActions(bool canAattack = false, bool canShipRoute = false, bool canWall = false, bool canCastle = false, bool canDestroyWall = false) //Establece por defecto todos los booleanos en falso
    {
        if(canAattack || canShipRoute || canWall ||canCastle||canDestroyWall)
        {
            _selectedTerritoryActions.SetActive(true);
            _AttackButton.SetActive(canAattack);
            _ShipRouteButton.SetActive(canShipRoute);
            _WallButton.SetActive(canWall);
            _CastleButton.SetActive(canCastle);
            _DestroyWallButton.SetActive(canDestroyWall);
        }
        else
        {
            _selectedTerritoryActions.SetActive(false);
        }

    }
    public void UpdateYear(int turn)
    {
        int year = turn * 10;
        _yearText.text = ("Año " + year );
    }
    public void UpdateNextTurnColor(Color color)
    {
        _nextTurnButton.image.color = color;
    }
    #region Battle
    public void SetBattleScenario(Civilization attacker, int attackPower, Civilization defender, int defensePower)
    {
        _attackerNameText.text = attacker.name;
        _sliderFillArea.color = attacker.CivilizationColor;
        if (defender != null)
        {
            _defenderNameText.text = defender.name;
            _sliderBackround.color = defender.CivilizationColor;
        }
        else
        {
            _defenderNameText.text = "Tribus";
            _sliderBackround.color = Color.white;
        }
        UpdateBattleScenario(attackPower, defensePower);
        _warriorButton.gameObject.SetActive(true);
        _archerButton.gameObject.SetActive(true);
        _knightButton.gameObject.SetActive(true);
        _hideAttackerOption.SetActive(true);
        _hideDefenderOption.SetActive(true);
    }
    public void UpdateBattleScenario(int attackPower, int defensePower)
    {
        _powerSlider.value = (float)attackPower / (attackPower + defensePower);
    }
    public void SetAttackerTurn()
    {
        _attackerNameText.color = Color.yellow;
        _defenderNameText.color = Color.white;
    }
    public void SetDefenderTurn()
    {
        _defenderNameText.color = Color.yellow;
        _attackerNameText.color = Color.white;
    }
    public void RevealTurn()
    {
        _warriorButton.gameObject.SetActive(false);
        _archerButton.gameObject.SetActive(false);
        _knightButton.gameObject.SetActive(false);
        _hideAttackerOption.SetActive(false);
        _hideDefenderOption.SetActive(false);
    }
    public void ShowContinueButton()
    {
        _continueButton.gameObject.SetActive(true);
    }
    public void ActiveBattleCanvas(bool activate)
    {
        _battleCanvas.SetActive(activate);
        if (activate)
        {
            _audioManager.PlayBattleMusic();
            _selectedTerritoryActions.SetActive(false);
        }
        else
        {
            _audioManager.PlayGameMusic();
        }
    }
    public void ShowOption(bool attackerTurn, GameManager.BattleOption battleOption)
    {
        if (attackerTurn)
        {
            switch (battleOption)
            {
                case GameManager.BattleOption.Warrior:
                    _attackerOptionImage.sprite = _warriorSprite;
                    break;
                case GameManager.BattleOption.Archer:
                    _attackerOptionImage.sprite = _archerSprite;
                    break;
                case GameManager.BattleOption.Knight:   
                    _attackerOptionImage.sprite = _knightSprite;
                    break;
                default:
                    Debug.LogWarning("Opción de batalla no reconocida: " + battleOption);
                    break;
            }
        }
        else
        {
            switch (battleOption)
            {
                case GameManager.BattleOption.Warrior:
                    _defenderOptionImage.sprite = _warriorSprite;
                    break;
                case GameManager.BattleOption.Archer:
                    _defenderOptionImage.sprite = _archerSprite;
                    break;
                case GameManager.BattleOption.Knight:
                    _defenderOptionImage.sprite = _knightSprite;
                    break;
                default:
                    Debug.LogWarning("Opción de batalla no reconocida: " + battleOption);
                    break;
            }
        }
    }
    public void DisableNextTurn()
    {
        _nextTurnButton.gameObject.SetActive(false);
    }
    #endregion

    #endregion
    #region Private Methods
    private void HideContinueButton()
    {
        _continueButton.gameObject.SetActive(false);
    }
    #endregion
}
