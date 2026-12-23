using System;

namespace AquaHaven
{
    // How far a saved Adventure tank is, read from its save alone (#306): the start screen asks this about tanks that are
    // not open. The next aquarium opens with the last goal; the others, and the bonus, only count towards the total.
    public static class TankProgress
    {
        public static bool Restored(TankState state, MissionList goals)
        {
            if (state.won) return true;
            for (int i = 0; i < goals.Count && i < 31; i++)
                if (goals[i].kind == MissionGoal.FullTank && IsDone(state, i)) return true;
            return false;
        }

        public static int Done(TankState state, MissionList goals)
        {
            int done = 0;
            for (int i = 0; i < goals.Count && i < 31; i++) if (IsDone(state, i)) done++;
            return done;
        }

        // Nothing left but the last goal, bonus goals aside: the moment to say exactly what it still needs.
        public static bool OnlyLastLeft(TankState state, MissionList goals)
        {
            if (Restored(state, goals)) return false;
            for (int i = 0; i < goals.Count && i < 31; i++)
                if (goals[i].kind != MissionGoal.FullTank && !goals[i].bonus && !IsDone(state, i)) return false;
            return true;
        }

        public static int FullyGrown(TankState state)
        {
            int grown = 0;
            foreach (var f in state.fish) if (f.stage >= AquariumSimulation.FinalStage) grown++;
            return grown;
        }

        public static int Regrown(TankState state) => Math.Min(state.reefLevel, AquariumSimulation.ReefStageCount);

        static bool IsDone(TankState state, int index) => (state.goals & (1 << index)) != 0;
    }
}
