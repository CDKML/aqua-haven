using System;
using System.IO;
using UnityEngine;

namespace AquaHaven
{
    public sealed class TankStore
    {
        readonly string file;
        public TankStore(string directory, Experiment variant = Experiment.Ecosystem, GameMode mode = GameMode.Cove) =>
            file = Path.Combine(directory, FileName(variant, mode));

        // The Cove keeps the original file names, so tanks saved before modes existed load as the Cove.
        public static string FileName(Experiment variant, GameMode mode) =>
            (variant == Experiment.Classic ? "classic" : "sunlit-cove") + (mode == GameMode.Adventure ? "-adventure" : mode == GameMode.Forest ? "-forest" : mode == GameMode.Kingdom ? "-kingdom" : "") + ".json";

        public bool Exists => File.Exists(file) || File.Exists(file + ".bak");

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
