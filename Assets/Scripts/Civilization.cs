using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

public class Civilization : MonoBehaviour
{
    #region Properties
    public int Turn;
    public bool HasAlreadyAttacked;
    public bool IsAlive { get;  private set; }
    public event Action OnDeath;
    public string CivilizationName;
    public Color CivilizationColor;
    public List<Territory> Territories = new();
    #endregion
    #region Fields
    #endregion
    #region Unity Callbacks
    void Start()
    {
        OnDeath += () => { IsAlive = false;};
        IsAlive = true;
        HasAlreadyAttacked = false;
    }
    void Update()
    {

    }
    #endregion
    #region Public Methods
    public void CreateCivilization(string name, Color color) //Falla si no hay un color asignado
    {

        if (name==null || name == "") //Si no se ha introducido un nombre al inicio
        {
            string newName = null;
            if (color == Color.red)
                newName = "Rojo";
            else if (color == Color.blue)
                newName = "Azul";
            else if (color == Color.green)
                newName = "Verde";
            else if (color == Color.yellow)
                newName = "Amarillo";
            else if (color == Color.cyan)
                newName = "Cian";
            else if (color == Color.magenta)
                newName = "Magenta";
            else if (color == new Color(1f, 0.5f, 0f))
                newName = "Naranja";
            gameObject.name = newName;
            CivilizationName = newName;
            CivilizationColor = color;
        }
        else
        {
            gameObject.name = name;
            CivilizationName = name;
            CivilizationColor = color;
        }
    }
    public int ResourceCount(Territory.ResourceType resourceType)
    {
        int count = 0;
        foreach (var territory in Territories)
        {
            if (territory.Resource == resourceType)
            {
                count++;
            }
        }
        return count;
    }
    public void CaptureTerritory(Territory territory)
    {
        if (!territory.IsWater)
        {
            if(territory.Owner != null)
            {
                territory.Owner.Territories.Remove(territory);
                if (territory.IsCapital)
                {
                    territory.IsCapital = false;
                    territory.SetTerritoryIcon();
                }
                if (territory.Owner.Territories.Count == 0)
                {
                    territory.Owner.OnDeath?.Invoke();
                }
            }
            territory.Owner = this;
            Territories.Add(territory);
        }
        else
        {
            Debug.Log("No puedes capturar un territorio de agua");
        }
    }
    #endregion
    #region Private Methods
    #endregion
}
