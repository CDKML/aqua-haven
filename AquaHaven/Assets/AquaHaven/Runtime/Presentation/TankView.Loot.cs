using UnityEngine;

namespace AquaHaven
{
    // Chomper's loot made readable (#95): a stolen coin flies into his mouth and he gulps it,
    // and the HUD pins a coin badge above him with AboveChomper.
    public sealed partial class TankView
    {
        const int Flights = 8;
        // Seconds a stolen coin takes to reach his mouth; shorter with Reduced motion.
        const float FlightTime = .3f, CalmFlightTime = .12f;
        // Drawn above Chomper's body (15), below the coins still in the water (30).
        const int FlightOrder = 16;
        readonly SpriteRenderer[] flights = new SpriteRenderer[Flights];
        readonly Vector2[] flightFrom = new Vector2[Flights];
        readonly float[] flightAge = new float[Flights];
        readonly bool[] flying = new bool[Flights];
        // Who swallows each one (#279).
        readonly Encounter[] flightTo = new Encounter[Flights];

        // Coins on their way into Chomper's mouth (test hook).
        public int CoinsInFlight
        {
            get
            {
                int n = 0;
                foreach (bool f in flying) if (f) n++;
                return n;
            }
        }

        // 1 as a stolen coin reaches his mouth, falling to 0 (test hook).
        public float ChomperGulp => Lead.gulp;

        public void CoinStolen(Vector2 from, Encounter thief)
        {
            for (int i = 0; i < Flights; i++)
            {
                if (flying[i]) continue;
                flying[i] = true;
                flightFrom[i] = from;
                flightTo[i] = thief;
                flightAge[i] = 0;
                return;
            }
        }

        // Screen point just above Chomper's head, for the HUD's loot badge.
        public Vector2 AboveChomper(Vector2 pos) => lens.WorldToScreenPoint(World(pos + Vector2.up * .95f));

        Vector2 Mouth(Encounter c) => c.pos + new Vector2(BodyOf(c).facing * ChomperWidth * .36f, -.1f);

        void DrawFlights(AquariumSimulation sim, float dt)
        {
            foreach (var b in chompers) b.gulp = Mathf.Max(0, b.gulp - dt * 5);
            float time = sim.State.reducedMotion ? CalmFlightTime : FlightTime;
            for (int i = 0; i < Flights; i++)
            {
                if (!flying[i])
                {
                    if (flights[i] && flights[i].enabled) flights[i].enabled = false;
                    continue;
                }
                if (!flights[i])
                {
                    flights[i] = Instantiate(coinPrefab, transform);
                    flights[i].name = "Stolen coin";
                    flights[i].sortingOrder = FlightOrder;
                }
                flightAge[i] += dt;
                float k = Mathf.Clamp01(flightAge[i] / time);
                if (k >= 1)
                {
                    flying[i] = false;
                    flights[i].enabled = false;
                    BodyOf(flightTo[i]).gulp = 1;
                    continue;
                }
                // Eases in toward the mouth with a small hop, shrinking as he swallows it.
                float eased = k * k;
                var p = Vector2.Lerp(flightFrom[i], Mouth(flightTo[i]), eased) + Vector2.up * (sim.State.reducedMotion ? 0 : .5f * Mathf.Sin(k * Mathf.PI));
                var point = World(p);
                point.z = -1;
                flights[i].enabled = true;
                flights[i].transform.position = point;
                flights[i].transform.localScale = Vector3.one * Mathf.Lerp(1, .45f, eased);
            }
        }
    }
}
