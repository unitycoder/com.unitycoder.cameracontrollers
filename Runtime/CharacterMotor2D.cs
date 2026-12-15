using UnityEngine;
using UnityEngine.Events;

namespace UnityCoder.CameraControllers
{
    public enum CharacterStyle2D { Platformer, TopDown, TwinStick, Swimming, AutoRunner }
    [DisallowMultipleComponent, RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    [AddComponentMenu("Camera Controllers/Character 2D")]
    public sealed class CharacterMotor2D : MonoBehaviour
    {
        public CharacterStyle2D style;
        public ControllerInput input;
        public Transform visual;
        public float speed = 7, acceleration = 45, jumpSpeed = 11, gravityScale = 3, coyoteTime = .12f, jumpBuffer = .12f, groundProbe = .12f;
        public int extraJumps;
        public bool variableJump = true, flipVisual = true;
        public LayerMask groundMask = ~0;
        public UnityEvent onJump = new UnityEvent(), onLand = new UnityEvent();
        private Rigidbody2D body;
        private Collider2D shape;
        private ControllerFrame frame;
        private float lastGround = -999, lastJump = -999;
        private int remaining;
        private bool grounded, wasGrounded;
        private Vector3 visualScale;
        private readonly RaycastHit2D[] hits = new RaycastHit2D[16];
        public bool Grounded => grounded;
        private bool Platform => style == CharacterStyle2D.Platformer || style == CharacterStyle2D.AutoRunner;
        private void Awake()
        {
            body = GetComponent<Rigidbody2D>(); shape = GetComponent<Collider2D>();
            if (!input) input = GetComponent<ControllerInput>(); if (!input) input = gameObject.AddComponent<ControllerInput>();
            if (visual) visualScale = visual.localScale;
            body.gravityScale = Platform ? gravityScale : 0; body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
        }
        private void Update()
        {
            frame = input.Read(); if (frame.Jump) lastJump = Time.time;
            if (visual && flipVisual && Mathf.Abs(frame.Move.x) > .05f && style != CharacterStyle2D.TwinStick)
                visual.localScale = new Vector3(Mathf.Abs(visualScale.x) * Mathf.Sign(frame.Move.x), visualScale.y, visualScale.z);
            if (visual && style == CharacterStyle2D.TwinStick)
            {
                Vector2 aim = frame.Aim;
                if (aim.sqrMagnitude < .04f && Camera.main)
                {
                    var ray = Camera.main.ScreenPointToRay(frame.Pointer);
                    if (new Plane(Vector3.forward, transform.position).Raycast(ray, out float d)) aim = (Vector2)(ray.GetPoint(d) - transform.position);
                }
                if (aim.sqrMagnitude > .01f) visual.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg - 90);
            }
        }
        private void FixedUpdate()
        {
            var v = body.linearVelocity; float dt = Time.fixedDeltaTime;
            body.gravityScale = Platform ? gravityScale : 0;
            if (!Platform) { body.linearVelocity = Vector2.MoveTowards(v, frame.Move * speed, acceleration * dt); return; }
            var filter = new ContactFilter2D { useLayerMask = true, layerMask = groundMask, useTriggers = false };
            int count = shape.Cast(Vector2.down, filter, hits, groundProbe);
            grounded = false;
            for (int i = 0; i < count; i++) if (hits[i].normal.y > .45f && hits[i].collider && hits[i].collider.attachedRigidbody != body) { grounded = true; break; }
            if (grounded && v.y <= .1f) { lastGround = Time.time; remaining = extraJumps; if (!wasGrounded) onLand.Invoke(); }
            bool canGroundJump = Time.time - lastGround <= coyoteTime;
            if (Time.time - lastJump <= jumpBuffer && (canGroundJump || remaining > 0))
            {
                if (!canGroundJump) remaining--;
                v.y = jumpSpeed; lastGround = lastJump = -999; grounded = false; onJump.Invoke();
            }
            if (variableJump && !frame.JumpHeld && v.y > jumpSpeed * .5f) v.y = jumpSpeed * .5f;
            float x = style == CharacterStyle2D.AutoRunner ? 1 : frame.Move.x;
            v.x = Mathf.MoveTowards(v.x, x * speed, acceleration * dt);
            body.linearVelocity = v; wasGrounded = grounded;
        }
    }
}
