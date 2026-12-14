#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "$0")" && pwd)"
OUT="$ROOT/dist"
WORK="$ROOT/build"
rm -rf "$OUT" "$WORK"
mkdir -p "$OUT" "$WORK"

AAPT2="$(command -v aapt2)"
AAPT="$(command -v aapt)"
APKSIGNER="$(command -v apksigner)"
ZIPALIGN="$(command -v zipalign)"
ANDROID_JAR="/usr/lib/android-sdk/platforms/android-23/android.jar"

"$AAPT2" compile --dir "$ROOT/res" -o "$WORK/compiled.zip"
"$AAPT2" link -o "$OUT/mooverse-unsigned.apk" \
  --manifest "$ROOT/AndroidManifest.xml" \
  -I "$ANDROID_JAR" \
  --min-sdk-version 23 \
  --target-sdk-version 29 \
  "$WORK/compiled.zip"

smali assemble "$ROOT/src/com/mooverse/app" -o "$WORK/classes.dex"
cp "$OUT/mooverse-unsigned.apk" "$OUT/mooverse.apk"
cd "$WORK"
mkdir -p dex
cp classes.dex dex/classes.dex
cd dex
zip -q "$OUT/mooverse.apk" classes.dex
cd "$ROOT"

keytool -genkeypair -v -keystore "$OUT/mooverse-debug.keystore" \
  -storepass android -keypass android -alias mooverse \
  -keyalg RSA -keysize 2048 -validity 10000 \
  -dname "CN=mooVERSE,O=mooVERSE,C=US" >/dev/null 2>&1

"$ZIPALIGN" -f 4 "$OUT/mooverse.apk" "$OUT/mooverse-aligned.apk"
"$APKSIGNER" sign --ks "$OUT/mooverse-debug.keystore" \
  --ks-key-alias mooverse --ks-pass pass:android --key-pass pass:android \
  --out "$OUT/mooverse.apk" "$OUT/mooverse-aligned.apk"
rm -f "$OUT/mooverse-aligned.apk"

echo "$OUT/mooverse.apk"
