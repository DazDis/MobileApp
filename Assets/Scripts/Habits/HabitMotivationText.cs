using TMPro;
using UnityEngine;

public class HabitMotivationText : MonoBehaviour
{
    [Header("Настройки UI")]
    [SerializeField] private TMP_Text _targetText;

    [Header("Мотивационные фразы")]
    [SerializeField]
    private string[] _phrases = {
        "Ты хорошо справляешься!",
        "Продолжай в том же духе!",
        "Отличный прогресс!",
        "Ты сильнее, чем думаешь.",
        "Каждый день — это маленькая победа."
    };

    private HabitData _currentHabit;

    public void Setup(HabitData habit)
    {
        _currentHabit = habit;
        UpdateText();
    }

    private void OnEnable()
    {
        if (_currentHabit != null)
        {
            UpdateText();
        }
    }

    private void UpdateText()
    {
        if (_targetText == null || _currentHabit == null) return;

        string randomPhrase = _phrases[Random.Range(0, _phrases.Length)];
        _targetText.text = randomPhrase;

        if (HabitClient.Instance != null)
        {
            HabitClient.Instance.GetHabitCount(_currentHabit.Name, (count) =>
            {
                if (this != null && gameObject.activeInHierarchy && _targetText != null)
                {

                    if (count > 0)
                    {
                        int percent = Mathf.Clamp(100 - (count * 5), 10, 99);

                        _targetText.text = $"<size=80%>Лучше, чем {percent}% пользователей</color></size>";
                    }
                }
            });
        }
    }
}