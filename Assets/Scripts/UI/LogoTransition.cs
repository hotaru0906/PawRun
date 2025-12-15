using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections;

public class LogoSceneTransition : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CanvasGroup transitionCanvasGroup;
    [SerializeField] private Image logoImage;

    [Header("Settings")]
    [SerializeField] private float scaleUp = 10f;
    [SerializeField] public float transitionDuration = 1.5f;
    [SerializeField] public float reverseTransitionDuration = 1.5f;
    [SerializeField] public bool autoPlayReverseOnStart = false;

    [Header("Model Camera")]
    [SerializeField] private Camera modelCamera;
    [SerializeField] private string sceneWithModelCamera = "MainMenu"; // Tên scene có camera model
    
    // Callbacks
    public System.Action OnReverseTransitionComplete;
    public System.Action OnLogoTransitionOnlyComplete; // Callback mới cho ending

    private void Awake()
    {
        if (transitionCanvasGroup == null || logoImage == null) return;

        if (modelCamera != null)
        {
            modelCamera.enabled = false;
        }
        transitionCanvasGroup.alpha = 0f;
        transitionCanvasGroup.interactable = false;
        transitionCanvasGroup.blocksRaycasts = false;
        logoImage.transform.localScale = new Vector3(scaleUp, scaleUp, scaleUp);
    }

    private void Start()
    {
        if (autoPlayReverseOnStart && AreReferencesValid())
        {
            StartCoroutine(DoReverseLogoTransition());
        }
    }

    private bool AreReferencesValid()
    {
        return transitionCanvasGroup != null && logoImage != null;
    }

    public void TransitionToScene(string nextScene)
    {
        if (!AreReferencesValid() || string.IsNullOrEmpty(nextScene)) return;
        StartCoroutine(DoLogoTransition(nextScene));
    }

    public void DoLogoTransitionOnly()
    {
        if (!AreReferencesValid()) return;
        if (modelCamera != null)
        {
            modelCamera.enabled = false;
        }
        StartCoroutine(DoLogoTransition());
    }

    private IEnumerator DoLogoTransition(string nextScene)
    {
        if (!AreReferencesValid()) yield break;

        transitionCanvasGroup.alpha = 1f;
        transitionCanvasGroup.interactable = true;
        transitionCanvasGroup.blocksRaycasts = true;
        logoImage.transform.localScale = new Vector3(scaleUp, scaleUp, scaleUp);

        yield return logoImage.transform.DOScale(Vector3.one, transitionDuration)
            .SetEase(Ease.OutExpo)
            .SetUpdate(true)
            .WaitForCompletion();

        SceneManager.LoadScene(nextScene);
        yield return null;

        if (logoImage != null)
        {
            yield return logoImage.transform.DOScale(Vector3.zero, transitionDuration)
                .SetEase(Ease.InBack)
                .SetUpdate(true)
                .WaitForCompletion();
        }

        if (transitionCanvasGroup != null)
        {
            transitionCanvasGroup.alpha = 0f;
            transitionCanvasGroup.interactable = false;
            transitionCanvasGroup.blocksRaycasts = false;
        }

        EnableModelCameraIfInCorrectScene();
    }

    private IEnumerator DoLogoTransition()
    {
        if (!AreReferencesValid()) yield break;

        transitionCanvasGroup.alpha = 1f;
        transitionCanvasGroup.interactable = true;
        transitionCanvasGroup.blocksRaycasts = true;
        logoImage.transform.localScale = new Vector3(scaleUp, scaleUp, scaleUp);

        yield return logoImage.transform.DOScale(Vector3.one, transitionDuration)
            .SetEase(Ease.OutExpo)
            .SetUpdate(true)
            .WaitForCompletion();

        yield return new WaitForSecondsRealtime(0.5f);

        if (logoImage != null)
        {
            yield return logoImage.transform.DOScale(Vector3.zero, transitionDuration)
                .SetEase(Ease.InBack)
                .SetUpdate(true)
                .WaitForCompletion();
        }

        if (transitionCanvasGroup != null)
        {
            transitionCanvasGroup.alpha = 0f;
            transitionCanvasGroup.interactable = false;
            transitionCanvasGroup.blocksRaycasts = false;
        }

        EnableModelCameraIfInCorrectScene();
        
        // Gọi callback khi transition hoàn tất
        OnLogoTransitionOnlyComplete?.Invoke();
    }

    private IEnumerator DoReverseLogoTransition()
    {
        if (!AreReferencesValid()) yield break;

        transitionCanvasGroup.alpha = 1f;
        transitionCanvasGroup.interactable = true;
        transitionCanvasGroup.blocksRaycasts = true;
        logoImage.transform.localScale = Vector3.one;

        if (logoImage != null && logoImage.transform != null)
        {
            yield return logoImage.transform.DOScale(Vector3.zero, reverseTransitionDuration)
                .SetEase(Ease.InBack)
                .SetUpdate(true)
                .WaitForCompletion();
        }
        else
        {
            yield return new WaitForSecondsRealtime(reverseTransitionDuration);
        }

        if (transitionCanvasGroup != null)
        {
            transitionCanvasGroup.alpha = 0f;
            transitionCanvasGroup.interactable = false;
            transitionCanvasGroup.blocksRaycasts = false;
        }

        EnableModelCameraIfInCorrectScene();
        
        OnReverseTransitionComplete?.Invoke();
    }

    public bool IsReadyForTransition()
    {
        return AreReferencesValid();
    }

    public void StopAllTransitions()
    {
        StopAllCoroutines();

        if (logoImage != null)
        {
            logoImage.transform.DOKill();
        }

        if (transitionCanvasGroup != null)
        {
            transitionCanvasGroup.alpha = 0f;
            transitionCanvasGroup.interactable = false;
            transitionCanvasGroup.blocksRaycasts = false;
        }

        EnableModelCameraIfInCorrectScene();
    }

    private void EnableModelCameraIfInCorrectScene()
    {
        if (modelCamera != null && !string.IsNullOrEmpty(sceneWithModelCamera))
        {
            string currentScene = SceneManager.GetActiveScene().name;
            if (currentScene == sceneWithModelCamera)
            {
                modelCamera.enabled = true;
            }
        }
    }
}