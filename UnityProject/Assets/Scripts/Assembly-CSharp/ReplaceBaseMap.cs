using System.IO;
using UnityEngine;

public class ReplaceBaseMap : MonoBehaviour
{
	public Renderer targetRenderer;

	private void Start()
	{
		if (Application.platform != RuntimePlatform.WebGLPlayer && Application.platform != RuntimePlatform.WindowsEditor)
		{
			string path = Path.Combine(Application.streamingAssetsPath, "all_h.png");
			Texture2D texture2D = LoadTexture(path);
			if (texture2D != null && targetRenderer != null)
			{
				targetRenderer.sharedMaterial.SetTexture("_BaseMap", texture2D);
				targetRenderer.sharedMaterial.SetTexture("_MainTex", texture2D);
			}
		}
	}

	private Texture2D LoadTexture(string path)
	{
		if (File.Exists(path))
		{
			byte[] data = File.ReadAllBytes(path);
			Texture2D texture2D = new Texture2D(2, 2);
			texture2D.LoadImage(data);
			return texture2D;
		}
		return null;
	}
}
