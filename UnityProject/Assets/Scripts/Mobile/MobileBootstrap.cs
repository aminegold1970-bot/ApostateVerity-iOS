using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Installs the project-wide Input System actions and creates the touch HUD
/// once, before the first scene starts. The HUD survives scene changes and is
/// shown only while normal gameplay input is accepted.
/// </summary>
internal static class MobileBootstrap
{
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Install()
	{
		InputActionAsset actions = InputSystem.actions;
		if (actions == null)
		{
			actions = Resources.Load<InputActionAsset>("InputSystem_Actions");
			if (actions != null)
			{
				InputSystem.actions = actions;
			}
		}
		if (actions != null)
		{
			actions.Enable();
		}
		else
		{
			Debug.LogError("[ApostateVerity] Could not find Resources/InputSystem_Actions. Gameplay input will not work.");
		}

		if (!Application.isMobilePlatform)
		{
			return;
		}

		GameObject root = new GameObject("MobileControls");
		Object.DontDestroyOnLoad(root);
		root.AddComponent<MobileControls>();
	}
}
