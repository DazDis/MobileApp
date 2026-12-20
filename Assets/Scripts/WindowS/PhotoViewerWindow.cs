using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PhotoViewerWindow : WindowBase
{
    public override WindowType Type => WindowType.PhotoViewer;

    [Header("UI")]
    [SerializeField] private Image _photoDisplay;
    [SerializeField] private Button _replaceButton;
    [SerializeField] private Button _closeButton;

    private Action _onReplaceAction;
    private Sprite _loadedSprite;

    private void Awake()
    {
        _replaceButton.onClick.AddListener(() =>
        {
            Close();
            _onReplaceAction?.Invoke();
        });

        if (_closeButton != null)
            _closeButton.onClick.AddListener(Close);
    }

    public void Setup(string photoPath, Action onReplace)
    {
        _onReplaceAction = onReplace;

        Texture2D texture = NativeCamera.LoadImageAtPath(photoPath, 1024);
        if (texture != null)
        {
            if (_loadedSprite != null) Destroy(_loadedSprite);
            _loadedSprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
            _photoDisplay.sprite = _loadedSprite;
            _photoDisplay.preserveAspect = true;
        }
    }

    private void OnDestroy()
    {
        if (_loadedSprite != null) Destroy(_loadedSprite);
    }
}