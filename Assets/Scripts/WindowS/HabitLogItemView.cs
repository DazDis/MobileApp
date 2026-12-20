using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HabitLogItemView : MonoBehaviour
{
    [SerializeField] private TMP_Text _dayText;
    [SerializeField] private Image _photoImage;
    [SerializeField] private Button _photoButton;

    private HabitLogData _log;
    private Sprite _loadedSprite;

    private void Awake()
    {
        if (_photoButton != null)
            _photoButton.onClick.AddListener(OnPhotoButtonClicked);
    }

    public void Bind(HabitLogData log)
    {
        _log = log;

        if (log.RelapseCount == 0)
        {
            _dayText.text = $"День {log.DayNumber}: Без срывов";
            _dayText.color = Color.white;
        }
        else
        {
            string word = log.RelapseCount == 1 ? "срыв" : (log.RelapseCount < 5 ? "срыва" : "срывов");
            _dayText.text = $"День {log.DayNumber}: {log.RelapseCount} {word}";
            _dayText.color = Color.red;
        }

        if (_photoImage != null)
        {
            if (!string.IsNullOrEmpty(log.PhotoPath) && File.Exists(log.PhotoPath))
            {
                _photoImage.gameObject.SetActive(true);
                LoadPhoto(log.PhotoPath);
            }
        }
    }

    private void OnPhotoButtonClicked()
    {
        if (_log == null) return;

        if (!string.IsNullOrEmpty(_log.PhotoPath) && File.Exists(_log.PhotoPath))
        {
            var viewer = WindowService.Instance.Get<PhotoViewerWindow>(WindowType.PhotoViewer);

            if (viewer != null)
            {
                viewer.Setup(_log.PhotoPath, () =>
                {
                    TakePicture();
                });

                WindowService.Instance.OpenOverlay(WindowType.PhotoViewer);
            }
        }
        else
        {
            TakePicture();
        }
    }

    private void TakePicture()
    {
        if (NativeCamera.IsCameraBusy()) return;

        NativeCamera.TakePicture((tempPath) =>
        {
            if (tempPath == null) return;

            try
            {
                string fileName = $"habit_{_log.HabitId}_day_{_log.DayNumber}_{System.DateTime.Now.Ticks}.jpg";
                string permanentPath = Path.Combine(Application.persistentDataPath, fileName);
                File.Copy(tempPath, permanentPath, true);

                _log.PhotoPath = permanentPath;

                if (_log.Id == 0)
                    HabitRepository.Instance.AddLog(_log);
                else
                    HabitRepository.Instance.UpdateLog(_log);

                if (_photoImage != null)
                {
                    _photoImage.gameObject.SetActive(true);
                    LoadPhoto(permanentPath);
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Ошибка при сохранении фото: {e.Message}");
            }
        }, maxSize: 1024);
    }

    private void LoadPhoto(string path)
    {
        Texture2D texture = NativeCamera.LoadImageAtPath(path, 1024);
        if (texture != null)
        {
            if (_loadedSprite != null) Destroy(_loadedSprite);
            _loadedSprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
            _photoImage.sprite = _loadedSprite;
            _photoImage.preserveAspect = true;
        }
    }

    private void OnDestroy()
    {
        if (_loadedSprite != null) Destroy(_loadedSprite);
    }
}