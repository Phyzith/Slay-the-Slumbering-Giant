using UnityEngine;
using DG.Tweening;
 
public class AudioManager : MonoBehaviour
{
    [Header("Managers")]
    [SerializeField] private PlayerController playerController;

    [Header("Audio Source")]
    public AudioSource audioSource;
    public AudioSource musicSource;
 
    [Header("Sound Effects")]
    public static AudioClip clickOn;
    public static AudioClip clickOff;
    public static AudioClip ribbonOn;
    public static AudioClip ribbonOff;
    public static AudioClip turnPage;
 
    [Header("Audio Settings")]
    public float musicVolume = 0.3f;
 
    private const float FADE_TIME = 0.5f;
    private string currMusicName;
 
    void Start()
    {
        musicSource.volume = musicVolume;
        SetBackgroundMusic("TheWaterRemains");
 
        clickOn   = Resources.Load<AudioClip>("Audio/ClickOn");
        turnPage  = Resources.Load<AudioClip>("Audio/TurnPage");
        clickOff  = Resources.Load<AudioClip>("Audio/ClickOff");
        ribbonOn  = Resources.Load<AudioClip>("Audio/Cloth1");
        ribbonOff = Resources.Load<AudioClip>("Audio/Cloth2");
    }
 
    // stops any fade still running when this scene unloads,
    // so DOTween never touches a destroyed AudioSource
    void OnDestroy()
    {
        if (musicSource != null) musicSource.DOKill();
        if (audioSource != null) audioSource.DOKill();
    }
 
// -- SOUND EFFECTS --------------------
 
    public void PlayAudio(string audioName, float volume)
    {
        if (audioSource == null) return;
 
        AudioClip clip = Resources.Load<AudioClip>($"Audio/{audioName}");
        if (clip == null)
        {
            Debug.LogWarning($"Missing audio clip: Audio/{audioName}");
            return;
        }
 
        audioSource.volume = volume;
        audioSource.PlayOneShot(clip);
    }
 
    public void PlayAudio(string audioName)
    {
        PlayAudio(audioName, 1f);
    }
 
    public void PlayAudio(string[] audioList)
    {
        if (audioList == null || audioList.Length == 0) return;
 
        PlayAudio(audioList[Random.Range(0, audioList.Length)], 1f);
    }
 
    public void PlayButtonClick()
    {
        PlayAudio("ClickOn");
    }
 
    public void PlayTurnPage()
    {
        PlayAudio("TurnPage");
    }
 
// -- MUSIC --------------------
 
    public void SetBackgroundMusic(string songName)
    {
        if (songName == currMusicName) {return;}
        currMusicName = songName;

        float FADE_TIME = 0.5f;

        musicSource.DOFade(0f, FADE_TIME).OnComplete(() => {
            musicSource.clip = Resources.Load<AudioClip>($"Audio/{songName}");
            musicSource.Play();
            musicSource.DOFade(musicVolume, FADE_TIME);
        });
    }
 
    public void SetMusicWithHex(string hexType)
    {
        switch(hexType)
        {
            case string h when h == playerController.currentHexType:
            case string hh when hh == playerController.currentHexType + "_H":
                Debug.Log("Its the same hex bozo");
                break;
            case "PlainsHex":
            case "PathHex":
            case "PlainsHex_H":
            case "PathHex_H":
                string musicName = "DawnOfTheLongRoad";
                SetBackgroundMusic(musicName);
                currMusicName = musicName;
                break;
            case "ForestHex":
            case "ForestHex_H":
                musicName = "MayYouHave";
                SetBackgroundMusic(musicName);
                currMusicName = musicName;
                break;
            case "SeaHex":
            case "SeaHex_H":
                musicName = "ACelticBlessing";
                SetBackgroundMusic(musicName);
                currMusicName = musicName;
                break;
            default:
                musicName = "DawnOfTheLongRoad";
                SetBackgroundMusic(musicName);
                currMusicName = musicName;
                break;
        }
    }
}
