using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class loading : MonoBehaviour
{
	public static string scene_name;

	public Slider progressBar;

	public Text progressText;

	private void Start()
	{
		StartCoroutine(LoadSceneAsync());
	}

	private bool IsSceneAvailable(string sceneName)
	{
		int sceneCountInBuildSettings = SceneManager.sceneCountInBuildSettings;
		for (int i = 0; i < sceneCountInBuildSettings; i++)
		{
			if (Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(i)) == sceneName)
			{
				return true;
			}
		}
		return false;
	}

	private IEnumerator LoadSceneAsync()
	{
		if (!IsSceneAvailable(scene_name))
		{
			scene_name = "title";
		}
		AsyncOperation operation = SceneManager.LoadSceneAsync(scene_name);
		operation.allowSceneActivation = false;
		while (!operation.isDone)
		{
			float num = Mathf.Clamp01(operation.progress / 0.9f);
			progressBar.value = num;
			if (progressText != null)
			{
				progressText.text = (num * 100f).ToString("F0") + "%";
			}
			if (operation.progress >= 0.9f)
			{
				yield return new WaitForSeconds(0.5f);
				operation.allowSceneActivation = true;
			}
			yield return null;
		}
	}
}
