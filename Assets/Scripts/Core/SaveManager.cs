using System;
using System.IO;
using UnityEngine;

namespace TamagoStitch
{
    [Serializable]
    public class SaveData
    {
        public float  hunger;
        public float  happiness;
        public float  energy;
        public float  cleanliness;
        public bool   isSleeping;
        /// <summary>True tant que le joueur n'a pas donné un gâteau/repas réussi depuis un mauvais plat cuisine.</summary>
        public bool   blocksPettingUntilGoodMeal;
        public string lastSaveTime;
    }

    public static class SaveManager
    {
        private static string SavePath =>
            Path.Combine(Application.persistentDataPath, "tamagostitch_save.json");

        public static void Save(SaveData data)
        {
            data.lastSaveTime = DateTime.UtcNow.ToString("o");
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(SavePath, json);
            Debug.Log("[SaveManager] Sauvegarde OK");
        }

        public static SaveData Load()
        {
            if (!File.Exists(SavePath)) return null;
            try
            {
                string json = File.ReadAllText(SavePath);
                return JsonUtility.FromJson<SaveData>(json);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SaveManager] Echec du chargement : {e.Message}");
                return null;
            }
        }

        public static double GetOfflineSeconds(SaveData data)
        {
            if (string.IsNullOrEmpty(data.lastSaveTime)) return 0;
            if (DateTime.TryParse(data.lastSaveTime, null,
                    System.Globalization.DateTimeStyles.RoundtripKind, out var lastSave))
            {
                return (DateTime.UtcNow - lastSave).TotalSeconds;
            }
            return 0;
        }

        public static void DeleteSave()
        {
            if (File.Exists(SavePath)) File.Delete(SavePath);
        }
    }
}
