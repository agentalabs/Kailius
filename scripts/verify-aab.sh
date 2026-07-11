#!/bin/bash
# Verifies a Kailius AAB against the store-compliance checklist.
# Usage: verify-aab.sh <path-to-aab> <unity-editor-root>
# Exits non-zero on the first failed assertion.
set -uo pipefail

AAB="${1:?usage: verify-aab.sh <aab> <editor-root>}"
EDITOR="${2:?usage: verify-aab.sh <aab> <editor-root>}"
AP="$EDITOR/PlaybackEngines/AndroidPlayer"
JAVA="$AP/OpenJDK/bin/java"
BUNDLETOOL=$(ls "$AP"/Tools/bundletool-all-*.jar | head -1)
READELF=$(find "$AP/NDK/toolchains" -name llvm-readelf | head -1)
WORK=$(mktemp -d)
trap 'rm -rf "$WORK"' EXIT

PASS=0; FAIL=0
ok()   { echo "  PASS: $1"; PASS=$((PASS+1)); }
bad()  { echo "  FAIL: $1"; FAIL=$((FAIL+1)); }

echo "== Manifest =="
"$JAVA" -jar "$BUNDLETOOL" dump manifest --bundle "$AAB" > "$WORK/manifest.xml"
grep -q 'android:targetSdkVersion="36"' "$WORK/manifest.xml" && ok "targetSdk 36" || bad "targetSdk != 36"
grep -q 'android:minSdkVersion="25"' "$WORK/manifest.xml" && ok "minSdk 25" || bad "minSdk != 25"
grep -q 'android:versionCode="3"' "$WORK/manifest.xml" && ok "versionCode 3" || bad "versionCode != 3"
grep -q 'package="com.waniapps.Kailius.game.android"' "$WORK/manifest.xml" && ok "package id" || bad "package id changed"
# bundletool dumps enum attributes as raw ints: appCategory 0 = game,
# screenOrientation 0 = landscape (ActivityInfo constants).
grep -qE 'android:appCategory="(game|0)"' "$WORK/manifest.xml" && ok "appCategory=game" || bad "appCategory missing"
grep -q 'android:enableOnBackInvokedCallback="true"' "$WORK/manifest.xml" && ok "predictive back on" || bad "enableOnBackInvokedCallback missing"
grep -q 'com.unity3d.player.UnityPlayerActivity' "$WORK/manifest.xml" && ok "classic UnityPlayerActivity entry" || bad "expected activity entry missing"
grep -qE 'android:screenOrientation="(landscape[A-Za-z]*|0)"' "$WORK/manifest.xml" && ok "landscape orientation" || bad "orientation not landscape"

echo "== Manifest negatives =="
grep -q 'AD_ID' "$WORK/manifest.xml" && bad "AD_ID permission present" || ok "no AD_ID"
grep -q 'ADSERVICES' "$WORK/manifest.xml" && bad "ADSERVICES present" || ok "no ADSERVICES"
grep -q 'android:debuggable="true"' "$WORK/manifest.xml" && bad "debuggable build" || ok "not debuggable"
PERMS=$(grep -c 'uses-permission' "$WORK/manifest.xml" || true)
[ "$PERMS" -eq 0 ] && ok "zero uses-permission" || bad "$PERMS uses-permission entries (expected 0 for release)"

echo "== ABIs =="
# Capture the listing once: grep -q on a live unzip pipe SIGPIPEs unzip and
# pipefail turns the early exit into a spurious failure.
LISTING=$(unzip -l "$AAB")
echo "$LISTING" | grep -q 'base/lib/arm64-v8a/libil2cpp.so' && ok "arm64-v8a" || bad "arm64-v8a missing"
echo "$LISTING" | grep -q 'base/lib/armeabi-v7a/libil2cpp.so' && ok "armeabi-v7a" || bad "armeabi-v7a missing"

echo "== 16 KB alignment (arm64) =="
unzip -q -o "$AAB" 'base/lib/arm64-v8a/*.so' -d "$WORK"
SO_COUNT=$(ls "$WORK"/base/lib/arm64-v8a/*.so 2>/dev/null | wc -l)
if [ "$SO_COUNT" -eq 0 ]; then
  bad "no arm64 .so files extracted - alignment unverifiable"
else
  ALIGN_BAD=0
  for so in "$WORK"/base/lib/arm64-v8a/*.so; do
    MAXALIGN=$("$READELF" -l "$so" | awk '/LOAD/{print $NF}' | sort -u)
    [ -z "$MAXALIGN" ] && { ALIGN_BAD=1; echo "    $so: readelf produced no LOAD rows"; }
    for a in $MAXALIGN; do
      if [ $(( a )) -lt $(( 0x4000 )) ]; then ALIGN_BAD=1; echo "    $so LOAD align $a"; fi
    done
  done
  [ "$ALIGN_BAD" -eq 0 ] && ok "all $SO_COUNT arm64 .so LOAD segments >= 0x4000" || bad "LOAD segment under 16KB alignment"
fi

echo "== Dead-SDK residue in dex =="
unzip -q -o "$AAB" 'base/dex/*' -d "$WORK" 2>/dev/null
if ls "$WORK"/base/dex/*.dex >/dev/null 2>&1; then
  HITS=$(strings "$WORK"/base/dex/*.dex | grep -icE 'unityads|ironsource|applovin|gameanalytics|crashlytics|googlemobileads' || true)
  [ "$HITS" -eq 0 ] && ok "no dead-SDK classes in dex" || bad "$HITS dead-SDK strings in dex"
else
  bad "no dex files found"
fi

echo
echo "RESULT: $PASS passed, $FAIL failed"
[ "$FAIL" -eq 0 ]
