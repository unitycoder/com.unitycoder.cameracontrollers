using UnityEngine;
using UnityEngine.Events;

namespace UnityCoder.CameraControllers
{
    public enum CharacterStyle3D { FirstPerson, ThirdPerson, Platformer, TopDown, Isometric, TwinStick, ClickToMove, SideScroller, Tank, FreeFly }
    [DisallowMultipleComponent, RequireComponent(typeof(CharacterController))]
    [AddComponentMenu("Camera Controllers/Character 3D")]
    public sealed class CharacterMotor3D : MonoBehaviour
    {
        public CharacterStyle3D style = CharacterStyle3D.ThirdPerson;
        public ControllerInput input;
        public Transform view;
        public bool cameraRelative = true, allowJump = true, allowSprint = true, allowCrouch = true;
        public float speed = 5, sprintSpeed = 8, crouchSpeed = 2.5f, acceleration = 22, airAcceleration = 8, rotationSpeed = 720;
        public float gravity = -24, jumpHeight = 1.4f, coyoteTime = .12f, jumpBuffer = .12f, crouchHeight = 1.05f;
        public float stopDistance = .3f, clickRange = 300;
        public LayerMask clickMask = ~0;
        public LayerMask obstructionMask = ~0;
        public UnityEvent onJump = new UnityEvent(), onLand = new UnityEvent();
        private CharacterController body;
        private Vector3 velocity, destination;
        private bool hasDestination, wasGrounded;
        private float vertical, lastGround = -999, lastJump = -999, standingHeight;
        private Vector3 standingCenter;
        private readonly Collider[] overlap = new Collider[32];
        public Vector3 Velocity => velocity + Vector3.up * vertical;
        public bool Grounded => body != null && body.isGrounded;
        private void Awake()
        {
            body = GetComponent<CharacterController>();
            if (!input) input = GetComponent<ControllerInput>();
            if (!input) input = gameObject.AddComponent<ControllerInput>();
            if (!view && Camera.main) view = Camera.main.transform;
            standingHeight = body.height; standingCenter = body.center;
        }
        private Vector3 Forward()
        {
            Vector3 f = cameraRelative && view ? Vector3.ProjectOnPlane(view.forward, Vector3.up) : Vector3.forward;
            if (f.sqrMagnitude < .001f && view) f = Vector3.Cross(view.right, Vector3.up);
            return f.sqrMagnitude > .001f ? f.normalized : Vector3.forward;
        }
        private void Update()
        {
            var f = input.Read(); float dt = Time.deltaTime;
            if (dt <= 0) return;
            bool ground = body.isGrounded;
            if (ground) lastGround = Time.time;
            if (f.Jump) lastJump = Time.time;
            Vector3 forward = Forward(), right = Vector3.Cross(Vector3.up, forward);
            Vector3 wish = right * f.Move.x + forward * f.Move.y;
            if (style == CharacterStyle3D.SideScroller) wish = Vector3.right * f.Move.x;
            if (style == CharacterStyle3D.Tank)
            {
                transform.Rotate(0, f.Move.x * rotationSpeed * .3f * dt, 0);
                wish = transform.forward * f.Move.y;
            }
            if (style == CharacterStyle3D.ClickToMove)
            {
                Camera cam = view ? view.GetComponent<Camera>() : Camera.main;
                if (f.Click && cam && Physics.Raycast(cam.ScreenPointToRay(f.Pointer), out var hit, clickRange, clickMask, QueryTriggerInteraction.Ignore) && !hit.transform.IsChildOf(transform)) { destination = hit.point; hasDestination = true; }
                if (f.Move.sqrMagnitude > .02f) hasDestination = false;
                if (hasDestination)
                {
                    Vector3 delta = Vector3.ProjectOnPlane(destination - transform.position, Vector3.up);
                    if (delta.magnitude <= stopDistance) { hasDestination = false; wish = Vector3.zero; }
                    else wish = delta.normalized;
                }
            }
            if (style == CharacterStyle3D.FreeFly)
            {
                wish = (view ? view.right * f.Move.x + view.forward * f.Move.y : wish) + Vector3.up * f.Lift;
                vertical = 0;
            }
            else
            {
                if (ground && vertical < 0) vertical = -2;
                if (allowJump && Time.time - lastGround <= coyoteTime && Time.time - lastJump <= jumpBuffer && vertical <= 0)
                {
                    vertical = Mathf.Sqrt(Mathf.Max(0, -2 * gravity * jumpHeight)); lastGround = lastJump = -999; onJump.Invoke();
                }
                vertical += gravity * dt;
            }
            bool crouching = allowCrouch && f.Crouch && style != CharacterStyle3D.FreeFly;
            UpdateCrouch(crouching);
            crouching = body.height < standingHeight - .01f;
            float maxSpeed = crouching ? crouchSpeed : allowSprint && f.Sprint ? sprintSpeed : speed;
            velocity = Vector3.MoveTowards(velocity, Vector3.ClampMagnitude(wish, 1) * maxSpeed, (ground || style == CharacterStyle3D.FreeFly ? acceleration : airAcceleration) * dt);
            Vector3 face = wish;
            if (style == CharacterStyle3D.FirstPerson) face = forward;
            if (style == CharacterStyle3D.TwinStick)
            {
                if (f.Aim.sqrMagnitude > .05f) face = right * f.Aim.x + forward * f.Aim.y;
                else if (view && view.TryGetComponent<Camera>(out var cam) && new Plane(Vector3.up, transform.position).Raycast(cam.ScreenPointToRay(f.Pointer), out float enter)) face = cam.ScreenPointToRay(f.Pointer).GetPoint(enter) - transform.position;
            }
            if (style != CharacterStyle3D.Tank && style != CharacterStyle3D.FreeFly && Vector3.ProjectOnPlane(face, Vector3.up).sqrMagnitude > .001f)
                transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(Vector3.ProjectOnPlane(face, Vector3.up)), rotationSpeed * dt);
            CollisionFlags flags = body.Move((velocity + Vector3.up * vertical) * dt);
            if ((flags & CollisionFlags.Above) != 0 && vertical > 0) vertical = 0;
            if (!wasGrounded && body.isGrounded) onLand.Invoke();
            wasGrounded = body.isGrounded;
        }
        private void UpdateCrouch(bool crouch)
        {
            float h = Mathf.Clamp(crouchHeight, body.radius * 2, standingHeight);
            if (crouch) { body.height = h; body.center = standingCenter - Vector3.up * (standingHeight - h) * .5f; }
            else if (body.height < standingHeight - .01f)
            {
                Vector3 center = transform.TransformPoint(standingCenter);
                float scale = Mathf.Max(Mathf.Abs(transform.lossyScale.x), Mathf.Abs(transform.lossyScale.z));
                float radius = Mathf.Max(.01f, body.radius * scale - .03f);
                float half = Mathf.Max(0, standingHeight * Mathf.Abs(transform.lossyScale.y) * .5f - radius - .04f);
                int count = Physics.OverlapCapsuleNonAlloc(center - transform.up * half, center + transform.up * half, radius, overlap, obstructionMask, QueryTriggerInteraction.Ignore);
                if (count == overlap.Length) return;
                for (int i = 0; i < count; i++) if (overlap[i] && !overlap[i].transform.IsChildOf(transform)) return;
                body.height = standingHeight; body.center = standingCenter;
            }
        }
    }
}
