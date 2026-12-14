# Building the Quest APK — checklist

## One-time machine setup
- [ ] Install Unity 2022.3 LTS with **Android Build Support**, OpenJDK, Android SDK, NDK
- [ ] Install Meta Quest Developer Hub or enable Developer Mode on the headset
- [ ] `adb devices` shows your Quest

## Project
- [ ] Open repo in Unity Hub
- [ ] Packages resolve without errors
- [ ] **mooVERSE → Generate Login + Rec Center Demo**
- [ ] Scene exists at `Assets/Scenes/mooVERSE_LoginDemo.unity`

## XR
- [ ] XR Plug-in Management → Android → **OpenXR** checked
- [ ] OpenXR feature group: **Meta Quest Support**
- [ ] Interaction profile: **Oculus Touch Controller Profile**

## Player
- [ ] IL2CPP + ARM64
- [ ] Min API 29+
- [ ] Orientation: Landscape (or default for Quest)

## Build
- [ ] Build Settings → Android → scene included
- [ ] Build And Run **or** Build → `adb install -r *.apk`

## Common issues
| Symptom | Fix |
|--------|-----|
| Black screen on device | Confirm OpenXR + Meta Quest feature enabled; rebuild |
| Controllers do nothing | Add XRI Default Input Actions / ActionBasedController components; see XR Interaction Toolkit samples |
| TMP fonts missing | Window → TextMeshPro → Import TMP Essential Resources |
| Gradle / SDK errors | Unity Preferences → External Tools → set Android SDK/NDK paths |
| "Select device" empty | Unlock headset, allow USB debugging, `adb kill-server && adb devices` |

## Notes
Unity must be installed on **your** machine to produce the APK. This repository ships source only.
