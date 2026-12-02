using UnityEngine;

public class Wall : MonoBehaviour
{
    [SerializeField] private Territory _territory1;
    [SerializeField] private Territory _territory2;
    [SerializeField] private SpriteRenderer _spriteRenderer;
    void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        if (_territory1 == null || _territory2 == null)
            Debug.LogError("Territorios no assignados en Wall script.");
        else
        {
            _territory1.OnWallBuilt += CheckIfShowWall;
            _territory2.OnWallBuilt += CheckIfShowWall;
        }
        _spriteRenderer.enabled = false; // Oculta el muro al inicio
    }
    void Update()
    {
        
    }
    private void CheckIfShowWall()
    {
        if(_territory1.WallAdjacentTerritories.Contains(_territory2) && _territory2.WallAdjacentTerritories.Contains(_territory1))
        {
            _spriteRenderer.enabled = true;
        }
        else
        {
            _spriteRenderer.enabled = false; 
        }
    }
}
