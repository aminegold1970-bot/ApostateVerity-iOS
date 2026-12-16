using UnityEngine;
using UnityEngine.SceneManagement;

public class interact_con : MonoBehaviour
{
	public enum interact_type
	{
		switcher = 0,
		save = 1,
		talk = 2,
		port = 3,
		exit = 4,
		mail = 5,
		callboss = 6,
		item = 7,
		chest = 8,
		tutorial_show = 9,
		tutorial_hide = 10
	}

	public enum item_type
	{
		potion = 0,
		heal = 1,
		hp_frag = 2,
		bottle_frag = 3,
		damage_frag = 4,
		arrow = 5,
		coin = 6
	}

	public interact_type interact_type_set;

	public item_type item_type_set;

	public string scene_name = "title";

	public int next_scene_born_port_id;

	public int tutorial_id;

	public string info;

	public string save_id;

	public bool is_used;

	public GameObject chest_closed;

	public GameObject chest_opened;

	public ParticleSystem open_ps;

	public Collider icollider;

	private void Start()
	{
		save_id = SceneManager.GetActiveScene().name + base.gameObject.name;
		icollider = GetComponent<Collider>();
		if (!icollider)
		{
			return;
		}
		if (interact_type_set == interact_type.item || interact_type_set == interact_type.chest)
		{
			if ((bool)chest_closed)
			{
				chest_closed.SetActive(value: true);
			}
			if ((bool)chest_opened)
			{
				chest_opened.SetActive(value: false);
			}
			if (game_manager.gm.check_picked_item(save_id))
			{
				icollider.enabled = false;
				is_used = true;
				if ((bool)chest_opened)
				{
					chest_opened.SetActive(value: true);
				}
				if ((bool)chest_closed)
				{
					chest_closed.SetActive(value: false);
				}
			}
		}
		_ = interact_type_set;
		_ = 1;
		if (interact_type_set == interact_type.callboss && game_manager.gm.check_defeated_boss(save_id))
		{
			icollider.enabled = false;
			is_used = true;
		}
		if (interact_type_set == interact_type.tutorial_show && game_manager.gm.check_picked_item(save_id))
		{
			icollider.enabled = false;
			is_used = true;
		}
	}

	public void on_used()
	{
		if (interact_type_set == interact_type.item || interact_type_set == interact_type.chest)
		{
			game_manager.gm.add_picked_item_name(save_id);
			icollider.enabled = false;
			is_used = true;
			play_ani();
		}
		if (interact_type_set == interact_type.tutorial_show)
		{
			game_manager.gm.add_picked_item_name(save_id);
			icollider.enabled = false;
			is_used = true;
		}
		if (interact_type_set == interact_type.save)
		{
			string text = SceneManager.GetActiveScene().name;
			game_manager.gm.add_entered_save_scene_name(text);
			game_manager.gm.game_data.last_save_scene = text;
		}
		if (interact_type_set == interact_type.callboss)
		{
			game_manager.gm.add_defeated_boss_name(save_id);
			icollider.enabled = false;
			is_used = true;
		}
	}

	public void play_ani()
	{
		if ((bool)chest_opened)
		{
			chest_opened.SetActive(value: true);
			audio_manager.am.play_audio_ui("openchest");
			open_ps.Play();
		}
		if ((bool)chest_closed)
		{
			chest_closed.SetActive(value: false);
		}
	}
}
