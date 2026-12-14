# mooVERSE Native Android APK

This Android wrapper implements the demo login, splash, and Rec Center lobby flow without
requiring Unity or an external account service.

Build:

```bash
./build-apk.sh
```

Install:

```bash
adb install -r dist/mooverse.apk
```

The included debug keystore is for local sideloading/testing. Use a release keystore before distribution.
