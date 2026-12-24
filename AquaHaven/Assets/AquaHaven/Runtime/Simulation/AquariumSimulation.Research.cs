using System;
using UnityEngine;

namespace AquaHaven
{
    // What research finds (#326), in the order it is studied. New ones go at the end.
    public enum Study { Currents, Pearls, Tula, Maps, Workshop }

    // What the finished research does in a tank. It is the same in every aquarium, so the game sets it and the save
    // does not hold it. Tula the turtle roams by herself: now and then she digs a pearl out of the sand, and Goldies that
    // Chomper frightened calm down beside her.
    public sealed partial class AquariumSimulation
    {
        public const float TulaGap = 40, TulaDigTime = 1.6f, TulaComfort = 2.2f;
        const float TulaSpeed = 1.15f, TulaTurn = 1.3f, TulaFloor = -2.85f, CurrentsLife = 1.5f, PearlLuck = 2, MapsGap = .6f, WorkshopRest = .5f;

        // Investigations finished, all aquariums together.
        public int Studied { get; set; }
        public bool Knows(Study study) => Ecosystem && Studied > (int)study;
        public float CoinLife => rules.FloorLife * (Knows(Study.Currents) ? CurrentsLife : 1);
        float PearlChance => Mathf.Min(1, rules.PearlChance * (Knows(Study.Pearls) ? PearlLuck : 1));
        float TreasureWait => Knows(Study.Maps) ? MapsGap : 1;
        public float KeepsakeRest(Keepsake keepsake) => Recharge(keepsake) * (Knows(Study.Workshop) ? WorkshopRest : 1);

        // A new player's first steps come before her.
        public bool TulaHere => Knows(Study.Tula) && !Guiding;
        public Vector2 TulaPos { get; private set; } = new Vector2(-7.6f, .4f);
        public Vector2 TulaVelocity { get; private set; }
        public bool TulaDigging => tulaDig > 0;
        public event Action<Vector2> TulaFound;
        Vector2 tulaGoal;
        float tulaIn = TulaGap * .4f, tulaDig;
        bool tulaDown;

        void UpdateTula()
        {
            if (!TulaHere) return;
            foreach (var f in State.fish)
                if (f.scared > 0 && (f.pos - TulaPos).sqrMagnitude < TulaComfort * TulaComfort) f.scared = Mathf.Max(0, f.scared - 3 * Step);
            if (TulaDigging)
            {
                TulaVelocity = Vector2.zero;
                if ((tulaDig -= Step) > 0) return;
                tulaDig = 0;
                int slot = SpawnAt(State.coins, new Vector2(TulaPos.x, TulaFloor - .2f));
                if (slot >= 0)
                {
                    State.coins[slot].tier = Drop.Pearl;
                    TulaFound?.Invoke(State.coins[slot].pos);
                }
                tulaDown = false;
                tulaIn = TulaGap;
                Wander();
                return;
            }
            tulaIn -= Step;
            if (tulaIn <= 0 && !tulaDown)
            {
                tulaDown = true;
                tulaGoal = new Vector2((RandomUnit() - .5f) * 10, TulaFloor);
            }
            Vector2 way = tulaGoal - TulaPos;
            if (way.sqrMagnitude < .09f)
            {
                if (tulaDown) tulaDig = TulaDigTime;
                else Wander();
                return;
            }
            TulaVelocity = Vector2.MoveTowards(TulaVelocity, way.normalized * TulaSpeed, TulaTurn * Step);
            var next = TulaPos + TulaVelocity * Step;
            TulaPos = new Vector2(Mathf.Clamp(next.x, -7.6f, 7.6f), Mathf.Clamp(next.y, TulaFloor, 2.4f));
        }

        void Wander() => tulaGoal = new Vector2((RandomUnit() - .5f) * 12, RandomUnit() * 2.8f - 1);
    }
}
