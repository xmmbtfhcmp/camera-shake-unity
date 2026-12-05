using UnityEngine;

namespace Shake
{
    public enum ImpactClass
    {
        Light,
        Medium,
        Heavy,
    }

    /// <summary>
    /// A named shake response: profile, starting trauma, impact class and pick weight.
    /// Presets let a project keep a library of authored reactions instead of scattering
    /// trauma constants through gameplay code.
    /// </summary>
    [CreateAssetMenu(menuName = "Camera Shake/Preset", fileName = "ShakePreset")]
    public sealed class ShakePreset : ScriptableObject
    {
        [SerializeField] ShakeProfile _profile;
        [SerializeField, Range(0f, 1f)] float _trauma = 0.3f;
        [SerializeField] ImpactClass _impactClass = ImpactClass.Light;
        [SerializeField, Min(0f)] float _weight = 1f;
        [SerializeField, Min(0f)] float _cooldown = 0.15f;

        public ShakeProfile Profile => _profile;
        public float Trauma => _trauma;
        public ImpactClass ImpactClass => _impactClass;
        public float Weight => _weight;
        public float Cooldown => _cooldown;

        /// <summary>True when the preset can fire for this impact class.</summary>
        public bool Matches(ImpactClass impactClass)
        {
            return _profile != null && _impactClass == impactClass && _weight > 0f;
        }

        void OnValidate()
        {
            _weight = Mathf.Max(0f, _weight);
            _cooldown = Mathf.Max(0f, _cooldown);
        }
    }
}
