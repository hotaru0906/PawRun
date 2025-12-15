using UnityEngine;
using UnityEngine.Playables;

public class EndingController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private LogoSceneTransition logoTransition;
    [SerializeField] private PlayableDirector endingCutscene;
    [SerializeField] private GameObject gameplayUI; // UI cần tắt
    private void Start()
    {
        // Đăng ký callback khi logo transition xong
        if (logoTransition != null)
        {
            logoTransition.OnLogoTransitionOnlyComplete += PlayEndingCutscene;
        }
        
    }
    
    public void StartEndingSequence()
    {
        // Tắt UI
        if (gameplayUI != null)
        {
            gameplayUI.SetActive(false);
        }
        
        // Chạy logo transition
        if (logoTransition != null)
        {
            logoTransition.DoLogoTransitionOnly();
        }
    }
    
    private void PlayEndingCutscene()
    {
        // Chạy ending cutscene sau khi logo transition xong
        if (endingCutscene != null)
        {
            endingCutscene.Play();
            Debug.Log("Ending cutscene started!");
        }
    }
    
    public void PlaySound(string soundName)
    {
        if (SoundController.Instance != null)
        {
            SoundController.Instance.PlaySFX(soundName);
        }
    }
    
    private void OnDestroy()
    {
        // Hủy đăng ký callback
        if (logoTransition != null)
        {
            logoTransition.OnLogoTransitionOnlyComplete -= PlayEndingCutscene;
        }
    }
}
