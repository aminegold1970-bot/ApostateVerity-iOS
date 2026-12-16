using System.Collections.Generic;
using UnityEngine;

public class audio_con : MonoBehaviour
{
	public AudioSource saudio;

	public List<AudioClipEntry> clips;

	private Dictionary<string, AudioClip> clipDict;

	private void Awake()
	{
		clipDict = new Dictionary<string, AudioClip>();
		foreach (AudioClipEntry clip in clips)
		{
			if (!clipDict.ContainsKey(clip.key))
			{
				clipDict.Add(clip.key, clip.clip);
			}
		}
	}

	public void play_audio(string name, bool stoppre)
	{
		if (clipDict.TryGetValue(name, out var value))
		{
			if (stoppre)
			{
				saudio.clip = value;
				saudio.Play();
				saudio.loop = false;
			}
			else
			{
				saudio.PlayOneShot(value);
			}
		}
	}

	public void play_audio_loop(string name)
	{
		if (clipDict.TryGetValue(name, out var value) && (saudio.clip != value || !saudio.isPlaying))
		{
			saudio.clip = value;
			saudio.Play();
			saudio.loop = true;
		}
	}

	public AudioClip get_audio_clip(string name)
	{
		if (clipDict.TryGetValue(name, out var value))
		{
			return value;
		}
		return null;
	}
}
