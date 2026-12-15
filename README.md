# Camera & Character Controllers

<img width="683" height="949" alt="image" src="https://github.com/user-attachments/assets/93c4abb0-271b-49e6-ab28-b90c9239b48f" />


A modular Unity 6 UPM package with 61 ready-to-configure presets, five reusable controller families (3D character, 2D character, arcade vehicle, arcade flight, and camera), shared keyboard/mouse/gamepad/touch input, and a setup wizard that creates a playable sample scene for every preset.

## Installation

In Unity, open **Window > Package Manager** (in newer Unity versions, **Window > Package Management > Package Manager**), select **+ > Install package from git URL**, and paste:

```text
https://github.com/unitycoder/com.unitycoder.cameracontrollers.git
```

The repository now contains `package.json` at its root. When upgrading an existing repository, remove the old nested `Packages/com.unitycoder.cameracontrollers` directory and move the package files to the repository root. Alternatively, extract the package and select **Install package from disk**, then choose its `package.json`, or copy the package folder directly into your Unity project's `Packages` folder.

Requires Unity 6000.0 or later and the Input System package (declared as a dependency, minimum 1.11.2). Set **Edit > Project Settings > Player > Active Input Handling** to **Input System Package (New)** or **Both** and restart the editor if prompted. New input is preferred when both are enabled. Legacy-only mode supports basic keyboard/mouse via standard legacy axes, but does not support this package's touch/gamepad controls. No Cinemachine, Starter Assets, or navigation package required.

## Quick start

1. Open the scene in which you want to use a controller. Select your player or target GameObject in the Hierarchy (or leave it unselected to create a placeholder if necessary).
2. Open **Tools > UnityCoder > Camera & Character Controllers > Setup Wizard**.
3. Search or filter by category and select a preset. Read its description and controls.
4. Choose whether to use the selected object or assign a different target; assign or reuse the scene camera, or let the wizard create one.
5. Click **Set Up in Current Scene**. Inspect the added movement, camera and input components and press Play.
6. Alternatively, click **Create Playable Sample Level** to generate a separate, saved sample scene for the selected preset. The wizard asks to save modified scenes first and saves a uniquely named scene under `Assets/CameraControllersSamples`. No existing sample scene is overwritten. Press Play to test it.

The wizard adds or reconfigures its own components and registers Undo for the main setup operations. It does not remove existing scripts, cameras, colliders, or incompatible controllers. If you have an existing gameplay controller, disable or remove that controller yourself before testing. Only one motor and one active camera rig should control an object/view. Reusing the camera changes its settings and transform for most presets. Camera-only presets may use a static target, or no target for free camera modes.

## Presets

### 3D Character (17)

- **Classic FPS** - Walking, sprint, crouch, mouse look and jumping.
- **Minecraft-style FPS** - Block-world style walking and jumping.
- **Quake-style FPS** - Fast arena movement and air control; no strafe-jump simulation.
- **Tactical FPS** - Slower grounded FPS.
- **Third Person Adventure** - Camera-relative adventure movement.
- **Fortnite-style Third Person** - Shoulder camera and fast movement.
- **GTA-style Third Person** - Free orbit, running and jumping.
- **Souls-style Third Person** - Weighted movement; no combat or lock-on.
- **3D Platformer** - Responsive movement and jumping.
- **Mario-style 3D Platformer** - Quick acceleration and high jump.
- **3D Side Scroller** - World X movement and jumping.
- **Top Down 3D** - Overhead camera and direct movement.
- **Isometric RPG** - Isometric camera and direct movement.
- **Diablo-style RPG** - Click to move in a straight line, with keyboard override.
- **Twin Stick Shooter 3D** - Move independently of mouse or stick aim.
- **Resident Evil-style Tank** - Turn with A/D and move forward or backward with W/S.
- **Noclip-style Free Movement** - Gravity-free character movement with collision; Q/E altitude.

### 2D Character (8)

- **2D Platformer** - Physics-based jumping and horizontal movement.
- **Terraria-style 2D** - Side-view movement and jumping.
- **Metroidvania** - Platform movement with an extra air jump.
- **Sonic-style Fast Platformer** - Fast movement; no loops or momentum simulation.
- **2D Auto Runner** - Automatically runs right; jump to clear obstacles.
- **Zelda-style Top Down 2D** - Four-way or diagonal movement on the XY plane.
- **2D Twin Stick Shooter** - Independent aiming and movement; no weapons.
- **2D Swimming** - Gravity-free XY movement with gentle acceleration.

### Vehicles (7)

- **Arcade Car** - Accelerate, reverse, steer and brake.
- **Mario Kart-style Kart** - Responsive arcade kart steering.
- **Drift Car** - Reduced lateral grip and handbrake.
- **Arcade Motorbike** - Arcade steering and visual bike lean.
- **Tracked Tank** - Turn in place and drive.
- **Hovercraft** - Spring-based hover and sliding.
- **Arcade Boat** - Hover over a flat water collider; no fluid simulation.

### Flight (5)

- **Airplane** - Forward throttle, pitch, yaw and roll.
- **Helicopter** - Horizontal travel, altitude and yaw.
- **Spacecraft** - Six-direction flight and roll.
- **Drone** - Level flight with altitude and yaw.
- **Free Flight** - Free 3D movement and mouse steering.

### Mobile (6)

- **Mobile FPS** - Touch stick, drag look and jump.
- **Mobile Third Person** - Touch stick and orbit camera.
- **Mobile Top Down RPG** - Touch movement and isometric view.
- **Mobile Tap to Move RPG** - Tap ground to move; touch stick disabled.
- **Mobile 2D Platformer** - Touch movement and jump.
- **Mobile Arcade Racing** - Touch stick steering and throttle; jump zone brakes.

### Camera Only (18)

- **FPS Camera** - First-person target mount and mouse look.
- **Orbit Camera** - Orbit a target and zoom.
- **Over Shoulder Camera** - Offset orbit camera.
- **Vehicle Chase Camera** - Follows target heading.
- **Fixed Offset Follow** - Smooth fixed offset tracking.
- **Side Scrolling Camera** - Orthographic XY target tracking.
- **Top Down 2D Camera** - Orthographic XY follow.
- **Isometric Camera** - Fixed isometric angle with zoom.
- **Top Down 3D Camera** - Direct overhead view.
- **RTS / Strategy Camera** - WASD, edge scrolling, pan and rotate.
- **City Builder Camera** - Pan, rotate and zoom over a map.
- **2D Pan and Zoom Camera** - Move or drag over a 2D map.
- **Mobile Touch Pan Camera** - Drag or use touch movement over a 2D map.
- **Spectator / Free Fly Camera** - Fly with WASD, Q/E and mouse.
- **Cinematic Orbit Camera** - Automatically orbits a target.
- **Rail / Dolly Camera** - Travel between assigned waypoints.
- **Fixed Camera** - Keep the current camera transform.
- **Look At Camera** - Stay in place and track a target.

## Manual drag-and-drop setup

All scripts are in `Runtime`. Add the corresponding component using **Add Component > Camera Controllers**, or drag the script from the Project window onto the player or camera. Set its `style` in the Inspector.

| Component | Place on | Required setup |
|---|---|---|
| `CharacterMotor3D` | 3D player root | CharacterController is added automatically. Size it to fit the model. Assign `view` to the camera. Do not use a Rigidbody on the same root. |
| `CharacterMotor2D` | 2D player root | Dynamic Rigidbody2D and BoxCollider2D; assign a visual child. Keep the physics root unflipped. Add floor/wall Collider2D objects. |
| `VehicleMotor` | Vehicle root | Dynamic Rigidbody and one or more solid 3D colliders. Assign a visual child for bike lean. Use a solid ground/water proxy. Forward is local +Z. |
| `FlightMotor` | Aircraft root | Dynamic Rigidbody and solid colliders. Local +Z is forward. Gravity is disabled by the motor. |
| `CameraRig` | Camera | Select the camera style, set target, offset, distance, yaw/pitch, and projection. Rail mode needs waypoint transforms. |
| `ControllerInput` | Player or camera | Optional: assign the same instance to both motor and camera. If missing, each component adds or finds its own input reader at runtime. |

For FPS, put the camera on a separate root (not parented under a rotating character), assign the player as target, set the target offset to eye level, set pitch to 0 and enable cursor lock. Hide the head/body mesh from the local camera as necessary. For third person, assign the player, use Orbit or Shoulder, and assign the camera transform to the motor's `view`. For isometric or overhead movement, assign the camera to `view`; the motor projects the camera forward vector onto the movement plane. For top-down 2D, set camera orthographic and place objects in the XY plane. For a side-scroller, set the camera to SideScroll, assign the player and keep gameplay on XY.

Use a separate root camera, not a child of the player, to avoid feedback from parent rotation. Manually add ground and collision geometry when not using a sample. The camera obstacle mask should exclude unwanted layers. Character crouch clearance uses a capsule overlap; size the collider and configure the obstruction mask for your game.

## Controls

| Action | Keyboard / mouse | Gamepad |
|---|---|---|
| Move / steer | WASD or arrows | Left stick / D-pad |
| Look / aim | Mouse | Right stick |
| Jump | Space | South button |
| Sprint | Shift | Left stick click |
| Crouch | Ctrl or C | East button |
| Vehicle brake | Space | West button |
| Flight altitude / roll | Q / E | Triggers / shoulders |
| Camera zoom | Mouse wheel | Not bound by default |
| Strategy rotate | Right mouse drag | Right stick |
| Pan | Middle mouse drag or WASD | Left stick |
| Click to move | Left mouse click | Not bound by default |
| Release / recapture cursor | Escape / click | Start |

Mobile character/vehicle presets show a basic on-screen guide: drag on the left half to move or steer, drag on the right half to look, and press the upper-right zone to jump/brake. Tap-to-move uses the full screen for destination selection. Touch Pan uses a one-finger drag and two-finger pinch zoom. The overlay is not a custom uGUI/UIToolkit joystick; it is a lightweight optional IMGUI guide. Touch controls require the new Input System and are intended for real touch devices. Mobile gamepads are supported through the same Input System reader.

## Scripting and customization

The public fields are deliberately exposed for Inspector tuning. `CharacterMotor3D` and `CharacterMotor2D` expose `onJump` / `onLand` UnityEvents; the former also exposes `Velocity` and `Grounded`. VehicleMotor exposes `Speed`. Use `ControllerPresets.Create()` to enumerate the preset definitions.

External input allows your own input actions, UI, replay, AI or networking code to supply an input frame instead of using built-in device polling. Set the frame before the motor reads it (for example via script execution order). Jump and Click should be one-frame pulses; movement and held actions should be supplied continuously. Set Look in degrees per rendered frame.

```csharp
using UnityEngine;
using UnityCoder.CameraControllers;

public class CustomControllerInput : MonoBehaviour
{
    public ControllerInput input;

    void Update()
    {
        input.useExternalInput = true;
        input.ExternalFrame = new ControllerFrame
        {
            Move = new Vector2(0, 1),
            Look = Vector2.zero
        };
    }
}
```

## Sample levels

Every preset is selectable in the wizard and can generate a uniquely named sample scene. Samples use simple geometry and generated sprites, with obstacles, platform layouts, larger driving/flight areas, and rail waypoints as appropriate. These are mechanics test scenes, not full game levels. Camera-only tracking presets use static placeholder targets; move the target manually during Play to test follow behavior. The 2D samples use SpriteRenderer and Collider2D. 3D samples use built-in primitives, with a tiled gray checker grid on the ground and default materials on obstacles. The 2D ground and top-down background use the same tiled grid sprite. Each large checker cell is approximately one Unity unit across; 3D grid meshes and materials are saved in the sample folder. The source texture is bundled as `SampleResources/UV_Debug_Gray.png` and is supplied by the user. Existing scenes are not modified; regenerate a sample to see the new grid. Use a 3D-capable renderer for 3D samples. The sample instructions overlay lists controls in the Game view.

## Scope and limitations

- Game-inspired presets are original, generic approximations of movement and camera feel, not recreations of proprietary controllers. No game assets, combat, inventory, building, animation state machines, networking, or copyrighted code is included.
- Click-to-move is direct movement with collision, not NavMesh pathfinding. The camera obstacle cast is basic sphere-cast avoidance, not a complete camera solver.
- Vehicles are arcade Rigidbody motors, not WheelCollider suspension, tire, or drivetrain simulations. The boat uses a hover spring over a collider, not real buoyancy. The bike uses visual leaning and a stabilized body. Flight has arcade velocity control rather than aerodynamic simulation. Free movement still collides with objects.
- No dedicated XR controller, split-screen device pairing, rebinding UI, root motion, ladder/wall-running, swimming volume, or production-ready character animation is included. The shared input API is intended for extension.
- Source and metadata were statically checked when packaged. Actual Unity compilation, play-mode tests, mobile hardware tests, and tuning have not been performed in this environment.

## License

MIT. See `LICENSE.md`.

## Changes in 1.0.1

- Deferred scene creation, setup, dialogs and asset imports until after the editor GUI event. Balanced scroll scopes and stable layout state prevent layout mismatches.
- Added the supplied gray checker grid to 2D and 3D sample floors.
- Moved the UPM package to the Git repository root for installation without a path argument.
