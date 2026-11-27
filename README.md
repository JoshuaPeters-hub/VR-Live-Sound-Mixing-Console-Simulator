# VR Live-Sound Mixing Console Simulator

A virtual reality training app that recreates an Avid VENUE SC48 live-sound mixing console, so sound crew members can practise mixing without a real desk. You reach out with Oculus controllers, grab the faders, press the mute and solo buttons, and hear an 8-channel live recording change in real time.

Built in 2021 in Unity and C#. A live-event technical crew's sound team used it to train on the SC48 layout.

![Moving faders on the virtual SC48 console](Media/demo.gif)

## What it does

- **8 working channels.** Each fader controls one recorded instrument channel (labelled LD, DK, DB, PNO, GS, STR, HRP and FH on the console), and all eight play together so you mix a full band.
- **Grab-and-slide faders.** Faders are physical VR sliders: grab one with the controller and slide it, and that channel's level changes as you move.
- **dB readout.** Each channel shows its current level in dB above the fader.
- **Mute and solo buttons**, pressed by hand:
  - **Mute** silences a channel and restores it at its fader level when pressed again.
  - **Solo** mutes every other channel. Pressing solo on another channel moves the solo there. Pressing it again on the soloed channel brings every channel back at its own fader level.
- **Live level meters** for each channel that move with the audio and turn green, yellow or red as the signal gets louder.

## How it works

The scripts are in [`Scripts/`](Scripts):

| Script | What it does |
|---|---|
| [`MasterControl.cs`](Scripts/MasterControl.cs) | The console's brain. Wires each fader to its mixer channel and audio source on start-up, runs the mute and solo logic across all 8 channels, and starts every channel's audio together a few seconds after the scene loads. |
| [`FaderInfo.cs`](Scripts/FaderInfo.cs) | One per fader. Converts the slider's position into a mixer level and writes it to that channel's exposed parameter on a Unity `AudioMixer`, then updates the dB text. |
| [`Visualize.cs`](Scripts/Visualize.cs) | The level meters. Each frame it reads the left and right output samples of a channel's `AudioSource`, works out the RMS level, scales the meter bars, and colours them by level. |

**Fader to dB.** A fader's travel (slider value 17 to 133) is mapped linearly onto −50 dB to +30 dB, using a small `Remap` helper in `MasterControl.cs`, and written to the mixer (Unity's mixer tops out at +20 dB, so the last part of the travel sits at the maximum). Muting sets the channel to −80 dB, which is silent; unmuting puts it back at the level the fader is sitting at.

**Solo state.** `MasterControl` keeps track of whether a solo is active and which channel holds it (−1 when none), so mute, solo and switching solo between channels all leave the other channels at the right levels.

## Built with

- Unity and C#
- Unity Audio Mixer (one exposed volume parameter per channel)
- [VR Interaction Framework](https://assetstore.unity.com/packages/templates/systems/vr-interaction-framework-161066) for grabbing and sliders (the `BNG` namespace)
- Oculus headset and Touch controllers

## 3D model

The SC48 console model is in [`Model/`](Model), shared with the 3D modeler's permission:

| File | What it is |
|---|---|
| `avid sc48.fbx` | The model for Unity, Blender and most 3D tools |
| `avid sc48.obj` and `avid sc48.mtl` | The same model in OBJ format with its 17 materials. GitHub shows a 3D preview of the OBJ; it appears in plain colours because the panel texture is applied separately. |
| `Avid Sc48.png` | The console's panel texture |

The model was built in Blender. In Unity, import the FBX and apply the PNG to its material to get the look in the demo above.

## About this repo

This repo holds the C# scripts I wrote for the console, the 3D console model and a demo clip. The full Unity project isn't included: it's very large, contains paid Asset Store packages (VR Interaction Framework) and uses the sound engineer's recordings, which aren't mine to share. To use the scripts, add them to a Unity project that has VR Interaction Framework and an `AudioMixer` with eight exposed volume parameters named `Fader1` to `Fader8`.

## Credits

- **Uzoma Peters:** VR development, all scripts (console logic, faders, mute and solo, level meters)
- **Sound engineer:** recorded and supplied the 8 channel audio files
- **3D modeler:** built the SC48 console model in Blender (in `Model/`, shared with their permission)

## Author

Uzoma Peters, [github.com/JoshuaPeters-hub](https://github.com/JoshuaPeters-hub) · [LinkedIn](https://www.linkedin.com/in/uzomapeters)
