using UnityEngine;

namespace LUMBREHOLD
{
    /// <summary>
    /// Smooth 3/4 isometric camera matching the 35-deg pitch, 45-deg yaw framing
    /// of the LUMBREHOLD concept art, with optional Ortho toggle.
    /// </summary>
    public class IsoCameraFollow : MonoBehaviour
    {
        public Transform Target;
        public Vector3 Offset = new Vector3(-16f, 17f, -16f);
        public float SmoothTime = 0.14f;
        public bool UseOrthographic = false;
        public float PerspectiveFOV = 24f;
        public float OrthographicSize = 8.5f;

        private Vector3 _velocity;
        private Camera _cam;

        private void Awake()
        {
            _cam = GetComponent<Camera>();
            ApplyProjection();
        }

        public void ApplyProjection()
        {
            if (_cam == null) _cam = GetComponent<Camera>();
            if (_cam == null) return;

            _cam.orthographic = UseOrthographic;
            _cam.fieldOfView = PerspectiveFOV;
            _cam.orthographicSize = OrthographicSize;
            transform.rotation = Quaternion.Euler(35f, 45f, 0f);
        }

        private void LateUpdate()
        {
            if (Target == null) return;

            Vector3 desired = Target.position + Offset;
            transform.position = Vector3.SmoothDamp(transform.position, desired, ref _velocity, SmoothTime);
        }
    }
}
