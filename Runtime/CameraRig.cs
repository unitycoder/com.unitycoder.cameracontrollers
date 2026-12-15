using UnityEngine;

namespace UnityCoder.CameraControllers
{
    public enum CameraStyle { FirstPerson, Orbit, Shoulder, Chase, FixedFollow, SideScroll, TopDown2D, Isometric, TopDown, Strategy, Pan2D, FreeFly, CinematicOrbit, Rail, Fixed, LookAt }
    [DisallowMultipleComponent, RequireComponent(typeof(Camera))]
    [AddComponentMenu("Camera Controllers/Camera Rig")]
    public sealed class CameraRig : MonoBehaviour
    {
        public CameraStyle style = CameraStyle.Orbit;
        public ControllerInput input;
        public Transform target;
        public Vector3 targetOffset = new Vector3(0, .7f, 0);
        public Vector3 fixedOffset = new Vector3(0, 5, -8);
        public float yaw, pitch = 20, distance = 6, minDistance = 1, maxDistance = 30, minPitch = -70, maxPitch = 80;
        public float followSharpness = 12, lookSharpness = 18, moveSpeed = 12, zoomSpeed = 2, shoulder = .65f;
        public bool lockCursor = true, rotateOnlyWhileHeld, avoidObstacles = true, edgeScroll, useOrthographic;
        public float edgePixels = 18, collisionRadius = .22f, orthographicSize = 6, autoOrbitSpeed = 15;
        public LayerMask obstacleMask = ~0;
        public Transform[] railPoints;
        public float railSpeed = 3;
        public bool loopRail = true;
        private Camera cam;
        private CharacterController targetBody;
        private float originalHeight;
        private Vector3 pivot;
        private int railIndex;
        private bool initialized, ownsCursor;
        private CursorLockMode previousLock;
        private bool previousVisible;
        private readonly RaycastHit[] hits = new RaycastHit[32];
        private bool CursorMode => style == CameraStyle.FirstPerson || style == CameraStyle.Orbit || style == CameraStyle.Shoulder || style == CameraStyle.FreeFly || style == CameraStyle.Chase;
        private void Awake()
        {
            cam = GetComponent<Camera>(); if (!input) input = GetComponent<ControllerInput>(); if (!input) input = gameObject.AddComponent<ControllerInput>();
            cam.orthographic = useOrthographic; if (useOrthographic) cam.orthographicSize = orthographicSize;
            if (target) { targetBody = target.GetComponent<CharacterController>(); if (targetBody) originalHeight = targetBody.height; }
            pivot = target ? target.position + targetOffset : transform.position;
            if (!target && style == CameraStyle.Strategy) pivot = transform.position + transform.forward * distance;
        }
        private void OnEnable() { if (lockCursor && CursorMode && !Application.isMobilePlatform) SetCursor(true); initialized = false; }
        private void OnDisable() { SetCursor(false); }
        private void SetCursor(bool capture)
        {
            if (capture && !ownsCursor) { previousLock = Cursor.lockState; previousVisible = Cursor.visible; Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; ownsCursor = true; }
            else if (!capture && ownsCursor) { Cursor.lockState = previousLock; Cursor.visible = previousVisible; ownsCursor = false; }
        }
        private void LateUpdate()
        {
            var f = input.Read(); float dt = Time.deltaTime;
            if (f.ToggleCursor && lockCursor && CursorMode && !Application.isMobilePlatform) SetCursor(!ownsCursor);
            if (f.Click && lockCursor && CursorMode && !ownsCursor && !f.ToggleCursor && !Application.isMobilePlatform) SetCursor(true);
            bool look = (!rotateOnlyWhileHeld || f.Rotate) && (!lockCursor || !CursorMode || ownsCursor || Application.isMobilePlatform || f.Rotate);
            if (look && (style == CameraStyle.FirstPerson || style == CameraStyle.Orbit || style == CameraStyle.Shoulder || style == CameraStyle.FreeFly || style == CameraStyle.Strategy))
            { yaw += f.Look.x; pitch = Mathf.Clamp(pitch - f.Look.y, minPitch, maxPitch); }
            if (style == CameraStyle.CinematicOrbit) yaw += autoOrbitSpeed * dt;
            Quaternion orbit = Quaternion.Euler(pitch, yaw, 0);
            Vector3 focus = target ? target.position + targetOffset : pivot;
            if (style == CameraStyle.FirstPerson && targetBody) focus += Vector3.up * (targetBody.height - originalHeight);
            Vector3 pos = transform.position; Quaternion rot = transform.rotation;
            if (style != CameraStyle.Fixed && style != CameraStyle.FirstPerson && style != CameraStyle.Rail && style != CameraStyle.LookAt)
            {
                if (cam.orthographic) cam.orthographicSize = Mathf.Clamp(cam.orthographicSize - f.Zoom * zoomSpeed, minDistance, maxDistance);
                else distance = Mathf.Clamp(distance - f.Zoom * zoomSpeed, minDistance, maxDistance);
            }
            switch (style)
            {
                case CameraStyle.FirstPerson:
                    if (target) pos = focus; rot = orbit; break;
                case CameraStyle.Orbit: case CameraStyle.Shoulder: case CameraStyle.CinematicOrbit:
                    pos = focus - orbit * Vector3.forward * distance + orbit * Vector3.right * (style == CameraStyle.Shoulder ? shoulder : 0); rot = orbit; break;
                case CameraStyle.Chase:
                    if (target) { Vector3 flat = Vector3.ProjectOnPlane(target.forward, Vector3.up); if (flat.sqrMagnitude < .001f) flat = Vector3.forward; rot = Quaternion.Euler(pitch, Mathf.Atan2(flat.x, flat.z) * Mathf.Rad2Deg, 0); pos = focus - rot * Vector3.forward * distance; } break;
                case CameraStyle.FixedFollow: pos = focus + fixedOffset; rot = SafeLook(focus - pos, Vector3.up, rot); break;
                case CameraStyle.SideScroll: case CameraStyle.TopDown2D:
                    pos = new Vector3(focus.x, focus.y, focus.z - distance); rot = Quaternion.identity; break;
                case CameraStyle.Isometric: case CameraStyle.TopDown:
                    pos = focus - orbit * Vector3.forward * distance; rot = orbit; break;
                case CameraStyle.Strategy:
                    Vector2 pan = f.Move;
                    if (edgeScroll && !Application.isMobilePlatform && f.Pointer.x >= 0 && f.Pointer.y >= 0 && f.Pointer.x <= Screen.width && f.Pointer.y <= Screen.height)
                    { pan += new Vector2((f.Pointer.x > Screen.width - edgePixels ? 1 : 0) - (f.Pointer.x < edgePixels ? 1 : 0), (f.Pointer.y > Screen.height - edgePixels ? 1 : 0) - (f.Pointer.y < edgePixels ? 1 : 0)); }
                    Quaternion flatRot = Quaternion.Euler(0, yaw, 0);
                    pivot += flatRot * new Vector3(pan.x, 0, pan.y) * moveSpeed * dt;
                    if (f.Pan) pivot -= flatRot * new Vector3(f.Look.x, 0, f.Look.y) * .15f;
                    pos = pivot - orbit * Vector3.forward * distance; rot = orbit; break;
                case CameraStyle.Pan2D:
                    pivot += new Vector3(f.Move.x, f.Move.y, 0) * moveSpeed * dt;
                    if (f.Pan || f.Rotate) pivot -= new Vector3(f.Look.x, f.Look.y, 0) * .1f;
                    pos = new Vector3(pivot.x, pivot.y, target ? target.position.z - distance : pivot.z); rot = Quaternion.identity; break;
                case CameraStyle.FreeFly:
                    rot = orbit; pos += (rot * new Vector3(f.Move.x, 0, f.Move.y) + Vector3.up * f.Lift) * moveSpeed * (f.Sprint ? 3 : 1) * dt; break;
                case CameraStyle.Rail:
                    if (railPoints != null && railPoints.Length > 0)
                    {
                        railIndex = Mathf.Clamp(railIndex, 0, railPoints.Length - 1);
                        Transform p = railPoints[railIndex];
                        if (p) { pos = Vector3.MoveTowards(pos, p.position, railSpeed * dt); if (Vector3.Distance(pos, p.position) < .02f) railIndex = loopRail ? (railIndex + 1) % railPoints.Length : Mathf.Min(railIndex + 1, railPoints.Length - 1); if (!target) rot = p.rotation; }
                        else railIndex = (railIndex + 1) % railPoints.Length;
                    }
                    if (target) rot = SafeLook(focus - pos, Vector3.up, rot); break;
                case CameraStyle.LookAt: if (target) rot = SafeLook(focus - pos, Vector3.up, rot); break;
            }
            bool collision = avoidObstacles && target && (style == CameraStyle.Orbit || style == CameraStyle.Shoulder || style == CameraStyle.Chase || style == CameraStyle.FixedFollow || style == CameraStyle.CinematicOrbit);
            if (collision) pos = Clip(focus, pos);
            bool immediate = !initialized || style == CameraStyle.FirstPerson || style == CameraStyle.FreeFly || style == CameraStyle.Rail;
            Vector3 next = immediate ? pos : Vector3.Lerp(transform.position, pos, 1 - Mathf.Exp(-followSharpness * dt));
            if (collision) next = Clip(focus, next);
            transform.SetPositionAndRotation(next, immediate ? rot : Quaternion.Slerp(transform.rotation, rot, 1 - Mathf.Exp(-lookSharpness * dt)));
            initialized = true;
        }
        private Vector3 Clip(Vector3 focus, Vector3 pos)
        {
            Vector3 delta = pos - focus; float len = delta.magnitude; if (len < .001f) return pos;
            Vector3 dir = delta / len;
            int n = Physics.SphereCastNonAlloc(focus, collisionRadius, dir, hits, len, obstacleMask, QueryTriggerInteraction.Ignore);
            float nearest = len;
            for (int i = 0; i < n; i++) if (hits[i].collider && !hits[i].collider.transform.IsChildOf(target)) nearest = Mathf.Min(nearest, Mathf.Max(.05f, hits[i].distance - .04f));
            return focus + dir * nearest;
        }
        private static Quaternion SafeLook(Vector3 dir, Vector3 up, Quaternion fallback) => dir.sqrMagnitude > .0001f ? Quaternion.LookRotation(dir, Mathf.Abs(Vector3.Dot(dir.normalized, up)) > .999f ? Vector3.forward : up) : fallback;
    }
}
