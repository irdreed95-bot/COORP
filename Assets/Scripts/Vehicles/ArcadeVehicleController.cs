using UnityEngine;

namespace CorruptState.Vehicles
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class ArcadeVehicleController : MonoBehaviour
    {
        [SerializeField] private float acceleration = 1200f;
        [SerializeField] private float braking = 2500f;
        [SerializeField] private float steeringDegrees = 28f;
        [SerializeField] private float topSpeedKph = 120f;
        [SerializeField] private Transform centerOfMass;
        private Rigidbody body;
        private float throttle;
        private float steering;
        private bool brake;

        public float SpeedKph => body == null ? 0f : body.linearVelocity.magnitude * 3.6f;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.mass = Mathf.Max(900f, body.mass);
            body.linearDamping = 0.08f;
            body.angularDamping = 1.8f;
            if (centerOfMass != null) body.centerOfMass = transform.InverseTransformPoint(centerOfMass.position);
        }

        public void SetControls(float throttleInput, float steeringInput, bool brakeInput)
        {
            throttle = Mathf.Clamp(throttleInput, -1f, 1f);
            steering = Mathf.Clamp(steeringInput, -1f, 1f);
            brake = brakeInput;
        }

        private void FixedUpdate()
        {
            float speed = SpeedKph;
            if (Mathf.Abs(throttle) > 0.01f && speed < topSpeedKph)
                body.AddForce(transform.forward * (throttle * acceleration), ForceMode.Force);

            if (brake)
                body.AddForce(-body.linearVelocity.normalized * braking, ForceMode.Force);

            float steerFactor = Mathf.Clamp01(speed / 12f);
            if (body.linearVelocity.sqrMagnitude > 0.5f)
            {
                float direction = Vector3.Dot(body.linearVelocity, transform.forward) >= 0f ? 1f : -1f;
                float yaw = steering * steeringDegrees * steerFactor * direction * Time.fixedDeltaTime;
                body.MoveRotation(body.rotation * Quaternion.Euler(0f, yaw, 0f));
            }
        }
    }
}