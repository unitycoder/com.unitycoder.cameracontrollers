using UnityEngine;

namespace UnityCoder.CameraControllers
{
    public enum VehicleStyle { Car, Kart, Drift, Bike, Tank, Hovercraft, Boat }
    [DisallowMultipleComponent, RequireComponent(typeof(Rigidbody))]
    [AddComponentMenu("Camera Controllers/Arcade Vehicle")]
    public sealed class VehicleMotor : MonoBehaviour
    {
        public VehicleStyle style;
        public ControllerInput input;
        public Transform visual;
        public float maxSpeed = 24, reverseSpeed = 9, acceleration = 15, braking = 30, steering = 105, grip = 8, groundProbe = 1.5f;
        public float hoverHeight = 1.25f, hoverSpring = 35, hoverDamping = 8, bikeLean = 25;
        public LayerMask surfaceMask = ~0;
        private Rigidbody body;
        private ControllerFrame frame;
        private Quaternion visualRest;
        private readonly RaycastHit[] hits = new RaycastHit[16];
        public float Speed => body ? body.linearVelocity.magnitude : 0;
        private void Awake()
        {
            body = GetComponent<Rigidbody>(); if (!input) input = GetComponent<ControllerInput>(); if (!input) input = gameObject.AddComponent<ControllerInput>();
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.constraints |= RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            if (visual) visualRest = visual.localRotation;
        }
        private void Update()
        {
            frame = input.Read();
            if (style == VehicleStyle.Bike && visual && visual != transform) visual.localRotation = Quaternion.Slerp(visual.localRotation, visualRest * Quaternion.Euler(0, 0, -frame.Move.x * bikeLean), 1 - Mathf.Exp(-8 * Time.deltaTime));
        }
        private void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime; Vector3 v = body.linearVelocity;
            bool hover = style == VehicleStyle.Hovercraft || style == VehicleStyle.Boat;
            float distance = float.PositiveInfinity;
            int n = Physics.RaycastNonAlloc(body.position + Vector3.up * .15f, Vector3.down, hits, hover ? hoverHeight * 4 : groundProbe, surfaceMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++) if (hits[i].collider && !hits[i].collider.transform.IsChildOf(transform)) distance = Mathf.Min(distance, hits[i].distance);
            if (hover && !float.IsInfinity(distance)) body.AddForce(Vector3.up * ((hoverHeight - distance) * hoverSpring - v.y * hoverDamping - Physics.gravity.y), ForceMode.Acceleration);
            bool grounded = !float.IsInfinity(distance);
            if (!grounded) return;
            float forward = Vector3.Dot(v, transform.forward), lateral = Vector3.Dot(v, transform.right);
            float goal = frame.Move.y * (frame.Move.y >= 0 ? maxSpeed : reverseSpeed);
            float next = Mathf.MoveTowards(forward, frame.Brake ? 0 : goal, (frame.Brake ? braking : acceleration) * dt);
            float traction = frame.Brake && style == VehicleStyle.Drift ? grip * .1f : grip;
            float side = Mathf.MoveTowards(lateral, 0, traction * dt);
            body.linearVelocity = transform.forward * next + transform.right * side + Vector3.up * v.y;
            float factor = style == VehicleStyle.Tank || hover ? 1 : Mathf.Clamp01(Mathf.Abs(next) / 3) * Mathf.Sign(next);
            body.MoveRotation(body.rotation * Quaternion.Euler(0, frame.Move.x * steering * factor * dt, 0));
        }
    }
}
