# camera-shake-unity

Curve-driven camera shake for Unity. Trauma goes in, a smooth offset comes out, and the
camera posture is restored to exactly where it was when the shake ends.

Most shake scripts randomise on every frame, so two impacts at the same strength look
different, a paused frame still jitters, and tuning means guessing at constants. This one
samples a deterministic value-noise field: the same seed, trauma and time always produce
the same motion, so screen recordings and automated tests are repeatable, and designers
tune the response with animation curves instead of code.

Built for feel-first prototyping; small enough to read in one sitting.

## Install

Requires Unity 2021.3 or newer (tested with the built-in and URP pipelines). No package
dependencies.

Copy `Runtime/` into `Assets/Shake/`, or add the repository as a local package by placing
it under `Packages/` with a `package.json`.

## Usage

1. Add `CameraShake` to the camera and assign a `ShakeProfile` asset
   (`Assets > Create > Camera Shake > Profile`).
2. Shape the profile curves: x axis is trauma in 0..1, y axis is the amplitude multiplier.
   Set `maxTranslation`, `maxRollDegrees`, `frequency` and `decayPerSecond`.
3. Call `AddTrauma(amount)` from gameplay code, typically scaled by impact energy:

```csharp
using Shake;
using UnityEngine;

public sealed class BulletImpact : MonoBehaviour
{
    [SerializeField] CameraShake shake;
    [SerializeField] float weight = 0.35f;

    void OnCollisionEnter(Collision hit)
    {
        shake.AddTrauma(weight * hit.relativeVelocity.magnitude * 0.05f);
    }
}
```

Trauma is clamped to 1 and decays every frame at `decayPerSecond`. Offsets are applied in
local space after `Update`, and the original local pose is put back once trauma reaches 0.
`Clear()` stops the shake immediately.

### Controls (demo scene)

| Input | Action |
| --- | --- |
| `Space` | Add 0.4 trauma |
| `Enter` | Trigger the max-trauma profile |
| `R` | Reset pose and trauma |

## Layout

```
Runtime/CameraShake.cs    MonoBehaviour: trauma bookkeeping, pose capture and restore
Runtime/ShakeProfile.cs   ScriptableObject: per-channel curves, limits, decay, frequency
Runtime/ShakeNoise.cs     Seeded value noise, deterministic per (seed, time)
```

## Notes and limits

- Runs on unscaled time by default so hit-stop does not freeze feedback; disable
  `useUnscaledTime` to follow `Time.timeScale` instead.
- One `CameraShake` per camera. Nested shake rigs are out of scope.
- Roll is applied around the local forward axis; translation channels are local X/Y.

## Screenshots

`docs/preview.gif` placeholder: side-by-side of a linear-random shake and a curved profile.
