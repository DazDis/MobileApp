using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LoadingWindow : WindowBase
{
    public override WindowType Type => WindowType.Loading;

    [Header("UI")]
    [SerializeField] private Button _closeButton;
    [SerializeField] private Button _vkButton;
    [SerializeField] private CanvasGroup _canvasGroup;

    [Header("Настройки Fade")]
    [SerializeField] private float _fadeDuration = 0.3f;

    private const string VK_URL = "https://vk.ru/jabniy_chicha";

    private void Awake()
    {
        if (_closeButton != null)
            _closeButton.onClick.AddListener(StartCloseWithFade);
        if (_vkButton != null)
        {
            _vkButton.onClick.AddListener(() =>
            {
                Application.OpenURL(VK_URL);
            });
        }

    }

    protected override void OnOpened()
    {
        if (_canvasGroup != null) 
            _canvasGroup.alpha = 1f;
    }

    private void StartCloseWithFade()
    {
        if (_closeButton != null) _closeButton.interactable = false;
        StartCoroutine(FadeOutRoutine());
    }

    private IEnumerator FadeOutRoutine()
    {
        if (_canvasGroup != null && _fadeDuration > 0)
        {
            float elapsed = 0f;
            while (elapsed < _fadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                _canvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsed / _fadeDuration);
                yield return null;
            }
            _canvasGroup.alpha = 0f;
        }

        Close(); 
    }
}