using System;
using UnityEngine;
using UnityEngine.UI;

public class ConfirmationWindow : WindowBase
{
    public override WindowType Type => WindowType.Confirmation;

    [Header("UI")]
    [SerializeField] private Button _yesButton;
    [SerializeField] private Button _noButton;

    private Action _onConfirm;

    private void Awake()
    {
        _yesButton.onClick.AddListener(OnYesClicked);
        _noButton.onClick.AddListener(OnNoClicked);
    }

    public void Setup(Action onConfirm)
    {
        _onConfirm = onConfirm;
    }

    private void OnYesClicked()
    {
        _onConfirm?.Invoke();
        Close();
    }

    private void OnNoClicked()
    {
        Close();
    }
}