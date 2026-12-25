using System;
using System.IO;
using UnityEngine;

namespace CorruptState.Save
{
    [Serializable]
    public sealed class LocalPlayerSave
    {
        public int schemaVersion = 1;
        public string firstName;
        public string lastName;
        public string citizenId;
        public long cash;
        public float hunger;
        public float thirst;
        public float posX;
        public float posY;
        public float posZ;
    }

    public static class LocalSaveSystem
    {
        private static string SavePath => Path.Combine(Application.persistentDataPath, "player-save.json");

        public static bool Save(LocalPlayerSave data)
        {
            if (data == null) return false;
            try
            {
                string json = JsonUtility.ToJson(data, true);
                File.WriteAllText(SavePath, json);
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogError("Save failed: " + exception.Message);
                return false;
            }
        }

        public static LocalPlayerSave Load()
        {
            try
            {
                if (!File.Exists(SavePath)) return null;
                LocalPlayerSave data = JsonUtility.FromJson<LocalPlayerSave>(File.ReadAllText(SavePath));
                return data != null && data.schemaVersion == 1 ? data : null;
            }
            catch (Exception exception)
            {
                Debug.LogError("Load failed: " + exception.Message);
                return null;
            }
        }
    }
}