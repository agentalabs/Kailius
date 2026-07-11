using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Headless build entry points. Every method throws on failure so batchmode
// runs fail loudly instead of exiting 0 with a broken artifact.
public static class BuildTools
{
    const int MinSdk = 25;
    const int TargetSdk = 36;

    public static void ConfigureAndroid()
    {
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = (AndroidSdkVersions)MinSdk;
        PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)TargetSdk;
        PlayerSettings.Android.appCategory = "game";
        PlayerSettings.Android.predictiveBackSupport = true;
        PlayerSettings.Android.applicationEntry = AndroidApplicationEntry.Activity;
        PlayerSettings.Android.preferredInstallLocation = AndroidPreferredInstallLocation.Auto;
        PlayerSettings.Android.bundleVersionCode = 3;
        PlayerSettings.bundleVersion = "2.1.0";

        // Setters clamp silently; read back so the log carries the effective values.
        Debug.Log($"[BuildTools] minSdk={PlayerSettings.Android.minSdkVersion} targetSdk={PlayerSettings.Android.targetSdkVersion} " +
                  $"arch={PlayerSettings.Android.targetArchitectures} entry={PlayerSettings.Android.applicationEntry} " +
                  $"appCategory={PlayerSettings.Android.appCategory} predictiveBack={PlayerSettings.Android.predictiveBackSupport} " +
                  $"versionCode={PlayerSettings.Android.bundleVersionCode} version={PlayerSettings.bundleVersion}");

        if ((int)PlayerSettings.Android.targetSdkVersion != TargetSdk)
            throw new Exception($"targetSdkVersion clamped to {PlayerSettings.Android.targetSdkVersion}, wanted {TargetSdk}");

        AssetDatabase.SaveAssets();
    }

    // Signing comes from UNITY_KEYSTORE_* env vars. Without them the build is
    // debug-signed on purpose: the serialized keystore path in ProjectSettings
    // points at a machine that no longer exists, so it must never be trusted.
    static void ConfigureSigning()
    {
        string ksPath = Environment.GetEnvironmentVariable("UNITY_KEYSTORE_PATH");
        string ksPass = Environment.GetEnvironmentVariable("UNITY_KEYSTORE_PASS");
        string aliasName = Environment.GetEnvironmentVariable("UNITY_KEYALIAS_NAME");
        string aliasPass = Environment.GetEnvironmentVariable("UNITY_KEYALIAS_PASS");

        if (!string.IsNullOrEmpty(ksPath) && !string.IsNullOrEmpty(ksPass) &&
            !string.IsNullOrEmpty(aliasName) && !string.IsNullOrEmpty(aliasPass))
        {
            if (!File.Exists(ksPath))
                throw new Exception($"UNITY_KEYSTORE_PATH set but file not found: {ksPath}");
            PlayerSettings.Android.useCustomKeystore = true;
            PlayerSettings.Android.keystoreName = ksPath;
            PlayerSettings.Android.keystorePass = ksPass;
            PlayerSettings.Android.keyaliasName = aliasName;
            PlayerSettings.Android.keyaliasPass = aliasPass;
            Debug.Log("[BuildTools] Release signing configured from environment");
        }
        else
        {
            PlayerSettings.Android.useCustomKeystore = false;
            Debug.Log("[BuildTools] UNITY_KEYSTORE_* not set - building debug-signed");
        }
    }

    public static void BuildAab()
    {
        ConfigureAndroid();
        ConfigureSigning();
        EditorUserBuildSettings.buildAppBundle = true;

        string outDir = Environment.GetEnvironmentVariable("BUILD_OUTPUT_DIR");
        if (string.IsNullOrEmpty(outDir)) outDir = "Builds";
        Directory.CreateDirectory(outDir);
        string outPath = Path.Combine(outDir, "Kailius.aab");

        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        if (scenes.Length == 0) throw new Exception("No enabled scenes in build settings");

        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = outPath,
            target = BuildTarget.Android,
            options = BuildOptions.None,
        });
        if (report.summary.result != BuildResult.Succeeded)
            throw new Exception($"AAB build failed: {report.summary.result}, errors={report.summary.totalErrors}");
        Debug.Log($"[BuildTools] AAB written to {outPath} ({report.summary.totalSize} bytes)");
    }

    public static void BuildMacSanity()
    {
        string outDir = Environment.GetEnvironmentVariable("BUILD_OUTPUT_DIR");
        if (string.IsNullOrEmpty(outDir)) outDir = "Builds";
        Directory.CreateDirectory(outDir);
        string outPath = Path.Combine(outDir, "Kailius.app");

        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = outPath,
            target = BuildTarget.StandaloneOSX,
            options = BuildOptions.None,
        });
        if (report.summary.result != BuildResult.Succeeded)
            throw new Exception($"macOS build failed: {report.summary.result}, errors={report.summary.totalErrors}");
        Debug.Log($"[BuildTools] macOS app written to {outPath}");
    }
}
