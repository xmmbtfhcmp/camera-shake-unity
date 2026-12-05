using UnityEngine;

namespace Shake
{
    /// <summary>
    /// Deterministic value noise over a 1D scalar domain. Same seed and time always
    /// yield the same sample, so shake replays and screenshot tests stay stable.
    /// </summary>
    public struct ShakeNoise
    {
        const uint Prime1 = 0x85EBCA6Bu;
        const uint Prime2 = 0xC2B2AE35u;
        const uint CellSalt = 0x27D4EB2Du;

        readonly uint _seed;

        public ShakeNoise(int seed)
        {
            _seed = unchecked((uint)seed);
        }

        /// <summary>Sample in range -1..1 at time <paramref name="time"/>.</summary>
        public float Sample(float time)
        {
            int cell = Mathf.FloorToInt(time);
            float frac = time - cell;
            float smooth = frac * frac * (3f - 2f * frac);
            return Mathf.Lerp(Hash(cell), Hash(cell + 1), smooth);
        }

        float Hash(int cell)
        {
            uint h = _seed ^ unchecked((uint)cell * CellSalt);
            h ^= h >> 15;
            h *= Prime1;
            h ^= h >> 13;
            h *= Prime2;
            h ^= h >> 16;
            return h / (float)uint.MaxValue * 2f - 1f;
        }
    }
}
