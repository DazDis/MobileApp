using System.IO;
using System.Text;
using System.Collections.Generic;
using UnityEngine;

public static class HabitExporter
{
    public static string ExportToCSV(HabitData habit, List<HabitLogData> logs)
    {
        string safeName = string.Join("_", habit.Name.Split(Path.GetInvalidFileNameChars()));
        string fileName = $"Stats_{safeName}_{System.DateTime.Now:yyyy-MM-dd_HH-mm}.csv";
        string filePath = Path.Combine(Application.persistentDataPath, fileName);

        StringBuilder sb = new StringBuilder();

        sb.AppendLine("День;Дата;Количество срывов;Статус");

        foreach (var log in logs)
        {
            System.DateTime dt = System.DateTimeOffset.FromUnixTimeSeconds(log.DateUnixTime).LocalDateTime;

            string status = log.RelapseCount == 0 ? "Без срывов" : "Был срыв";

            sb.AppendLine($"{log.DayNumber};{dt:yyyy-MM-dd HH:mm};{log.RelapseCount};{status}");
        }

        try
        {
            File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(true));
            Debug.Log($"[Экспорт] Файл успешно сохранен: {filePath}");
            return filePath;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[Экспорт] Ошибка сохранения: {e.Message}");
            return null;
        }
    }
}