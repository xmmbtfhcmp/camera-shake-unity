using UnityEngine;

namespace Shake
{
    public enum ShakeChannel
    {
        Horizontal,
        Vertical,
        Roll,
    }

    /// <summary>
    /// Authoring data for one shake response. Each curve maps trauma (x: 0..1) to an
    /// amplitude multiplier (y), which keeps escalation and overshoot in the designer's
    /// hands instead of hard-coded formulas.
    /// </summary>
    [CreateAssetMenu(menuName = "Camera Shake/Profile", fileName = "ShakeProfile")]
    public sealed class ShakeProfile : ScriptableObject
    {
        [Header("Trauma response")]
        [SerializeField] AnimationCurve _horizontal = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
        [SerializeField] AnimationCurve _vertical = AnimationCurve.EaseInOut(0f, 0.2f, 1f, 1f);
        [SerializeField] AnimationCurve _roll = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        [Header("Limits")]
        [SerializeField, Min(0f)] float _maxTranslation = 0.35f;
        [SerializeField, Min(0f)] float _maxRollDegrees = 4f;

        [Header("Timing")]
        [SerializeField, Min(0.01f)] float _frequency = 12f;
        [SerializeField, Min(0f)] float _decayPerSecond = 1.6f;

        public float MaxTranslation => _maxTranslation;
        public float MaxRollDegrees => _maxRollDegrees;
        public float Frequency => _frequency;
        public float DecayPerSecond => _decayPerSecond;

        public float Evaluate(ShakeChannel channel, float trauma)
        {
            float weight = Mathf.Clamp01(CurveFor(channel).Evaluate(Mathf.Clamp01(trauma)));
            return channel == ShakeChannel.Roll ? weight * _maxRollDegrees : weight * _maxTranslation;
        }

        AnimationCurve CurveFor(ShakeChannel channel)
        {
            switch (channel)
            {
                case ShakeChannel.Horizontal: return _horizontal;
                case ShakeChannel.Vertical: return _vertical;
                default: return _roll;
            }
        }

        void OnValidate()
        {
            _maxTranslation = Mathf.Max(0f, _maxTranslation);
            _maxRollDegrees = Mathf.Max(0f, _maxRollDegrees);
            _frequency = Mathf.Max(0.01f, _frequency);
            _decayPerSecond = Mathf.Max(0f, _decayPerSecond);
        }
    }
}
