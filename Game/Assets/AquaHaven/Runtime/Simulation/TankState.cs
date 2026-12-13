using System;
using System.Collections.Generic;
using UnityEngine;

namespace AquaHaven
{
    [Serializable]
    public sealed class TankState
    {
        public int version = 1;
        public int balance, seed = 391, collected;
        public bool firstMeal, reducedMotion;
        public List<Goldie> fish = new List<Goldie>(30);
        public Drop[] food = new Drop[16], coins = new Drop[64];

        public bool Valid()
        {
            if (version != 1 || balance < 0 || collected < 0 || fish == null || fish.Count < 1 ||
                fish.Count > 30 || food?.Length != 16 || coins?.Length != 64) return false;
            for (int i = 0; i < fish.Count; i++)
            {
                Goldie f = fish[i];
                if (f == null || f.id != i+1 || f.species != "goldie" || !Inside(f.pos) || !Inside(f.goal) ||
                    f.stage < 0 || f.stage > 2 || f.meals < 0 || !(f.fullness >= 0 && f.fullness <= 1) ||
                    !TimeValid(f.age) || !TimeValid(f.production) || !TimeValid(f.chew)) return false;
            }
            foreach (Drop d in food)
                if (d.active && (!Inside(d.pos) || !TimeValid(d.age) || d.owner < 0 || d.owner > fish.Count)) return false;
            foreach (Drop d in coins)
                if (d.active && (!Inside(d.pos) || !TimeValid(d.age) || !TimeValid(d.floor))) return false;
            return true;
        }

        static bool Inside(Vector2 p) => Mathf.Abs(p.x) <= 8 && Mathf.Abs(p.y) <= 3;
        static bool TimeValid(float t) => t >= 0 && t < 1e8f;
    }

    [Serializable]
    public sealed class Goldie
    {
        public string species = "goldie";
        public Vector2 pos, goal;
        public int id, stage, meals;
        public float age, fullness = .55f, production, chew;
        public bool Hungry => fullness <= .22f;
    }

    [Serializable]
    public struct Drop
    {
        public bool active;
        public Vector2 pos;
        public int owner;
        public float age, floor;
    }
}
