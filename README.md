# Ganjifa

An XR (VR/AR) Unity app built around Ganjifa, the traditional circular playing cards of India. Here the cards depict the Dashavatara, the ten avatars of Vishnu. The user picks an avatar card and a time period (Day or Night), and the app shows the matching *upay* (a remedy or guidance text) for that combination.

## Features

- Ten avatar cards: Matsya, Kurma, Varaha, Narasimha, Vamana, Parashurama, Rama, Krishna, Buddha, Kalki.
- Day and Night modes, each with its own set of upay texts per card.
- Card art and separate day and night card backs in `Assets/GanjifaCards`.
- XR interaction through the XR Interaction Toolkit, with hand tracking support.
- Android XR and OpenXR targets.

## Requirements

- Unity **6000.3.9f1** (Unity 6.3)
- Android Build Support module (min SDK 32)
- An OpenXR-capable headset, or the XR Device Simulator from the XR Interaction Toolkit samples for testing in the editor

## Getting started

1. Clone the repository.
2. Open the folder in Unity Hub with the editor version above. The first import takes a while.
3. Open a scene from `Assets/Scenes` (for example `BasicScene`).
4. Press Play, or use File > Build Profiles to build for Android.

## Project structure

```
Assets/
  GanjifaCards/   Card face and back images
  Scripts/        Game logic
  Scenes/         BasicScene and others
  Prefab/         Prefabs
  Material/       Materials
  XR/, XRI/       XR plugin and interaction settings
  Samples/        XR Interaction Toolkit starter assets
  VRTemplateAssets/
Packages/         Package manifest
ProjectSettings/  Unity project settings
```

### Scripts

| Script | Purpose |
| --- | --- |
| `GameManager.cs` | Singleton that holds the selected `Card` and `TimePeriod`, plus the per-card `CardUpay` data (day and night upay lists). Provides `SelectCard` and `GetUpay`. |
| `CardSelector.cs` | UI hook. Sets the selected card or time period from a button index and updates the label text. |
| `Upay.cs` | On start, shows the upay for the current selection in a TextMeshPro field. |

## Key packages

- Universal Render Pipeline 17.3.0
- XR Interaction Toolkit 3.3.1
- XR Hands 1.7.3
- OpenXR 1.16.1 and Android XR OpenXR 1.1.0
- AR Foundation 6.3.2
- Input System 1.18.0
- TextMeshPro

## License

No license has been specified yet.
