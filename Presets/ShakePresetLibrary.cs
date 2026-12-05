using System.Collections.Generic;
using UnityEngine;

namespace Shake
{
    /// <summary>
    /// Picks a random preset for an impact class, weighted by each preset's weight and
    /// gated by its own cooldown. Keeps repeated rifle hits from replaying the same
    /// motion frame after frame while still allowing a rare heavy profile to dominate.
    /// </summary>
    public sealed class ShakePresetLibrary : MonoBehaviour
    {
        [SerializeField] CameraShake _shake;
        [SerializeField] ShakePreset[] _presets = new ShakePreset[0];

        readonly Dictionary<ShakePreset, float> _readyAt = new Dictionary<ShakePreset, float>();

        public bool Play(ImpactClass impactClass)
        {
            if (_shake == null || !TryPick(impactClass, out var preset))
                return false;

            _shake.Profile = preset.Profile;
            _shake.AddTrauma(preset.Trauma);
            return true;
        }

        public bool TryPick(ImpactClass impactClass, out ShakePreset preset)
        {
            preset = null;
            float now = Time.unscaledTime;
            float total = 0f;

            for (int i = 0; i < _presets.Length; i++)
            {
                ShakePreset candidate = _presets[i];
                if (candidate != null && candidate.Matches(impactClass) && IsReady(candidate, now))
                    total += candidate.Weight;
            }

            if (total <= 0f)
                return false;

            float roll = Random.value * total;
            for (int i = 0; i < _presets.Length; i++)
            {
                ShakePreset candidate = _presets[i];
                if (candidate == null || !candidate.Matches(impactClass) || !IsReady(candidate, now))
                    continue;

                roll -= candidate.Weight;
                if (roll <= 0f)
                {
                    preset = candidate;
                    break;
                }
            }

            if (preset == null)
                return false;

            _readyAt[preset] = now + preset.Cooldown;
            return true;
        }

        public void ResetCooldowns()
        {
            _readyAt.Clear();
        }

        bool IsReady(ShakePreset preset, float now)
        {
            return !_readyAt.TryGetValue(preset, out float readyAt) || readyAt <= now;
        }
    }
}
