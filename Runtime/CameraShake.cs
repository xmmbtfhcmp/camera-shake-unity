using UnityEngine;

namespace Shake
{
    /// <summary>
    /// Adds trauma-driven shake to a camera and restores its local pose afterwards.
    /// Gameplay only reports trauma; amplitude, decay and frequency come from a
    /// <see cref="ShakeProfile"/> so the response can be tuned without touching code.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera))]
    [DefaultExecutionOrder(100)]
    public sealed class CameraShake : MonoBehaviour
    {
        const float ChannelPhase = 37.3f;

        [SerializeField] ShakeProfile _profile;
        [SerializeField, Range(0f, 1f)] float _trauma;
        [SerializeField] int _seed = 0x5EED;
        [SerializeField] bool _useUnscaledTime = true;

        ShakeNoise _noise;
        float _age;
        Vector3 _restPosition;
        Quaternion _restRotation;
        bool _restCaptured;

        public ShakeProfile Profile
        {
            get => _profile;
            set => _profile = value;
        }

        public float Trauma => _trauma;

        void OnEnable()
        {
            _noise = new ShakeNoise(_seed);
            Rebase();
        }

        void OnDisable()
        {
            Restore();
        }

        /// <summary>Capture the current local pose as the pose to return to.</summary>
        public void Rebase()
        {
            _restPosition = transform.localPosition;
            _restRotation = transform.localRotation;
            _restCaptured = true;
        }

        public void AddTrauma(float amount)
        {
            _trauma = Mathf.Clamp01(_trauma + Mathf.Max(0f, amount));
        }

        public void SetTrauma(float amount)
        {
            _trauma = Mathf.Clamp01(amount);
        }

        /// <summary>Stop shaking now and snap back to the captured pose.</summary>
        public void Clear()
        {
            _trauma = 0f;
            Restore();
        }

        void LateUpdate()
        {
            if (_profile == null || !_restCaptured)
                return;

            float dt = _useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            _age += dt;
            _trauma = Mathf.Max(0f, _trauma - _profile.DecayPerSecond * dt);

            if (_trauma <= 0f)
            {
                Restore();
                return;
            }

            float time = _age * _profile.Frequency;
            var offset = new Vector3(
                _profile.Evaluate(ShakeChannel.Horizontal, _trauma) * _noise.Sample(time),
                _profile.Evaluate(ShakeChannel.Vertical, _trauma) * _noise.Sample(time + ChannelPhase),
                0f);
            float roll = _profile.Evaluate(ShakeChannel.Roll, _trauma) * _noise.Sample(time + ChannelPhase * 2f);

            transform.localPosition = _restPosition + offset;
            transform.localRotation = _restRotation * Quaternion.Euler(0f, 0f, roll);
        }

        void Restore()
        {
            if (!_restCaptured)
                return;

            transform.localPosition = _restPosition;
            transform.localRotation = _restRotation;
        }

        void OnValidate()
        {
            _noise = new ShakeNoise(_seed);
        }
    }
}
