using UnityEngine;

public class animation_event : MonoBehaviour
{
	public audio_con ac0;

	public audio_con ac1;

	public audio_con ac2;

	private void Start()
	{
	}

	public void play_sound_ac0(string audio_clip_name)
	{
		ac0.play_audio(audio_clip_name, stoppre: true);
	}

	public void play_sound_loop_ac0(string audio_clip_name)
	{
		ac0.play_audio_loop(audio_clip_name);
	}

	public void play_sound_ac1(string audio_clip_name)
	{
		ac1.play_audio(audio_clip_name, stoppre: true);
	}

	public void play_sound_loop_ac1(string audio_clip_name)
	{
		ac1.play_audio_loop(audio_clip_name);
	}

	public void play_sound_ac2(string audio_clip_name)
	{
		ac2.play_audio(audio_clip_name, stoppre: true);
	}

	public void play_sound_loop_ac2(string audio_clip_name)
	{
		ac2.play_audio_loop(audio_clip_name);
	}
}
