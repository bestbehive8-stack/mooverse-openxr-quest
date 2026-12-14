using UnityEngine;

namespace MooVERSE
{
    /// <summary>
    /// Lightweight grounded walk helper for non-XR / Editor testing.
    /// On device, XR Interaction Toolkit Continuous Move / Turn providers drive locomotion.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class MooWalkRig : MonoBehaviour
    {
        public float walkSpeed = 1.8f;
        public float sprintMultiplier = 1.65f;
        public float gravity = -9.81f;
        public float turnSpeed = 120f;

        CharacterController _cc;
        float _verticalVelocity;
        Transform _camera;

        void Awake()
        {
            _cc = GetComponent<CharacterController>();
            if (_cc == null)
                _cc = gameObject.AddComponent<CharacterController>();

            var cam = GetComponentInChildren<Camera>();
            if (cam) _camera = cam.transform;
        }

        void Update()
        {
            // Prefer XR providers when present; this is a keyboard fallback for Editor play mode.
            if (UnityEngine.XR.XRSettings.isDeviceActive)
                return;

            if (_camera == null)
                return;

            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");
            bool sprint = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            float speed = walkSpeed * (sprint ? sprintMultiplier : 1f);

            Vector3 forward = Vector3.ProjectOnPlane(_camera.forward, Vector3.up).normalized;
            Vector3 right = Vector3.ProjectOnPlane(_camera.right, Vector3.up).normalized;
            Vector3 move = (forward * v + right * h).normalized * speed;

            if (_cc.isGrounded && _verticalVelocity < 0f)
                _verticalVelocity = -1f;
            _verticalVelocity += gravity * Time.deltaTime;

            Vector3 velocity = move + Vector3.up * _verticalVelocity;
            _cc.Move(velocity * Time.deltaTime);

            if (move.sqrMagnitude > 0.001f)
            {
                Quaternion target = Quaternion.LookRotation(move, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, target, turnSpeed * Time.deltaTime);
            }
        }
    }
}
