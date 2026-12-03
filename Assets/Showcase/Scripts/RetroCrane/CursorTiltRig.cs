using UnityEngine;
using UnityEngine.InputSystem;

namespace SUIF.Showcase.RetroCrane
{
    public sealed class CursorTiltRig : MonoBehaviour
    {
        [SerializeField] private Vector3 _baseEuler = new(13f, 0f, 0f);
        [SerializeField] private float _maxPitchDegrees = 4f;
        [SerializeField] private float _maxYawDegrees = 5f;
        [SerializeField] private float _smoothSpeed = 8f;

        private Vector3 _currentOffset;

        private void Awake()
        {
            transform.localRotation = Quaternion.Euler(_baseEuler);
        }

        private void Update()
        {
            var pointer = Pointer.current;
            var targetPitch = 0f;
            var targetYaw = 0f;

            if (pointer != null && Screen.width > 0 && Screen.height > 0)
            {
                var pos = pointer.position.ReadValue();
                var nx = Mathf.Clamp((pos.x / Screen.width) * 2f - 1f, -1f, 1f);
                var ny = Mathf.Clamp((pos.y / Screen.height) * 2f - 1f, -1f, 1f);
                targetPitch = ny * _maxPitchDegrees;
                targetYaw = -nx * _maxYawDegrees;
            }

            var target = new Vector3(targetPitch, targetYaw, 0f);
            var t = 1f - Mathf.Exp(-_smoothSpeed * Time.unscaledDeltaTime);
            _currentOffset = Vector3.Lerp(_currentOffset, target, t);
            transform.localRotation = Quaternion.Euler(_baseEuler + _currentOffset);
        }

        public void ConfigureBaseEuler(Vector3 baseEuler)
        {
            _baseEuler = baseEuler;
            transform.localRotation = Quaternion.Euler(_baseEuler);
        }
    }
}
