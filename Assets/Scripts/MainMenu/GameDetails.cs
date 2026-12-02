using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public static class GameDetails
{
    public static bool Updated = false;
    public static List<Civilization> CivilizationList = new List<Civilization>();
    public static int MaxTurns;
    public enum GameModes
    {
        Capitals,
        Expansion,
        LastStanding,
        FreeMode
    }
    public static GameModes GameMode;
}
