using UnityEngine;
using UnityEngine.Audio;

public class audio_manager : MonoBehaviour
{
	public static audio_manager am;

	public audio_con ui_audio_con;

	public AudioSource audio_music;

	public audio_con audio_con;

	public AudioClip cached_music;

	public bool is_fading_out;

	public bool is_fading_in;

	public AudioMixer mixer;

	private void Awake()
	{
		if (!am)
		{
			am = this;
		}
		else
		{
			Object.DestroyImmediate(base.gameObject);
		}
	}

	private void Start()
	{
		audio_music.volume = 0f;
	}

	public void play_audio_ui(string sn)
	{
		ui_audio_con.play_audio(sn, stoppre: false);
	}

	public void play_music_byclip(AudioClip mc, bool playnow)
	{
		if (!(cached_music == mc))
		{
			is_fading_out = true;
			cached_music = mc;
		}
	}

	public void play_music(string mn, bool playnow)
	{
		is_fading_out = true;
		cached_music = audio_con.get_audio_clip(mn);
	}

	public void change_music()
	{
		Invoke("start_music", 0.1f);
	}

	public void start_music()
	{
		if ((bool)cached_music)
		{
			is_fading_in = true;
			if (audio_music.clip != cached_music)
			{
				audio_music.clip = cached_music;
				audio_music.Play();
			}
		}
	}

	private void Update()
	{
		if (is_fading_out)
		{
			audio_music.volume -= Time.deltaTime * 0.5f;
			if (audio_music.volume < 0.001f)
			{
				is_fading_out = false;
				change_music();
			}
		}
		else if (is_fading_in)
		{
			audio_music.volume += Time.deltaTime * 0.5f;
			if (audio_music.volume >= 0.5f)
			{
				is_fading_in = false;
			}
		}
	}

	public void SetVolume(string exposedParam, float volume)
	{
		float value = Mathf.Log10(Mathf.Clamp(volume, 0.0001f, 1f)) * 20f;
		mixer.SetFloat(exposedParam, value);
	}
}
