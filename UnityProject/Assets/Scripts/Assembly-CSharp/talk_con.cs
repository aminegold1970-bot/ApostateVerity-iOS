using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class talk_con : MonoBehaviour
{
	public Text text_name;

	public Text text_talk;

	public GameObject done_mark;

	public talk_data_con talk_data_con;

	public int talk_step_id;

	public bool talk_line_end;

	public int talk_letter_id;

	private void Start()
	{
	}

	public void start_new_talk()
	{
		talk_step_id = 0;
		talk_line_end = true;
		talk_begin(talk_step_id);
	}

	public void talk_submit()
	{
		if (!talk_line_end)
		{
			talk_letter_id = 9999;
			audio_manager.am.play_audio_ui("talkquick");
			return;
		}
		talk_step_id++;
		if (talk_data_con.talk_data_all.Length > talk_step_id)
		{
			talk_begin(talk_step_id);
		}
		else
		{
			game_manager.gm.in_talk = false;
			in_game_ui.igu.hide_talk_bar();
		}
		audio_manager.am.play_audio_ui("talkend");
	}

	public void talk_begin(int lid)
	{
		done_mark.SetActive(value: false);
		if ((bool)talk_data_con && talk_data_con.talk_data_all.Length > lid)
		{
			game_manager.gm.in_talk = true;
			string value = get_localization_data(talk_data_con.talk_data_all[lid].talk_id);
			text_name.text = get_localization_data(talk_data_con.talk_data_all[lid].name_id);
			if (talk_line_end)
			{
				StartCoroutine("delay_show_text", value);
			}
			else
			{
				talk_letter_id = 9999;
			}
		}
	}

	public void talk_end()
	{
		talk_line_end = true;
	}

	private IEnumerator delay_show_text(string t)
	{
		string talk_text = "";
		talk_line_end = false;
		talk_letter_id = 0;
		for (talk_letter_id = 0; talk_letter_id < t.Length; talk_letter_id++)
		{
			talk_text += t[talk_letter_id];
			text_talk.text = talk_text;
			audio_manager.am.play_audio_ui("talk");
			yield return new WaitForSeconds(0.03f);
		}
		text_talk.text = t;
		yield return new WaitForSeconds(0.25f);
		talk_line_end = true;
		done_mark.SetActive(value: true);
		talk_end();
	}

	public string get_localization_data(string id)
	{
		return LocalizationManager.Instance.GetTextFromCodeAndColumnName(id);
	}
}
