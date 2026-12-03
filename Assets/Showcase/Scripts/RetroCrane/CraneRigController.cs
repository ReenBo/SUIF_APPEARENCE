using System;
using global::R3;
using SUIF.Showcase.Contracts;
using SUIF.Showcase.Services;
using UnityEngine;
using VContainer;

namespace SUIF.Showcase.RetroCrane
{
    public sealed class CraneRigController : MonoBehaviour
    {
        [SerializeField] private Rigidbody _carriageBody;
        [SerializeField] private Rigidbody _cubeBody;
        [SerializeField] private ConfigurableJoint _cubeJoint;
        [SerializeField] private ConfigurableJoint[] _chainJoints;
        [SerializeField] private Transform[] _linkVisuals;
        [SerializeField] private float _carriageDropOffset = 0.14f;
        [SerializeField] private float _cubeHalfHeight = 0.28f;
        [SerializeField] private float _maxHorizontalTravel = 1.45f;
        [SerializeField] private float _minCableLength = 0.65f;
        [SerializeField] private float _maxCableLength = 2.05f;
        [SerializeField] private float _carriageSmoothSpeed = 9f;
        [SerializeField] private float _winchSmoothSpeed = 6f;

        private ICraneManipulatorService _service;
        private IDisposable _subscription;
        private Vector3 _carriageOrigin;
        private float _targetX;
        private float _targetCableLength;
        private float _currentX;
        private float _currentCableLength;
        private int _lastResetCount;

        [Inject]
        public void Construct(ICraneManipulatorService service)
        {
            _service = service;
            if (isActiveAndEnabled)
            {
                EnsureSubscribed();
            }
        }

        private void Awake()
        {
            if (_carriageBody != null)
            {
                _carriageOrigin = _carriageBody.position;
            }

            _currentCableLength = Mathf.Lerp(_minCableLength, _maxCableLength, 0.5f);
            _targetCableLength = _currentCableLength;
        }

        private void OnEnable()
        {
            EnsureSubscribed();
        }

        private void OnDisable()
        {
            _subscription?.Dispose();
            _subscription = null;
        }

        private void FixedUpdate()
        {
            if (_carriageBody == null || _chainJoints == null || _chainJoints.Length == 0)
            {
                return;
            }

            var dt = Time.fixedDeltaTime;
            _currentX = Mathf.Lerp(_currentX, _targetX, 1f - Mathf.Exp(-_carriageSmoothSpeed * dt));
            _currentCableLength = Mathf.Lerp(_currentCableLength, _targetCableLength, 1f - Mathf.Exp(-_winchSmoothSpeed * dt));

            var nextPos = new Vector3(_carriageOrigin.x + _currentX, _carriageOrigin.y, _carriageOrigin.z);
            _carriageBody.MovePosition(nextPos);

            var segmentLength = _currentCableLength / _chainJoints.Length;
            for (var i = 0; i < _chainJoints.Length; i++)
            {
                var joint = _chainJoints[i];
                if (joint == null)
                {
                    continue;
                }

                joint.anchor = new Vector3(0f, segmentLength * 0.5f, 0f);
                joint.connectedAnchor = i == 0
                    ? new Vector3(0f, -_carriageDropOffset, 0f)
                    : new Vector3(0f, -segmentLength * 0.5f, 0f);

                if (_linkVisuals != null && i < _linkVisuals.Length && _linkVisuals[i] != null)
                {
                    var scale = _linkVisuals[i].localScale;
                    scale.y = segmentLength * 0.52f;
                    _linkVisuals[i].localScale = scale;
                }
            }

            if (_cubeJoint != null)
            {
                _cubeJoint.anchor = new Vector3(0f, _cubeHalfHeight, 0f);
                _cubeJoint.connectedAnchor = new Vector3(0f, -segmentLength * 0.5f, 0f);
            }
        }

        private void EnsureSubscribed()
        {
            if (_service == null || _subscription != null)
            {
                return;
            }

            _lastResetCount = _service.State.CurrentValue.ResetCount;
            _subscription = _service.State.Subscribe(OnStateChanged);
            ApplyImmediate(_service.State.CurrentValue);
        }

        private void OnStateChanged(CraneStateDto state)
        {
            _targetX = state.NormalizedX * _maxHorizontalTravel;
            var t = 0.5f - state.NormalizedY * 0.5f;
            _targetCableLength = Mathf.Lerp(_minCableLength, _maxCableLength, Mathf.Clamp01(t));

            if (state.ResetCount != _lastResetCount)
            {
                _lastResetCount = state.ResetCount;
                DampenSwingOnReset();
            }
        }

        private void ApplyImmediate(CraneStateDto state)
        {
            _targetX = state.NormalizedX * _maxHorizontalTravel;
            _currentX = _targetX;
            var t = 0.5f - state.NormalizedY * 0.5f;
            _targetCableLength = Mathf.Lerp(_minCableLength, _maxCableLength, Mathf.Clamp01(t));
            _currentCableLength = _targetCableLength;
        }

        private void DampenSwingOnReset()
        {
            if (_chainJoints != null)
            {
                for (var i = 0; i < _chainJoints.Length; i++)
                {
                    var rb = _chainJoints[i] != null ? _chainJoints[i].GetComponent<Rigidbody>() : null;
                    if (rb != null)
                    {
                        rb.linearVelocity *= 0.25f;
                        rb.angularVelocity *= 0.25f;
                    }
                }
            }

            if (_cubeBody != null)
            {
                _cubeBody.linearVelocity *= 0.25f;
                _cubeBody.angularVelocity *= 0.25f;
            }
        }
    }
}
