# Strike Zone

Mobile multiplayer FPS targeting Unity 6.3, URP and Photon Fusion 2.1 Host Mode.

## Foundation (initial, untested)
- Import these Assets into a Unity 6.3 URP project with Unity UI installed.
- Install Photon Fusion 2.1 separately and configure your Photon App ID.
- Use Strike Zone > Make Boot Scene, Make Menu Scene or Make Gameplay Scene.
- Generated scenes include a canvas, safe area and legacy EventSystem. If using the new Input System exclusively, replace StandaloneInputModule with InputSystemUIInputModule.
- SafeArea expects a full-screen parent canvas. Keep decorative backgrounds outside it.

Networking, gameplay, actual menu controls, boot transitions, assembly definitions, tests and build configuration are not implemented yet. Host Mode is the intended architecture, not a working integration yet.
