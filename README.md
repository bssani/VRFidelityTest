# VRFidelityTest

Measures how closely a VR vehicle, aligned to the real vehicle with [VRCalibrationKit](https://github.com/bssani/VRCalibrationKit), matches the real vehicle and its CAD data. Results are numeric: per-point error (mm), alignment error (rigid transform, mm / °), repeatability and drift.

Unreal Engine 5.8, Meta Quest 3 over Meta Horizon Link (PCVR, Win64).

## Setup

1. Clone with the kit submodule:
   ```
   git clone --recurse-submodules https://github.com/bssani/VRFidelityTest.git
   ```
   (Already cloned: `git submodule update --init`.)
2. Install Meta XR **1.209.0** (UE 5.8) in `Plugins/MetaXR/` (the folder must contain `OculusXR.uplugin`). It is not in this repository (Oculus SDK License) and is ignored by Git. The Interaction SDK is not needed.
3. Generate project files and build `VRFidelityTestEditor` (Development / Win64). Open `VRFidelityTest.uproject`.
4. Meta Horizon Link app: see the kit's [Integration Guide §2](https://github.com/bssani/VRCalibrationKit/blob/main/Docs/Integration-Guide.md#2-requirements) (spatial data over Link, passthrough camera access).

## Layout

| Path | Contents |
|---|---|
| `External/VRCalibrationKit/` | Kit repository (submodule). Its `Plugins/` folder is loaded through `AdditionalPluginDirectories` in the `.uproject`. |
| `Plugins/MetaXR/` | Meta XR plugin (local install, not in Git) |
| `Source/VRFidelityTest/` | Project module. Depends on `VRCalibrationCore` and `VRCalibrationMarker` (Win64). |

To update the kit: `git -C External/VRCalibrationKit pull origin main`, then commit the new submodule commit here.

## Plan

1. **Controller tip calibration** — pivot calibration of the probe tip; its RMS is the measurement floor.
2. **Check-point capture** — load CAD check points (CSV, vehicle local coordinates), touch each on the real vehicle, log the measured position per session.
3. **Analysis** — per-point error, median / RMS / P95 / max, best-fit rigid transform (alignment error) and residual (vehicle vs CAD), repeatability over repeated calibrations, drift over time and after Link reconnect.
