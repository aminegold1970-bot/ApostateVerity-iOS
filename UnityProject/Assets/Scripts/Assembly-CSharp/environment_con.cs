using UnityEngine;

public class environment_con : MonoBehaviour
{
	public string scene_music_name;

	private void Start()
	{
		audio_manager.am.play_music(scene_music_name, playnow: false);
	}

	private void Update()
	{
	}
}
