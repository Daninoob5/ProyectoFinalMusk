using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : Singleton<GameManager>
{
    #region Properties
    public Sprite TreeIcon;
    public Sprite StoneIcon;
    public Sprite FoodIcon;
    public Sprite CastleIcon;
    public Sprite CapitalCastleIcon;
    public Sprite PowderIcon;
    public Sprite CapitalIcon;
    public bool InBattle
    {
        get
        {
            return _inBattle;
        }
        set
        {
            if (value == false)
            {
                _attacker = null;
                _defender = null;
            }
            _uiManager.ActiveBattleCanvas(value);
            _mapGO.SetActive(!value);
            _inBattle = value;
        }
    }
    public bool ActionInProgress
    {
        get
        {
            return _inBattle || _constructionPhase > 0 || _quitGameToConfirm || _gameEnded;
        }
    }
    public enum BattleOption
    {
        Warrior,
        Archer,
        Knight
    }
    #endregion
    #region Fields
    [SerializeField] private UIManager _uiManager;
    [SerializeField] private AudioManager _audioManager;
    [SerializeField] private bool _quitGameToConfirm;
    [SerializeField] private int GameTurn;
    [SerializeField] private bool _gameEnded;
    [Header("Map")]
    [SerializeField] private GameObject _mapGO;
    [SerializeField] private Territory _territorySelected;
    [SerializeField] private float _movementSpeed;
    [SerializeField] private float _movementLimitX;
    [SerializeField] private float _movementLimitY;
    [SerializeField] private float _scaleSpeed;
    [SerializeField] private float _scaleLimitMinimum;
    [SerializeField] private float _scaleLimitMaximum;
    [SerializeField] private List<Territory> _gameTerritories = new();
    [Header("Civilizations")]
    [SerializeField] private GameObject _civilizationGOPrefab;
    [SerializeField] private Civilization _actualCivilization;
    [SerializeField] private int _capitalQuality;
    [SerializeField] private Civilization[] _civilizations;
    [Header("Battles")]
    [SerializeField] private bool _inBattle;
    [SerializeField] private Civilization _attacker;
    [SerializeField] private int _attackPower;
    [SerializeField] private BattleOption _attackerBattleOption;
    [SerializeField] private Territory _territoryUnderAttack;
    [SerializeField] private Civilization _defender;
    [SerializeField] private int _defensePower;
    [SerializeField] private BattleOption _defenderBattleOption;
    [SerializeField] private bool _attackerTurn;
    [SerializeField] private bool _winner;
    [Header("Construction")]
    [SerializeField] private int _constructionPhase;
    [SerializeField] private Territory.ResourceType _constructionType;
    [SerializeField] private Territory _resourceTerritory;
    [SerializeField] private Territory _constructionTerritory;
    #endregion
    #region Unity Callbacks
    void Start()
    {
        _gameEnded = false;
        _inBattle = false;
        _constructionPhase = 0;
        GameTurn = 0;
        if (!GameDetails.Updated)
        {
            GameDetails.MaxTurns = 20;
            GameDetails.GameMode = GameDetails.GameModes.Capitals;
        }
        SetCivilizations();
        NextTurn();
    }
    void Update()
    {
        if(!InBattle)
            MoveMap();
        if (Input.GetKeyDown(KeyCode.C))
        {
            if (_constructionPhase > 0)
            {
                _constructionPhase = 0;
                _resourceTerritory = null;
                _constructionTerritory = null;
                _uiManager.HideMessage();
            }
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!_inBattle && _constructionPhase<=0)
            {
                _quitGameToConfirm = !_quitGameToConfirm;
                _uiManager.ShowQuitGamePanel(_quitGameToConfirm);
                SelectTerritory(null);
            }
        }
    }
    #endregion
    #region Public Methods
    public void SelectTerritory(Territory territory)
    {
        if (_quitGameToConfirm || _gameEnded)
        {

        }
        else if (_constructionPhase > 0)
            ConstructionAction(territory);
        else
        {
            foreach(Territory lightTerritory in _gameTerritories)
            {
                lightTerritory.Light(0);
            }
            if (_territorySelected != null)
            {
                _territorySelected = null;
                _uiManager.ShowSelectedTerritoryActions(); //Redundante, pero por si acaso
            }
            if (territory != null)
            {
                _uiManager.ShowSelectedTerritoryActions(CanAttack(territory), CanShipRoute(territory), CanWall(territory), CanCastle(territory), CanDestroyWall(territory));
                territory.Light(2);
                foreach (Territory adjacent in territory.AdjacentTerritoriesList)
                {
                    adjacent.Light(0.25f);
                }
                foreach (Territory seaAdjacent in territory.ShipRouteAdjacentTerritories)
                {
                    seaAdjacent.Light(0.25f);
                }
            }
            else
            {
                _uiManager.ShowSelectedTerritoryActions();
            }
            _territorySelected = territory; 
        }
    }

    #region Battles
    public void AttackTerritorySelected()
    {
        AttackTerritory(_territorySelected);
    }
    public void AttackTerritory(Territory territory) //TODO: Dividir en métodos pequeños como AttackPower(Territory territory) / DefensePower(Territory territory)
    {
        if (territory.Owner != _actualCivilization && !_actualCivilization.HasAlreadyAttacked)
        {
            //Cálculo de poder atacante
            List<Territory> allyTerritories = territory.AdjacentTerritoriesList.Where(t => t.Owner == _actualCivilization && !t.IsWater).ToList();// Lo mismo que hacer un foreach e ir filtrando y metiendo en una lista
            _attackPower = 0;
            foreach (Territory ally in allyTerritories)
            {
                //Debug.Log("Territorio aliado: " + ally.name);
                _attackPower++;
                if (ally.Resource == Territory.ResourceType.Food || ally.Resource == Territory.ResourceType.Castle)
                {
                    _attackPower++;
                }
            }
            //Comprobación de que puede atacar al territorio
            if (_attackPower <= 0 || territory.IsWater)
            {
                //Debug.Log("No puedes atacar ese territorio");
            }
            else if (territory.Owner != null)
            {
                //Cálculo de poder defensor
                _defensePower = 1;
                if (territory.Resource == Territory.ResourceType.Food || territory.Resource == Territory.ResourceType.Castle)
                    _defensePower++;
                //Batalla entre civilizaciones
                _territoryUnderAttack = territory;
                StartBattle(_actualCivilization,territory.Owner);
                _actualCivilization.HasAlreadyAttacked = true;
                _audioManager.PlayBattleSFX();
            }
            else
            {
                //Cáclulo del poder defensor
                _defensePower = 1;
                if (territory.Resource != Territory.ResourceType.None)
                    _defensePower++;
                //Batalla contra territorio neutral
                _territoryUnderAttack = territory;
                StartBattle(_actualCivilization, null);
                _actualCivilization.HasAlreadyAttacked = true;
                _audioManager.PlayBattleSFX();
            }
        }
        else
        {
            if (_actualCivilization.HasAlreadyAttacked)
            {
                Debug.Log("Ya has atacado este turno");
            }
            else
            {
                //Debug.Log("No puedes atacar tu propio territorio");
            }
        }
    }
    public void ChooseWarriorOption()
    {
        _uiManager.ShowOption(_attackerTurn,BattleOption.Warrior);
        ChooseBattleOption(BattleOption.Warrior);
    }
    public void ChooseArcherOption()
    {
        _uiManager.ShowOption(_attackerTurn,BattleOption.Archer);
        ChooseBattleOption(BattleOption.Archer);
    }
    public void ChooseKnightOption()
    {
        _uiManager.ShowOption(_attackerTurn,BattleOption.Knight);
        ChooseBattleOption(BattleOption.Knight);
    }
    public void ChooseBattleOption (BattleOption battleOption)
    {
        if (_attackerTurn)
        {
            _attackerBattleOption = battleOption;
            _attackerTurn = false;
            if (_defender != null)
            {
                _uiManager.SetDefenderTurn();
            }
            else
            {
                int elecciónRandom = UnityEngine.Random.Range(0, 3);
                switch (elecciónRandom)
                {
                    case 0:
                        _defenderBattleOption = BattleOption.Warrior;
                        _uiManager.ShowOption(false,BattleOption.Warrior);
                        break;
                    case 1:
                        _defenderBattleOption = BattleOption.Archer;
                        _uiManager.ShowOption(false,BattleOption.Archer);
                        break;
                    case 2:
                        _defenderBattleOption = BattleOption.Knight;
                        _uiManager.ShowOption(false,BattleOption.Knight);
                        break;
                    default:
                        Debug.LogWarning("Error eligiendo opción del defensor");
                        break;
                }
                _uiManager.RevealTurn();
                CheckIfBattleWinner();
            }
        }
        else
        {
            if (_defender != null)
            {
                _defenderBattleOption = battleOption;
                _attackerTurn = true;
                _uiManager.RevealTurn();
                CheckIfBattleWinner();
            }
            else
                Debug.LogWarning("Error, las tribus no deberían recibir turno");
        }
    }
    public void ContinueBattle()
    {
        if (_winner)
        {
            InBattle = false;
        }
        else
        {
            StartBattle(_attacker,_defender);
        }
    }
    #endregion

    #region Construction
    public void ConstructShipRoute() //Planear la construcción de ruta marítima
    {
        _constructionType = Territory.ResourceType.Tree;
        BeginConstruction();
    }
    public void ConstructWall() //Planear la construcción de muro
    {
        _constructionType = Territory.ResourceType.Stone;
        BeginConstruction();
    }
    public void ConstructCastle() //Planear la construcción de castillo
    {
        _constructionType = Territory.ResourceType.Food;
        BeginConstruction();
    }
    public void DestroyWall() // Planear la destrucción de un muro
    {
        _constructionType = Territory.ResourceType.Powder;
        BeginConstruction();
    }
    public void BeginConstruction()
    {
        _constructionTerritory = _territorySelected;
        _territorySelected = null;
        _constructionPhase = 1;
        _uiManager.ShowSelectedTerritoryActions();
        _uiManager.ShowMessage("Selecciona una casilla con el recurso: " + _constructionType + ". (Pulsa C para cancelar la construcción)"); 
    }
    public void CreateWall(Territory territory1, Territory territory2)
    {
        Debug.Log("Se ha construido un muro entre " + territory1.name + " y " + territory2.name);
        territory1.AdjacentTerritoriesList.Remove(territory2);
        territory1.WallAdjacentTerritories.Add(territory2);
        territory2.AdjacentTerritoriesList.Remove(territory1);
        territory2.WallAdjacentTerritories.Add(territory1);
        territory1.InvokeOnWallBuilt();
        territory2.InvokeOnWallBuilt();
    }
    #endregion
    public void NextTurn()
    {
        if(ActionInProgress)
        {
            Debug.Log("Termina la acción en curso para poder pasar de turno");
        }
        else
        {
            if (_actualCivilization == null)
            {
                _actualCivilization = _civilizations[0];
                _uiManager.UpdateNextTurnColor(_actualCivilization.CivilizationColor);
                _actualCivilization.HasAlreadyAttacked = false;
                SelectTerritory(null);
            }
            else
            {
                _actualCivilization.Turn++;
                List<Civilization> aliveCivilizations = _civilizations.Where(c => c.IsAlive).ToList();
                GameTurn = aliveCivilizations.Min(c => c.Turn);
                _uiManager.UpdateYear(GameTurn);
                CheckIfGameWinner();

                int previousIndex = System.Array.IndexOf(_civilizations, _actualCivilization);
                for (int i = 1; i < _civilizations.Length; i++)
                {
                    int nextIndex = (previousIndex + i) % _civilizations.Length;

                    if (_civilizations[nextIndex].IsAlive)
                    {
                        _actualCivilization = _civilizations[nextIndex];
                        _uiManager.UpdateNextTurnColor(_actualCivilization.CivilizationColor);
                        _actualCivilization.HasAlreadyAttacked = false;
                        SelectTerritory(null);
                        return;
                    }
                }
                Debug.LogError("No hay civilizaciones vivas");
                ExitGame();

            }
        }
    }
    public int AddNewTerritory(Territory territory, out int index)
    {
        _gameTerritories.Add(territory);
        return index = _gameTerritories.IndexOf(territory);
    }
    public void ExitGame()
    {
        SceneManager.LoadScene("MainMenuScene");
    }
    #endregion

    #region Private Methods
    private void ConstructionAction(Territory territory)
    {
        if (_constructionPhase == 1 && territory.Resource == _constructionType && territory.Owner == _actualCivilization) // Fase 1: Selección del territorio con el recurso
        {
            _resourceTerritory = territory;
            if(_constructionType == Territory.ResourceType.Stone || _constructionType == Territory.ResourceType.Tree) // Necesitan la selección de un segundo territorio para construir
            {
                _constructionPhase++;
                _uiManager.ShowMessage("Selecciona el territorio aliado desde el que quieras realizar la construcción. (Pulsa C para cancelarla)");
            }
            else if (_constructionType == Territory.ResourceType.Powder)
            {
                _constructionPhase++;
                _uiManager.ShowMessage("Selecciona el territorio separado por el muro que deseas destruir. (Pulsa C para cancelarlo)");
            }
            else
            {
                if (_constructionType == Territory.ResourceType.Food)
                {
                    _constructionTerritory.Resource = Territory.ResourceType.Castle;
                    _constructionTerritory.SetTerritoryIcon();
                    _resourceTerritory.Resource = Territory.ResourceType.None;
                    _resourceTerritory.SetTerritoryIcon();
                    _constructionPhase = 0;
                    _uiManager.HideMessage();
                    _audioManager.PlayConstructionSFX();
                }
            }
        }
        else if (_constructionPhase == 2) //Fase 2: Selección del territorio desde el que se va a construir
        {
            if (_constructionType == Territory.ResourceType.Tree && territory.Owner == _actualCivilization && !_constructionTerritory.AdjacentTerritoriesList.Contains(territory))
            {
                List<Territory> seaAdjacentTerritories = territory.AdjacentTerritoriesList.Where(t => t.IsWater).ToList();// Lo mismo que hacer un foreach e ir filtrando y metiendo en una lista
                foreach (Territory seaTerritory in seaAdjacentTerritories)
                {
                    if (_constructionTerritory.AdjacentTerritoriesList.Contains(seaTerritory))
                    {
                        _constructionTerritory.AdjacentTerritoriesList.Add(territory); //TODO: Mostrar en el juego la ruta marítima construida
                        _constructionTerritory.ShipRouteAdjacentTerritories.Add(territory);
                        territory.AdjacentTerritoriesList.Add(_constructionTerritory);
                        territory.ShipRouteAdjacentTerritories.Add(_constructionTerritory);
                        _resourceTerritory.Resource = Territory.ResourceType.None;
                        _resourceTerritory.SetTerritoryIcon();
                        _constructionPhase = 0;
                        _uiManager.HideMessage();
                        _audioManager.PlayConstructionSFX();
                        break;
                    }
                }
            }
            else if (_constructionType == Territory.ResourceType.Stone && territory.Owner == _actualCivilization)
            {
                List<Territory> landAdjacentTerritories = territory.AdjacentTerritoriesList.Where(t => !t.IsWater && !t.ShipRouteAdjacentTerritories.Contains(territory)).ToList();// Lo mismo que hacer un foreach e ir filtrando y metiendo en una lista
                foreach (Territory landTerritory in landAdjacentTerritories)
                {
                    if (landTerritory == _constructionTerritory)
                    {
                        CreateWall(territory, _constructionTerritory);
                        _resourceTerritory.Resource = Territory.ResourceType.None;
                        _resourceTerritory.SetTerritoryIcon();
                        _constructionPhase = 0;
                        _constructionTerritory = null;
                        _uiManager.HideMessage();
                        _audioManager.PlayConstructionSFX();
                        break;
                    }
                }
            }
            else if (_constructionType == Territory.ResourceType.Powder)
            {
                foreach (Territory wallAdjacentTerritory in territory.WallAdjacentTerritories)
                {
                    if (wallAdjacentTerritory == _constructionTerritory)
                    {
                        _constructionTerritory.AdjacentTerritoriesList.Add(territory);
                        _constructionTerritory.WallAdjacentTerritories.Remove(territory);
                        territory.AdjacentTerritoriesList.Add(_constructionTerritory);
                        territory.WallAdjacentTerritories.Remove(_constructionTerritory);
                        territory.InvokeOnWallBuilt();
                        _constructionTerritory.InvokeOnWallBuilt();
                        _resourceTerritory.Resource = Territory.ResourceType.None;
                        _resourceTerritory.SetTerritoryIcon();
                        _constructionPhase = 0;
                        _constructionTerritory = null;
                        _uiManager.HideMessage();
                        _audioManager.PlayDestructionSFX();
                        break;
                    }
                }
            }
        }
    }
    #region Territory Actions
    private bool CanAttack(Territory territory)
    {
        if (territory.Owner != _actualCivilization && !_actualCivilization.HasAlreadyAttacked)
        {
            //Cálculo de poder atacante
            List<Territory> allyTerritories = territory.AdjacentTerritoriesList.Where(t => t.Owner == _actualCivilization && !t.IsWater).ToList();// Lo mismo que hacer un foreach e ir filtrando y metiendo en una lista
            _attackPower = 0;
            foreach (Territory ally in allyTerritories)
            {
                //Debug.Log("Territorio aliado: " + ally.name);
                _attackPower++;
                if (ally.Resource == Territory.ResourceType.Food || ally.Resource == Territory.ResourceType.Castle)
                {
                    _attackPower++;
                }
            }
            //Comprobación de que puede atacar al territorio
            if (_attackPower <= 0 || territory.IsWater)
            {
                //Debug.Log("No puedes atacar ese territorio");
            }
            else
            {
                return true;
            }
        }
        return false;
    }
    private bool CanShipRoute(Territory territory)
    {
        if (_actualCivilization.ResourceCount(Territory.ResourceType.Tree) > 0)
        {
            List<Territory> seaAdjacentTerritories = territory.AdjacentTerritoriesList.Where(t => t.IsWater).ToList();// Lo mismo que hacer un foreach e ir filtrando y metiendo en una lista
            foreach (Territory seaTerritory in seaAdjacentTerritories)
            {
                List<Territory> allyTerritories = seaTerritory.AdjacentTerritoriesList.Where(t => t.Owner == _actualCivilization && !t.IsWater && !t.AdjacentTerritoriesList.Contains(territory) && !territory.AdjacentTerritoriesList.Contains(t)).ToList();// Lo mismo que hacer un foreach e ir filtrando y metiendo en una lista
                if (allyTerritories.Count > 0)
                {
                    return true;
                }
            }
        }
        return false;
    }
    private bool CanWall(Territory territory)
    {
        if (_actualCivilization.ResourceCount(Territory.ResourceType.Stone) > 0)
        {
            List<Territory> landAdjacentTerritories = territory.AdjacentTerritoriesList.Where(t => !t.IsWater && !t.ShipRouteAdjacentTerritories.Contains(territory)).ToList();// Lo mismo que hacer un foreach e ir filtrando y metiendo en una lista
            foreach (Territory landTerritory in landAdjacentTerritories)
            {
                if (landTerritory.Owner == _actualCivilization)
                {
                    return true;
                }
            }
        }
        return false;
    }
    
    private bool CanCastle(Territory territory)
    {
        if (_actualCivilization.ResourceCount(Territory.ResourceType.Food) > 0)
        {
            if (territory.Owner == _actualCivilization && territory.Resource == Territory.ResourceType.None)
            {
                return true;
            }
        }
        return false;
    }
    private bool CanDestroyWall(Territory territory)
    {
        if (_actualCivilization.ResourceCount(Territory.ResourceType.Powder) > 0)
        {
            if (territory.Owner == _actualCivilization && territory.WallAdjacentTerritories.Count()>0)
            {
                return true;
            }
        }
        return false;
    }
    #endregion
    private void StartBattle(Civilization attacker, Civilization defender)
    {
        InBattle = true;
        _attacker = attacker;
        _defender = defender;
        _uiManager.SetBattleScenario(_attacker, _attackPower, _defender, _defensePower);
        _attackerTurn = true;
        _uiManager.SetAttackerTurn();
        
        /*
        if(defender!=null)
            Debug.Log("Comienza la batalla por " + _territoryUnderAttack + ". " + _attacker.name + "("+_attackPower+" de poder) vs " + _defender.name+"("+_defensePower+" de poder).");
        else
            Debug.Log("Comienza la batalla por " + _territoryUnderAttack + ". " + _attacker.name + "("+_attackPower+" de poder) vs Tribus("+_defensePower+" de poder).");
        */

    }
    private void SetCivilizations()  
    {
        if (GameDetails.Updated)
        {
            _civilizations = GameDetails.CivilizationList.ToArray();
            int i = 0;
            foreach (Civilization originalCivilization in _civilizations)
            {
                _civilizations[i] = Instantiate(_civilizationGOPrefab, transform).GetComponent<Civilization>();
                Civilization civilization = _civilizations[i];
                civilization.CreateCivilization(originalCivilization.CivilizationName, originalCivilization.CivilizationColor);
                Territory territory;
                civilization.CaptureTerritory(GetCapitalTerritory(out territory));
                territory.IsCapital = true;
                territory.SetTerritoryIcon();

                civilization.OnDeath += () => { Debug.Log(civilization.CivilizationName + " ha sido derrotada"); };
                civilization.OnDeath += CheckIfGameWinner;
                //TODO: Lógica de derrota de civilización
                i++;
            }
        }
        else //TODO: Quitarlo cuando termine el testing
        {
            int defaultCivs = 4;
            _civilizations = new Civilization[defaultCivs];
            for(int i =0; i<defaultCivs; i++)
            {
                _civilizations[i] = Instantiate(_civilizationGOPrefab, transform).GetComponent<Civilization>();
                Territory territory = null;
                switch (i)
                {
                    case 0: _civilizations[i].CreateCivilization(null, Color.red);
                            _civilizations[i].CaptureTerritory(GetCapitalTerritory(out territory));
                            territory.IsCapital = true;
                            territory.SetTerritoryIcon();
                            _civilizations[i].OnDeath += CheckIfGameWinner;
                        break;
                    case 1: _civilizations[i].CreateCivilization(null, Color.blue);
                            _civilizations[i].CaptureTerritory(GetCapitalTerritory(out territory));
                            territory.IsCapital = true;
                            territory.SetTerritoryIcon();
                            _civilizations[i].OnDeath += CheckIfGameWinner;
                        break;
                    case 2: _civilizations[i].CreateCivilization(null, Color.green);
                            _civilizations[i].CaptureTerritory(GetCapitalTerritory(out territory));
                            territory.IsCapital = true;
                            territory.SetTerritoryIcon();
                            _civilizations[i].OnDeath += CheckIfGameWinner;
                        break;
                    case 3: _civilizations[i].CreateCivilization(null, Color.yellow);
                            _civilizations[i].CaptureTerritory(GetCapitalTerritory(out territory));
                            territory.IsCapital = true;
                            territory.SetTerritoryIcon();
                            _civilizations[i].OnDeath += CheckIfGameWinner;
                        break;
                    case 4: _civilizations[i].CreateCivilization(null, Color.cyan);
                            _civilizations[i].CaptureTerritory(GetCapitalTerritory(out territory));
                            territory.IsCapital = true;
                            territory.SetTerritoryIcon();
                            _civilizations[i].OnDeath += CheckIfGameWinner;
                        break;
                    case 5: _civilizations[i].CreateCivilization(null, Color.magenta);
                            _civilizations[i].CaptureTerritory(GetCapitalTerritory(out territory));
                            territory.IsCapital = true;
                            territory.SetTerritoryIcon();
                            _civilizations[i].OnDeath += CheckIfGameWinner;
                        break;
                    case 6: _civilizations[i].CreateCivilization(null, Color.grey);
                            _civilizations[i].CaptureTerritory(GetCapitalTerritory(out territory));
                            territory.IsCapital = true;
                            territory.SetTerritoryIcon();
                            _civilizations[i].OnDeath += CheckIfGameWinner;
                        break;
                    default: Debug.LogError("No se pueden crear tantas nuevas civilizaciones");
                        break;
                }

            }
        }
    }
    private Territory GetCapitalTerritory(out Territory territory)
    {
        List<Territory> availableTerritories = _gameTerritories.Where(t => t.Owner == null && !t.IsWater && t.Resource == 0).ToList();// Lo mismo que hacer un foreach e ir filtrando y metiendo en una lista
        if (availableTerritories.Count == 0)
        {
            Debug.LogError("No quedan territorios disponibles para crear esta civilización.");
            ExitGame();
        }
        //int highestQuality = availableTerritories.Max(t => t.SpawnQuality()); // Lo mismo que hacer un foreach e ir buscando el mayor valor
        List<Territory> bestTerritories = availableTerritories.Where(t => t.SpawnQuality() >= _capitalQuality).ToList(); // Lo mismo que hacer un foreach e ir filtrando y metiendo en una lista
        return territory = bestTerritories[UnityEngine.Random.Range(0, bestTerritories.Count)];
    }
    private void MoveMap()
    {
        Transform map = _mapGO.transform;
        map.Translate(Input.GetAxis("Horizontal") * _movementSpeed, Input.GetAxis("Vertical") * _movementSpeed, 0);
        //Límites de movimiento del mapa
        float limitX = _movementLimitX * map.localScale.x;
        float limitY = _movementLimitY * map.localScale.y;
        if (map.position.x > limitX)
            map.position = new Vector3(limitX, map.position.y, map.position.z);
        else if (map.position.x < -limitX)
            map.position = new Vector3(-limitX, map.position.y, map.position.z);
        if (map.position.y > limitY)
            map.position = new Vector3(map.position.x, limitY, map.position.z);
        else if (map.position.y < -limitY)
            map.position = new Vector3(map.position.x,-limitY, map.position.z);

        
        if (Input.mouseScrollDelta.y != 0)
            map.localScale += Vector3.one * Input.mouseScrollDelta.y * _scaleSpeed;
        //Límites de la escala
        if (map.localScale.x < _scaleLimitMinimum) // La escala en x e y será siempre la misma
            map.localScale = _scaleLimitMinimum*Vector3.one;
        else if (map.localScale.x > _scaleLimitMaximum)
            map.localScale = _scaleLimitMaximum*Vector3.one;
    }
    private void CheckIfBattleWinner()
    {
        if(_attackerBattleOption == _defenderBattleOption)
        {
            _uiManager.ShowContinueButton();
        }
        else if (_attackerBattleOption == BattleOption.Warrior)
        {
            if(_defenderBattleOption == BattleOption.Knight)
            {
                //El defensor pierde la ronda
                _defensePower--;
                _uiManager.ShowContinueButton();
            }
            else
            {
                //El defensor gana la ronda
                _attackPower--;
                _uiManager.ShowContinueButton();
            }
        }
        else if (_attackerBattleOption == BattleOption.Archer)
        {
            if (_defenderBattleOption == BattleOption.Warrior)
            {
                //El defensor pierde la ronda
                _defensePower--;
                _uiManager.ShowContinueButton();
            }
            else
            {
                //El defensor gana la ronda
                _attackPower--;
                _uiManager.ShowContinueButton();
            }
        }
        else
        {
            if (_defenderBattleOption == BattleOption.Archer)
            {
                //El defensor pierde la ronda
                _defensePower--;
                _uiManager.ShowContinueButton();
            }
            else
            {
                //El defensor gana la ronda
                _attackPower--;
                _uiManager.ShowContinueButton();
            }
        }
        if (_attackPower<=0)
        {
            //El defensor gana la batalla
            if (_defender != null)
            {
                List<Territory> allyTerritories = _territoryUnderAttack.AdjacentTerritoriesList.Where(t => t.Owner == _actualCivilization && !t.IsWater).ToList();// Lo mismo que hacer un foreach e ir filtrando y metiendo en una lista
                Territory territoryToLose = allyTerritories[UnityEngine.Random.Range(0, allyTerritories.Count)];
                _defender.CaptureTerritory(territoryToLose);
            }
            _winner = true;
            _territoryUnderAttack=null;
        }
        else if (_defensePower<=0)
        {
            //El atacante gana la batalla
            _winner = true;
            _attacker.CaptureTerritory(_territoryUnderAttack);
            _territoryUnderAttack=null;
        }
        else
        {
            //Se produce otra ronda
            _winner=false;
        }
        _uiManager.UpdateBattleScenario(_attackPower, _defensePower);
        //Debug.Log("Poder atacante: " + _attackPower + ", Poder defensor: " + _defensePower);
    }
    private void CheckIfGameWinner()
    {
        List<Civilization> aliveCivilizations = _civilizations.Where(c => c.IsAlive).ToList(); //Lo mismo que hacer un foreach e ir filtrando y metiendo en una lista
        switch (GameDetails.GameMode)
        {
            case GameDetails.GameModes.Capitals: 
                List<Civilization> aliveCivilizationsWithCapital = aliveCivilizations.Where(c => c.Territories.Any(t => t.IsCapital)).ToList(); //Lo mismo que hacer un foreach e ir filtrando y metiendo en una lista
                if (aliveCivilizationsWithCapital.Count <= 1)
                {
                    _gameEnded = true;
                    _uiManager.ShowGameEndedPanel(true, "Victoria para la civilización " + aliveCivilizationsWithCapital[0].CivilizationName + ".", "Su capital ha sobrevivido a grandes amenazas y ha convertido a su nación en legendaria.");
                }
                else if (GameTurn >= GameDetails.MaxTurns)
                {
                    _gameEnded = true;
                    _uiManager.ShowGameEndedPanel(true, "Empate entre las civilizaciones: " + string.Join(", ", aliveCivilizationsWithCapital.Select(c => c.CivilizationName)) + ".", "Sus capitales han sobrevivido a grandes amenazas y han convertido a su nación en legendaria.");
                }
                break;
            case GameDetails.GameModes.LastStanding: 
                if (aliveCivilizations.Count <= 1)
                {
                    _gameEnded = true;
                    _uiManager.ShowGameEndedPanel(true, "Victoria para la civilización " + aliveCivilizations[0].CivilizationName + ".", "Ha conquistado a todos sus rivales y será recordada como la más grande.");
                }
                else if (GameTurn >= GameDetails.MaxTurns)
                {
                    _gameEnded = true;
                    _uiManager.ShowGameEndedPanel(true, "Empate entre las civilizaciones: " + string.Join(", ", aliveCivilizations.Select(c => c.CivilizationName)) + ".", "Han defendido sus territorios de manera implacable para pasar a la historia.");
                }
                break;
            case GameDetails.GameModes.Expansion:
                if(GameTurn >= GameDetails.MaxTurns)
                {
                    int maxTerritories = aliveCivilizations.Max(c => c.Territories.Count); //Lo mismo que hacer un foreach e ir buscando el mayor valor
                    List<Civilization> winningCivilizations = aliveCivilizations.Where(c => c.Territories.Count == maxTerritories).ToList(); //Lo mismo que hacer un foreach e ir filtrando y metiendo en una lista
                    if (winningCivilizations.Count > 1)
                    {   
                        _gameEnded = true;
                        _uiManager.ShowGameEndedPanel(true, "Empate entre las civilizaciones: " + string.Join(", ", winningCivilizations.Select(c => c.CivilizationName)) + ".", "La lucha entre estas naciones y sus amplios territorios serán recordados por siempre.");
                    }
                    else
                    {
                        _gameEnded = true;
                        _uiManager.ShowGameEndedPanel(true, "Victoria para la civilización " + winningCivilizations[0].CivilizationName + ".", "Su gran expansión ha dejado una marca eterna en la historia.");
                    }
                }
                break;
            case GameDetails.GameModes.FreeMode:
                if (GameTurn >= GameDetails.MaxTurns)
                {
                    if (aliveCivilizations.Count <= 1)
                    {
                        _gameEnded = true;
                        _uiManager.ShowGameEndedPanel(true, "Victoria para la civilización " + aliveCivilizations[0].CivilizationName + ".", "Ha conquistado a todos sus rivales, y será recordada como la más grande.");
                    }
                    else
                    {
                        _gameEnded = true;
                        _uiManager.ShowGameEndedPanel(true, "El juego ha terminado. Las civilizaciones supervivientes son: " + string.Join(", ", aliveCivilizations.Select(c => c.CivilizationName)) + ".", "La historia de estas naciones y sus territorios será recordada por siempre.");
                    }
                }
                break;

        }
    }
    #endregion
}

