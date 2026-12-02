using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class Territory : MonoBehaviour
{
    #region Properties
    public Civilization Owner
    {
        get
        {
            return _owner;
        }
        set
        {
            if (!IsWater)
            {
                _owner = value;
                gameObject.GetComponent<SpriteRenderer>().color = _owner.CivilizationColor;
            }
        }
    }
    public int TerritoryIndex;
    public bool IsWater;
    public bool IsCapital;
    public ResourceType Resource;
    public List<Territory> AdjacentTerritoriesList;
    public List<Territory> ShipRouteAdjacentTerritories;
    public List<Territory> WallAdjacentTerritories;
    public event Action OnWallBuilt;
    public enum ResourceType
    {
        None,
        Tree,
        Stone,
        Food,
        Powder,
        Castle
    }
    #endregion
    #region Fields
    private Civilization _owner;
    private SpriteRenderer _resourceIcon;
    private Light2D _light2D;
    #endregion
    #region Unity Callbacks
    void Awake()
    {
        TerritoryIndex = GameManager.Instance.AddNewTerritory(this, out int index);
        name = "Territory_" + index;
        _light2D = GetComponentInChildren<Light2D>();
        _light2D.lightCookieSprite = GetComponent<SpriteRenderer>().sprite;
        _light2D.intensity = 0;
        if (IsWater)
        {
           Resource = ResourceType.None;
           Owner = null; //TODO: Asegurarse de que no se pueda asignar un propietario a un territorio de agua
           transform.position += Vector3.forward; // Mover el territorio de agua hacia atrás en la escena para que no se superponga con los territorios de tierra
        }
        else
        {
            _resourceIcon = transform.GetChild(0).GetComponent<SpriteRenderer>();
            _resourceIcon.enabled = false; 
            int resource = UnityEngine.Random.Range(0, 20); //TODO: Modificar la aleatoriedad en función del número de jugadores
            switch (resource)
            {
                case 0: Resource = ResourceType.Tree; 
                    break;
                case 1: Resource = ResourceType.Tree;
                    break;
                case 2: Resource = ResourceType.Stone;
                    break;
                case 3: Resource = ResourceType.Stone;
                    break;
                case 4: Resource = ResourceType.Food;
                    break;
                case 5: Resource = ResourceType.Powder;
                    break;
                default: Resource = ResourceType.None;
                    break;
            }
            SetTerritoryIcon();
        }

    }
    void Start()
    {
        if (!IsWater)
        {
            foreach (Territory adjacent in AdjacentTerritoriesList)
            {
                if (!adjacent.IsWater)
                {
                    int random = UnityEngine.Random.Range(0, 8); //TODO: Modificar la aleatoriedad en función del número de jugadores
                    if (random == 0)
                    {
                        GameManager.Instance.CreateWall(this, adjacent);
                        return;
                    }
                }
            }
        }
    }
    void Update()
    {

    }
    #endregion
    #region Public Methods
    public int SpawnQuality()
    {
        //Comprobando la calidad del territorio para spawnear la capital
        int spawnQuality = 0;
        foreach (Territory adjacent in AdjacentTerritoriesList)
        {
            if (adjacent.IsWater)
            {

            }
            else if (adjacent.Owner != null)
            {
                spawnQuality -= 5;
            }
            else
            {
                spawnQuality++;
                if (adjacent.AdjacentTerritoriesList.Count > 4)
                {
                    spawnQuality++;
                }
                //TODO: Agregar más condiciones para determinar la calidad del territorio, como la presencia de recursos.
            }
        }
        return spawnQuality;
    }
    public void SetTerritoryIcon()
    {
        if (!IsCapital)
        {
            switch (Resource)
            {
                case ResourceType.None:
                    _resourceIcon.enabled = false;
                    break;
                case ResourceType.Tree:
                    _resourceIcon.sprite = GameManager.Instance.TreeIcon;
                    _resourceIcon.enabled = true;
                    break;
                case ResourceType.Stone:
                    _resourceIcon.sprite = GameManager.Instance.StoneIcon;
                    _resourceIcon.enabled = true;
                    break;
                case ResourceType.Food:
                    _resourceIcon.sprite = GameManager.Instance.FoodIcon;
                    _resourceIcon.enabled = true;
                    break;
                case ResourceType.Powder:
                    _resourceIcon.sprite = GameManager.Instance.PowderIcon;
                    _resourceIcon.enabled = true;
                    break;
                case ResourceType.Castle:
                    _resourceIcon.sprite = GameManager.Instance.CastleIcon;
                    _resourceIcon.enabled = true;
                    break;
                default:
                    Debug.LogWarning("Tipo de recurso no reconocido: " + Resource);
                    break;
            }
        }
        else
        {
            if(Resource == ResourceType.Castle)
                _resourceIcon.sprite = GameManager.Instance.CapitalCastleIcon;
            else
                _resourceIcon.sprite = GameManager.Instance.CapitalIcon;
            _resourceIcon.enabled = true;
        }
    }
    public void InvokeOnWallBuilt()
    {
        OnWallBuilt?.Invoke();
    }
    public void Light(float intensity)
    {
        if (!IsWater)
        {
            _light2D.intensity = intensity;
        }
    }
    #endregion
    #region Private Methods
    private void OnMouseDown()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            // El click ocurrió sobre un elemento de la UI, no hacer nada
        }
        else
        {
            GameManager.Instance.SelectTerritory(this);
        }
    }
    #endregion
}
