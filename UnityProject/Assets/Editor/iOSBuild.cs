using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Batch-mode iOS player build used by the GitHub Actions macOS workflow.
/// Pass the output directory with -buildPath (or -customBuildPath); the
/// exported Xcode project is written there and archived by the workflow.
/// </summary>
public static class iOSBuild
{
	private const string DefaultBundleId = "com.kitdagames.apostateverity";
	private const string DefaultVersion = "0.1.10";
	private const string DefaultBuildNumber = "1";
	private const string DefaultTargetOs = "13.0";
	private const string DefaultProductName = "Apostate Verity";

	public static void Build()
	{
		try
		{
			string buildPath = GetArgument("-customBuildPath");
			if (string.IsNullOrEmpty(buildPath))
			{
				buildPath = GetArgument("-buildPath");
			}
			if (string.IsNullOrEmpty(buildPath))
			{
				buildPath = Path.Combine("Builds", "iOS");
			}
			buildPath = Path.GetFullPath(buildPath);
			Directory.CreateDirectory(buildPath);

			string bundleId = Resolve("-bundleId", "IOS_BUNDLE_ID", DefaultBundleId);
			string version = Resolve("-bundleVersion", "IOS_BUNDLE_VERSION", DefaultVersion);
			string buildNumber = Resolve("-buildNumber", "IOS_BUILD_NUMBER", DefaultBuildNumber);
			string targetOs = Resolve("-targetOs", "IOS_TARGET_OS", DefaultTargetOs);
			string productName = Resolve("-productName", "IOS_PRODUCT_NAME", DefaultProductName);

			Debug.Log("[iOSBuild] Output: " + buildPath);
			Debug.Log("[iOSBuild] Bundle: " + bundleId + " " + version + " (" + buildNumber + ")");
			Debug.Log("[iOSBuild] Target OS: " + targetOs);

			if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.iOS, BuildTarget.iOS))
			{
				Debug.LogError("[iOSBuild] Could not switch the active build target to iOS. Is iOS Build Support installed?");
				Exit(1);
				return;
			}

			ConfigurePlayer(bundleId, version, buildNumber, targetOs, productName);

			string[] scenes = EditorBuildSettings.scenes
				.Where(scene => scene.enabled)
				.Select(scene => scene.path)
				.ToArray();
			if (scenes.Length == 0)
			{
				Debug.LogError("[iOSBuild] No enabled scenes in EditorBuildSettings.");
				Exit(1);
				return;
			}
			Debug.Log("[iOSBuild] Scenes: " + scenes.Length);

			BuildPlayerOptions options = new BuildPlayerOptions
			{
				scenes = scenes,
				locationPathName = buildPath,
				target = BuildTarget.iOS,
				targetGroup = BuildTargetGroup.iOS,
				options = BuildOptions.None
			};

			BuildReport report = BuildPipeline.BuildPlayer(options);
			BuildSummary summary = report.summary;
			Debug.Log(string.Format(
				"[iOSBuild] Result: {0}, errors: {1}, size: {2:N1} MB, time: {3}",
				summary.result,
				summary.totalErrors,
				summary.totalSize / (1024f * 1024f),
				summary.totalTime));

			if (summary.result != BuildResult.Succeeded)
			{
				Debug.LogError("[iOSBuild] Unity player build failed.");
				Exit(1);
				return;
			}

			string projectFile = Directory.GetDirectories(buildPath, "Unity-iPhone.xcodeproj", SearchOption.AllDirectories).FirstOrDefault();
			if (projectFile == null)
			{
				Debug.LogError("[iOSBuild] Build succeeded but Unity-iPhone.xcodeproj was not found under " + buildPath);
				Exit(1);
				return;
			}

			Debug.Log("[iOSBuild] Exported Xcode project: " + projectFile);
			Exit(0);
		}
		catch (Exception exception)
		{
			Debug.LogError("[iOSBuild] Unhandled exception: " + exception);
			Exit(1);
		}
	}

	private static void ConfigurePlayer(string bundleId, string version, string buildNumber, string targetOs, string productName)
	{
		PlayerSettings.companyName = "KitDaGames";
		PlayerSettings.productName = productName;
		PlayerSettings.bundleVersion = version;
		PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.iOS, bundleId);
		PlayerSettings.iOS.buildNumber = buildNumber;
		PlayerSettings.iOS.targetOSVersionString = targetOs;
		PlayerSettings.iOS.sdkVersion = iOSSdkVersion.DeviceSDK;
		PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneAndiPad;
		PlayerSettings.iOS.requiresFullScreen = true;
		PlayerSettings.statusBarHidden = true;

		PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
		PlayerSettings.allowedAutorotateToPortrait = false;
		PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
		PlayerSettings.allowedAutorotateToLandscapeLeft = true;
		PlayerSettings.allowedAutorotateToLandscapeRight = true;

		PlayerSettings.SetScriptingBackend(BuildTargetGroup.iOS, ScriptingImplementation.IL2CPP);
		PlayerSettings.SetArchitecture(BuildTargetGroup.iOS, 1);
		PlayerSettings.SetIl2CppCompilerConfiguration(BuildTargetGroup.iOS, Il2CppCompilerConfiguration.Release);
		PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.iOS, ManagedStrippingLevel.Low);
		PlayerSettings.stripEngineCode = false;

		PlayerSettings.colorSpace = ColorSpace.Linear;
		PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.iOS, false);
		PlayerSettings.SetGraphicsAPIs(BuildTarget.iOS, new[] { GraphicsDeviceType.Metal });
		PlayerSettings.graphicsJobs = false;

		PlayerSettings.iOS.appleEnableAutomaticSigning = false;
		PlayerSettings.iOS.appleDeveloperTeamID = string.Empty;

		AssetDatabase.SaveAssets();
	}

	private static string GetArgument(string name)
	{
		string[] arguments = Environment.GetCommandLineArgs();
		for (int i = 0; i < arguments.Length - 1; i++)
		{
			if (string.Equals(arguments[i], name, StringComparison.OrdinalIgnoreCase))
			{
				return arguments[i + 1];
			}
		}
		return null;
	}

	private static string Resolve(string argumentName, string environmentName, string fallback)
	{
		string value = GetArgument(argumentName);
		if (string.IsNullOrWhiteSpace(value))
		{
			value = Environment.GetEnvironmentVariable(environmentName);
		}
		return string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();
	}

	private static void Exit(int code)
	{
		if (Application.isBatchMode)
		{
			EditorApplication.Exit(code);
		}
	}
}
