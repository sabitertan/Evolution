using System;
using System.Collections.Generic;
using UnityEngine;

namespace Evo
{
    /// <summary>All progress, stored as one JSON string in PlayerPrefs (IndexedDB in a browser).</summary>
    [Serializable]
    public class SaveData
    {
        public int version = 1;
        public string form = Forms.First;
        public List<string> contents = new List<string>();     // pieces of a microscopic form
        public float growth;
        public Traits traits = new Traits();
        public int points;          // trait points not spent yet
        public int steps;           // how many of the three points of this form were already given
        public List<string> found = new List<string>();
        public List<string> mastered = new List<string>();     // apex species that were fully grown
        public bool muted;

        /// <summary>The smoke test uses its own key, so it never touches real progress.</summary>
        public static string Key = "Evolution.Save";

        public static SaveData Load()
        {
            string json = PlayerPrefs.GetString(Key, "");
            if (json.Length == 0) return new SaveData();
            try
            {
                var s = JsonUtility.FromJson<SaveData>(json) ?? new SaveData();
                if (Forms.Get(s.form) == null) s.form = Forms.First;
                return s;
            }
            catch (Exception e)
            {
                Debug.LogWarning("Save could not be read, starting fresh: " + e.Message);
                return new SaveData();
            }
        }

        public void Store()
        {
            PlayerPrefs.SetString(Key, JsonUtility.ToJson(this));
            PlayerPrefs.Save();
        }

        public static void Wipe()
        {
            PlayerPrefs.DeleteKey(Key);
            PlayerPrefs.Save();
        }
    }
}
