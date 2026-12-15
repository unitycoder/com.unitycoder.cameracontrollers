using UnityEngine;

namespace UnityCoder.CameraControllers
{
    public enum FlightStyle { Airplane, Helicopter, Spacecraft, Drone, FreeFlight }
    [DisallowMultipleComponent, RequireComponent(typeof(Rigidbody))]
    [AddComponentMenu("Camera Controllers/Arcade Flight")]
    public sealed class FlightMotor : MonoBehaviour
    {
        public FlightStyle style;
        public ControllerInput input;
        public float speed = 24, acceleration = 18, turnSpeed = 90, climbSpeed = 12, minimumAirSpeed = 8;
        public float mouseSteering = 1;
        private Rigidbody body;
        private ControllerFrame frame;
        private Vector2 pendingLook;
        private float throttle = .5f;
        private void Awake()
        {
            body = GetComponent<Rigidbody>(); body.useGravity = false; body.interpolation = RigidbodyInterpolation.Interpolate;
            if (!input) input = GetComponent<ControllerInput>(); if (!input) input = gameObject.AddComponent<ControllerInput>();
        }
        private void Update() { frame = input.Read(); pendingLook += frame.Look; }
        private void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime; Vector2 look = pendingLook; pendingLook = Vector2.zero;
            Quaternion rotation = body.rotation;
            bool plane = style == FlightStyle.Airplane;
            bool level = style == FlightStyle.Helicopter || style == FlightStyle.Drone;
            if (level) rotation *= Quaternion.Euler(0, look.x * mouseSteering, 0);
            else rotation *= Quaternion.Euler(-look.y * mouseSteering, look.x * mouseSteering, -frame.Roll * turnSpeed * dt);
            Vector3 desired;
            if (plane)
            {
                throttle = Mathf.Clamp01(throttle + frame.Move.y * dt * .5f);
                rotation *= Quaternion.Euler(0, frame.Move.x * turnSpeed * dt * .5f, -frame.Move.x * turnSpeed * dt * .7f);
                desired = rotation * Vector3.forward * Mathf.Lerp(minimumAirSpeed, Mathf.Max(minimumAirSpeed, speed), throttle);
            }
            else desired = rotation * (new Vector3(frame.Move.x, level ? 0 : frame.Lift, frame.Move.y) * speed) + (level ? Vector3.up * frame.Lift * climbSpeed : Vector3.zero);
            body.MoveRotation(rotation);
            body.linearVelocity = Vector3.MoveTowards(body.linearVelocity, desired, acceleration * dt);
        }
    }
}
