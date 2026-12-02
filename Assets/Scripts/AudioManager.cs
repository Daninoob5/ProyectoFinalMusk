using UnityEngine;

public class AudioManager : MonoBehaviour
{
    #region Properties
    #endregion

    #region Fields

    [Header("Music")]
    [SerializeField] private AudioSource _gameMusic;
    [SerializeField] private AudioSource _battleMusic;
    [Header("SFX")]
    [SerializeField] private AudioSource _constructionSFX;
    [SerializeField] private AudioSource _destructionSFX;
    [SerializeField] private AudioSource _battleSFX;

    #endregion

    #region UnityCallbacks
    void Start()
    {
        _gameMusic.Play();
        _battleMusic.Play();
        PlayGameMusic();
    }
    #endregion

    #region PublicMethods
    public void PlayGameMusic()
    {
        _gameMusic.volume = 1;
        _battleMusic.volume = 0;
    }
    public void PlayBattleMusic()
    {
        _gameMusic.volume = 0;
        _battleMusic.volume = 1;
    }
    public void PlayConstructionSFX()
    {
        _constructionSFX.Play();
    }
    public void PlayDestructionSFX()
    {
        _destructionSFX.Play();
    }
    public void PlayBattleSFX()
    {
        _battleSFX.Play();
    }
    #endregion

    #region PrivateMethods
    #endregion
}
