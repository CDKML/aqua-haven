using System;
using System.IO;
using UnityEngine;

namespace AquaHaven
{
    public sealed class TankStore
    {
        readonly string file;
        public TankStore(string directory, Experiment mode = Experiment.Ecosystem) =>
            file = Path.Combine(directory, mode == Experiment.Classic ? "classic.json" : "sunlit-cove.json");

        public TankState Load() => Read(file) ?? Read(file + ".bak");

        static TankState Read(string path)
        {
            if (!File.Exists(path)) return null;
            try
            {
                var state = JsonUtility.FromJson<TankState>(File.ReadAllText(path));
                return state != null && state.Valid() ? state : null;
            }
            catch (Exception e) when (e is IOException || e is ArgumentException || e is UnauthorizedAccessException)
            {
                return null;
            }
        }

        public bool Save(TankState state)
        {
            if (!state.Valid()) return false;
            try
            {
                string temp = file + ".tmp";
                File.WriteAllText(temp, JsonUtility.ToJson(state));
                if (File.Exists(file))
                    File.Replace(temp, file, Read(file) != null ? file + ".bak" : null);
                else File.Move(temp, file);
                return true;
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is NotSupportedException)
            {
                Debug.LogWarning("Cannot save aquarium: " + e.Message);
                return false;
            }
        }
    }
}
