using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;

public static class BuildScript
{
    // List of scenes that will be included in the final game build
    private static readonly string[] Scenes = {
        "Assets/FPS/Scenes/IntroMenu.unity",
        "Assets/FPS/Scenes/MainScene.unity"
    };

    /// <summary>
    /// Builds the project for WebGL target.
    /// Disables compression to ensure immediate out-of-the-box compatibility with basic local web servers.
    /// </summary>
    public static void PerformBuildWebGL()
    {
        Console.WriteLine("🚀 Starting WebGL Build...");

        // Disable gzip/brotli compression so the build runs smoothly on basic servers without CORS/header issues
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;

        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = Scenes,
            locationPathName = "Builds/WebGL",
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        });

        EvaluateReport(report, "WebGL");
    }

    /// <summary>
    /// Builds the project for Android target.
    /// Generates a ready-to-install .apk file.
    /// </summary>
    public static void PerformBuildAndroid()
    {
        Console.WriteLine("🚀 Starting Android Build...");

        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = Scenes,
            locationPathName = "Builds/Android/game.apk",
            target = BuildTarget.Android,
            options = BuildOptions.None
        });

        EvaluateReport(report, "Android");
    }

    /// <summary>
    /// Builds the project for iOS target.
    /// Generates an Xcode project directory for subsequent compilation via xcodebuild.
    /// </summary>
    public static void PerformBuildiOS()
    {
        Console.WriteLine("🚀 Starting iOS Xcode Project Generation...");

        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = Scenes,
            locationPathName = "Builds/iOS_Xcode",
            target = BuildTarget.iOS,
            options = BuildOptions.None
        });

        EvaluateReport(report, "iOS");
    }

    /// <summary>
    /// Evaluates the build report and explicitly forces an exit code 1 if the build fails.
    /// This ensures TeamCity/CI servers correctly flag failed compilation steps.
    /// </summary>
    private static void EvaluateReport(BuildReport report, string platformName)
    {
        BuildResult result = report.summary.result;

        if (result == BuildResult.Succeeded)
        {
            Console.WriteLine($"\n✅ {platformName} Build Completed Successfully!");
            Console.WriteLine($"Duration: {report.summary.totalTime.TotalSeconds:F2} seconds");
            Console.WriteLine($"Size: {report.summary.totalSize / (1024 * 1024):F2} MB\n");
        }
        else if (result == BuildResult.Failed)
        {
            Console.WriteLine($"\n❌ {platformName} Build Failed!");
            Console.WriteLine($"Errors: {report.summary.totalErrors}\n");
            
            // Force terminate Unity process with exit code 1 to explicitly signal failure to TeamCity
            EditorApplication.Exit(1);
        }
    }
}