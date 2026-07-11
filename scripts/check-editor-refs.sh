#!/bin/bash
# Fails when runtime code references UnityEditor outside an Editor/ folder
# without an #if UNITY_EDITOR guard. Editor-only APIs compile in the editor
# but break player builds, so CI must catch them before a build job does.
set -u

FAILED=0
while IFS= read -r f; do
  case "$f" in
    */Editor/*) continue ;;
  esac
  if grep -q "UnityEditor" "$f" && ! grep -q "#if UNITY_EDITOR" "$f"; then
    echo "Unguarded UnityEditor reference: $f"
    FAILED=1
  fi
done < <(find Assets -name '*.cs' -type f)

if [ "$FAILED" -ne 0 ]; then
  echo "FAIL: runtime code references UnityEditor without a UNITY_EDITOR guard"
  exit 1
fi
echo "OK: no unguarded UnityEditor references in runtime code"
