using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HabitItemView : MonoBehaviour
{
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private TMP_Text _timerText;
    [SerializeField] private Button _button;
    [SerializeField] private HabitMotivationText _motivationText;
    [SerializeField] private TMP_Text _relapseText;
    private HabitData _habit;
    private Action<HabitData> _onClick;
    private Coroutine _timerRoutine;

    public void Bind(HabitData habit, Action<HabitData> onClick)
    {
        _habit = habit;
        _onClick = onClick;

        _nameText.text = habit.Name;
        _button.onClick.RemoveAllListeners();
        _button.onClick.AddListener(() => _onClick?.Invoke(_habit));
        if (_motivationText != null)
        {
            _motivationText.Setup(habit);
        }
        UpdateRelapseText();
        RestartTimer();
    }

    private void RestartTimer()
    {
        if (_timerRoutine != null) StopCoroutine(_timerRoutine);
        if (!isActiveAndEnabled) return;
        _timerRoutine = StartCoroutine(TimerRoutine());
    }

    private IEnumerator TimerRoutine()
    {
        while (true)
        {
            _timerText.text = TimeFormatter.Format(_habit.Elapsed);
            yield return new WaitForSecondsRealtime(1f);
        }
    }
    private void UpdateRelapseText()
    {
        if (_relapseText == null || _habit == null) return;

        int totalRelapses = HabitRepository.Instance.GetTotalRelapses(_habit.Id);

        if (totalRelapses == 0)
        {
            _relapseText.text = "без срывов";
        }
        else
        {
            _relapseText.text = $"{totalRelapses} {GetRelapseWord(totalRelapses)}";
        }
    }

    private string GetRelapseWord(int count)
    {
        int n = Mathf.Abs(count) % 100;
        if (n >= 11 && n <= 14) return "срывов";

        int n1 = n % 10;
        if (n1 == 1) return "срыв";
        if (n1 >= 2 && n1 <= 4) return "срыва";

        return "срывов";
    }
    private void OnDisable()
    {
        if (_timerRoutine != null) { StopCoroutine(_timerRoutine); _timerRoutine = null; }
    }
}