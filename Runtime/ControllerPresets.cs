using UnityEngine;

namespace UnityCoder.CameraControllers
{
    public enum MotorKind { None, Character3D, Character2D, Vehicle, Flight }
    public sealed class ControllerPreset
    {
        public readonly string Name, Group, Description;
        public readonly MotorKind Motor;
        public readonly int MotorStyle;
        public readonly CameraStyle Camera;
        public readonly float Speed, Distance, Pitch, Yaw;
        public readonly bool Mobile, Orthographic;
        public ControllerPreset(string name, string group, string description, MotorKind motor, int motorStyle, CameraStyle camera, float speed, float distance, float pitch, float yaw = 0, bool mobile = false, bool orthographic = false)
        { Name = name; Group = group; Description = description; Motor = motor; MotorStyle = motorStyle; Camera = camera; Speed = speed; Distance = distance; Pitch = pitch; Yaw = yaw; Mobile = mobile; Orthographic = orthographic; }
    }
    public static class ControllerPresets
    {
        public static ControllerPreset[] Create() => new ControllerPreset[]
        {
            new ControllerPreset("Classic FPS", "3D Character", "Walking, sprint, crouch, mouse look and jumping.", MotorKind.Character3D, (int)CharacterStyle3D.FirstPerson, CameraStyle.FirstPerson, 5f, 0f, 0f, 0f, false, false),
            new ControllerPreset("Minecraft-style FPS", "3D Character", "Block-world style walking and jumping.", MotorKind.Character3D, (int)CharacterStyle3D.FirstPerson, CameraStyle.FirstPerson, 4.3f, 0f, 0f, 0f, false, false),
            new ControllerPreset("Quake-style FPS", "3D Character", "Fast arena movement and air control; no strafe-jump simulation.", MotorKind.Character3D, (int)CharacterStyle3D.FirstPerson, CameraStyle.FirstPerson, 9f, 0f, 0f, 0f, false, false),
            new ControllerPreset("Tactical FPS", "3D Character", "Slower grounded FPS.", MotorKind.Character3D, (int)CharacterStyle3D.FirstPerson, CameraStyle.FirstPerson, 3.6f, 0f, 0f, 0f, false, false),
            new ControllerPreset("Third Person Adventure", "3D Character", "Camera-relative adventure movement.", MotorKind.Character3D, (int)CharacterStyle3D.ThirdPerson, CameraStyle.Orbit, 5f, 6f, 20f, 0f, false, false),
            new ControllerPreset("Fortnite-style Third Person", "3D Character", "Shoulder camera and fast movement.", MotorKind.Character3D, (int)CharacterStyle3D.ThirdPerson, CameraStyle.Shoulder, 6f, 5f, 12f, 0f, false, false),
            new ControllerPreset("GTA-style Third Person", "3D Character", "Free orbit, running and jumping.", MotorKind.Character3D, (int)CharacterStyle3D.ThirdPerson, CameraStyle.Orbit, 5.5f, 5f, 15f, 0f, false, false),
            new ControllerPreset("Souls-style Third Person", "3D Character", "Weighted movement; no combat or lock-on.", MotorKind.Character3D, (int)CharacterStyle3D.ThirdPerson, CameraStyle.Orbit, 4f, 5f, 18f, 0f, false, false),
            new ControllerPreset("3D Platformer", "3D Character", "Responsive movement and jumping.", MotorKind.Character3D, (int)CharacterStyle3D.Platformer, CameraStyle.Orbit, 6f, 7f, 25f, 0f, false, false),
            new ControllerPreset("Mario-style 3D Platformer", "3D Character", "Quick acceleration and high jump.", MotorKind.Character3D, (int)CharacterStyle3D.Platformer, CameraStyle.Orbit, 7f, 8f, 30f, 0f, false, false),
            new ControllerPreset("3D Side Scroller", "3D Character", "World X movement and jumping.", MotorKind.Character3D, (int)CharacterStyle3D.SideScroller, CameraStyle.FixedFollow, 6f, 10f, 0f, 0f, false, false),
            new ControllerPreset("Top Down 3D", "3D Character", "Overhead camera and direct movement.", MotorKind.Character3D, (int)CharacterStyle3D.TopDown, CameraStyle.TopDown, 6f, 13f, 90f, 0f, false, true),
            new ControllerPreset("Isometric RPG", "3D Character", "Isometric camera and direct movement.", MotorKind.Character3D, (int)CharacterStyle3D.Isometric, CameraStyle.Isometric, 5f, 14f, 40f, 45f, false, true),
            new ControllerPreset("Diablo-style RPG", "3D Character", "Click to move in a straight line, with keyboard override.", MotorKind.Character3D, (int)CharacterStyle3D.ClickToMove, CameraStyle.Isometric, 6f, 16f, 50f, 45f, false, true),
            new ControllerPreset("Twin Stick Shooter 3D", "3D Character", "Move independently of mouse or stick aim.", MotorKind.Character3D, (int)CharacterStyle3D.TwinStick, CameraStyle.TopDown, 6f, 13f, 90f, 0f, false, true),
            new ControllerPreset("Resident Evil-style Tank", "3D Character", "Turn with A/D and move forward or backward with W/S.", MotorKind.Character3D, (int)CharacterStyle3D.Tank, CameraStyle.FixedFollow, 3.5f, 9f, 35f, 0f, false, false),
            new ControllerPreset("Noclip-style Free Movement", "3D Character", "Gravity-free character movement with collision; Q/E altitude.", MotorKind.Character3D, (int)CharacterStyle3D.FreeFly, CameraStyle.FirstPerson, 8f, 0f, 0f, 0f, false, false),
            new ControllerPreset("2D Platformer", "2D Character", "Physics-based jumping and horizontal movement.", MotorKind.Character2D, (int)CharacterStyle2D.Platformer, CameraStyle.SideScroll, 7f, 10f, 0f, 0f, false, true),
            new ControllerPreset("Terraria-style 2D", "2D Character", "Side-view movement and jumping.", MotorKind.Character2D, (int)CharacterStyle2D.Platformer, CameraStyle.SideScroll, 6f, 10f, 0f, 0f, false, true),
            new ControllerPreset("Metroidvania", "2D Character", "Platform movement with an extra air jump.", MotorKind.Character2D, (int)CharacterStyle2D.Platformer, CameraStyle.SideScroll, 8f, 10f, 0f, 0f, false, true),
            new ControllerPreset("Sonic-style Fast Platformer", "2D Character", "Fast movement; no loops or momentum simulation.", MotorKind.Character2D, (int)CharacterStyle2D.Platformer, CameraStyle.SideScroll, 13f, 10f, 0f, 0f, false, true),
            new ControllerPreset("2D Auto Runner", "2D Character", "Automatically runs right; jump to clear obstacles.", MotorKind.Character2D, (int)CharacterStyle2D.AutoRunner, CameraStyle.SideScroll, 8f, 10f, 0f, 0f, false, true),
            new ControllerPreset("Zelda-style Top Down 2D", "2D Character", "Four-way or diagonal movement on the XY plane.", MotorKind.Character2D, (int)CharacterStyle2D.TopDown, CameraStyle.TopDown2D, 6f, 10f, 0f, 0f, false, true),
            new ControllerPreset("2D Twin Stick Shooter", "2D Character", "Independent aiming and movement; no weapons.", MotorKind.Character2D, (int)CharacterStyle2D.TwinStick, CameraStyle.TopDown2D, 7f, 10f, 0f, 0f, false, true),
            new ControllerPreset("2D Swimming", "2D Character", "Gravity-free XY movement with gentle acceleration.", MotorKind.Character2D, (int)CharacterStyle2D.Swimming, CameraStyle.TopDown2D, 4f, 10f, 0f, 0f, false, true),
            new ControllerPreset("Arcade Car", "Vehicles", "Accelerate, reverse, steer and brake.", MotorKind.Vehicle, (int)VehicleStyle.Car, CameraStyle.Chase, 27f, 7f, 18f, 0f, false, false),
            new ControllerPreset("Mario Kart-style Kart", "Vehicles", "Responsive arcade kart steering.", MotorKind.Vehicle, (int)VehicleStyle.Kart, CameraStyle.Chase, 20f, 7f, 18f, 0f, false, false),
            new ControllerPreset("Drift Car", "Vehicles", "Reduced lateral grip and handbrake.", MotorKind.Vehicle, (int)VehicleStyle.Drift, CameraStyle.Chase, 28f, 7f, 18f, 0f, false, false),
            new ControllerPreset("Arcade Motorbike", "Vehicles", "Arcade steering and visual bike lean.", MotorKind.Vehicle, (int)VehicleStyle.Bike, CameraStyle.Chase, 24f, 7f, 18f, 0f, false, false),
            new ControllerPreset("Tracked Tank", "Vehicles", "Turn in place and drive.", MotorKind.Vehicle, (int)VehicleStyle.Tank, CameraStyle.Chase, 12f, 7f, 18f, 0f, false, false),
            new ControllerPreset("Hovercraft", "Vehicles", "Spring-based hover and sliding.", MotorKind.Vehicle, (int)VehicleStyle.Hovercraft, CameraStyle.Chase, 22f, 7f, 18f, 0f, false, false),
            new ControllerPreset("Arcade Boat", "Vehicles", "Hover over a flat water collider; no fluid simulation.", MotorKind.Vehicle, (int)VehicleStyle.Boat, CameraStyle.Chase, 15f, 7f, 18f, 0f, false, false),
            new ControllerPreset("Airplane", "Flight", "Forward throttle, pitch, yaw and roll.", MotorKind.Flight, (int)FlightStyle.Airplane, CameraStyle.Chase, 35f, 10f, 15f, 0f, false, false),
            new ControllerPreset("Helicopter", "Flight", "Horizontal travel, altitude and yaw.", MotorKind.Flight, (int)FlightStyle.Helicopter, CameraStyle.Chase, 18f, 10f, 15f, 0f, false, false),
            new ControllerPreset("Spacecraft", "Flight", "Six-direction flight and roll.", MotorKind.Flight, (int)FlightStyle.Spacecraft, CameraStyle.Chase, 30f, 10f, 15f, 0f, false, false),
            new ControllerPreset("Drone", "Flight", "Level flight with altitude and yaw.", MotorKind.Flight, (int)FlightStyle.Drone, CameraStyle.Chase, 14f, 10f, 15f, 0f, false, false),
            new ControllerPreset("Free Flight", "Flight", "Free 3D movement and mouse steering.", MotorKind.Flight, (int)FlightStyle.FreeFlight, CameraStyle.Chase, 20f, 10f, 15f, 0f, false, false),
            new ControllerPreset("Mobile FPS", "Mobile", "Touch stick, drag look and jump.", MotorKind.Character3D, (int)CharacterStyle3D.FirstPerson, CameraStyle.FirstPerson, 4f, 0f, 0f, 0f, true, false),
            new ControllerPreset("Mobile Third Person", "Mobile", "Touch stick and orbit camera.", MotorKind.Character3D, (int)CharacterStyle3D.ThirdPerson, CameraStyle.Orbit, 5f, 6f, 20f, 0f, true, false),
            new ControllerPreset("Mobile Top Down RPG", "Mobile", "Touch movement and isometric view.", MotorKind.Character3D, (int)CharacterStyle3D.TopDown, CameraStyle.Isometric, 5f, 14f, 45f, 45f, true, true),
            new ControllerPreset("Mobile Tap to Move RPG", "Mobile", "Tap ground to move; touch stick disabled.", MotorKind.Character3D, (int)CharacterStyle3D.ClickToMove, CameraStyle.Isometric, 5f, 14f, 45f, 45f, true, true),
            new ControllerPreset("Mobile 2D Platformer", "Mobile", "Touch movement and jump.", MotorKind.Character2D, (int)CharacterStyle2D.Platformer, CameraStyle.SideScroll, 7f, 10f, 0f, 0f, true, true),
            new ControllerPreset("Mobile Arcade Racing", "Mobile", "Touch stick steering and throttle; jump zone brakes.", MotorKind.Vehicle, (int)VehicleStyle.Car, CameraStyle.Chase, 23f, 7f, 18f, 0f, true, false),
            new ControllerPreset("FPS Camera", "Camera Only", "First-person target mount and mouse look.", MotorKind.None, 0, CameraStyle.FirstPerson, 12f, 0f, 0f, 0f, false, false),
            new ControllerPreset("Orbit Camera", "Camera Only", "Orbit a target and zoom.", MotorKind.None, 0, CameraStyle.Orbit, 12f, 7f, 25f, 0f, false, false),
            new ControllerPreset("Over Shoulder Camera", "Camera Only", "Offset orbit camera.", MotorKind.None, 0, CameraStyle.Shoulder, 12f, 5f, 12f, 0f, false, false),
            new ControllerPreset("Vehicle Chase Camera", "Camera Only", "Follows target heading.", MotorKind.None, 0, CameraStyle.Chase, 12f, 8f, 18f, 0f, false, false),
            new ControllerPreset("Fixed Offset Follow", "Camera Only", "Smooth fixed offset tracking.", MotorKind.None, 0, CameraStyle.FixedFollow, 12f, 10f, 30f, 0f, false, false),
            new ControllerPreset("Side Scrolling Camera", "Camera Only", "Orthographic XY target tracking.", MotorKind.None, 0, CameraStyle.SideScroll, 12f, 10f, 0f, 0f, false, true),
            new ControllerPreset("Top Down 2D Camera", "Camera Only", "Orthographic XY follow.", MotorKind.None, 0, CameraStyle.TopDown2D, 12f, 10f, 0f, 0f, false, true),
            new ControllerPreset("Isometric Camera", "Camera Only", "Fixed isometric angle with zoom.", MotorKind.None, 0, CameraStyle.Isometric, 12f, 15f, 40f, 45f, false, true),
            new ControllerPreset("Top Down 3D Camera", "Camera Only", "Direct overhead view.", MotorKind.None, 0, CameraStyle.TopDown, 12f, 14f, 90f, 0f, false, true),
            new ControllerPreset("RTS / Strategy Camera", "Camera Only", "WASD, edge scrolling, pan and rotate.", MotorKind.None, 0, CameraStyle.Strategy, 12f, 20f, 55f, 0f, false, false),
            new ControllerPreset("City Builder Camera", "Camera Only", "Pan, rotate and zoom over a map.", MotorKind.None, 0, CameraStyle.Strategy, 12f, 26f, 55f, 45f, false, false),
            new ControllerPreset("2D Pan and Zoom Camera", "Camera Only", "Move or drag over a 2D map.", MotorKind.None, 0, CameraStyle.Pan2D, 12f, 10f, 0f, 0f, false, true),
            new ControllerPreset("Mobile Touch Pan Camera", "Camera Only", "Drag or use touch movement over a 2D map.", MotorKind.None, 0, CameraStyle.Pan2D, 12f, 10f, 0f, 0f, true, true),
            new ControllerPreset("Spectator / Free Fly Camera", "Camera Only", "Fly with WASD, Q/E and mouse.", MotorKind.None, 0, CameraStyle.FreeFly, 12f, 6f, 15f, 0f, false, false),
            new ControllerPreset("Cinematic Orbit Camera", "Camera Only", "Automatically orbits a target.", MotorKind.None, 0, CameraStyle.CinematicOrbit, 12f, 9f, 25f, 0f, false, false),
            new ControllerPreset("Rail / Dolly Camera", "Camera Only", "Travel between assigned waypoints.", MotorKind.None, 0, CameraStyle.Rail, 12f, 8f, 15f, 0f, false, false),
            new ControllerPreset("Fixed Camera", "Camera Only", "Keep the current camera transform.", MotorKind.None, 0, CameraStyle.Fixed, 12f, 8f, 20f, 0f, false, false),
            new ControllerPreset("Look At Camera", "Camera Only", "Stay in place and track a target.", MotorKind.None, 0, CameraStyle.LookAt, 12f, 8f, 20f, 0f, false, false),
        };
    }
}
