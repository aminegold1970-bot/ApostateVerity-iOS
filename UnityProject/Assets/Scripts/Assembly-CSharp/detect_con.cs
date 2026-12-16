using UnityEngine;
using UnityEngine.SceneManagement;

public class detect_con : MonoBehaviour
{
	public cha_con cha_con;

	public string cache_scene_name;

	public interact_con ic_cache;

	public bool can_interact;

	private void Start()
	{
		game_manager.gm.in_loading = false;
		InvokeRepeating("check_interact", 0.1f, 0.1f);
	}

	public void check_interact()
	{
		if (game_manager.gm.in_pray || game_manager.gm.in_pause || game_manager.gm.in_event || game_manager.gm.in_talk || game_manager.gm.in_loading || !ic_cache)
		{
			return;
		}
		float num = Mathf.Abs(ic_cache.transform.position.x - base.transform.position.x);
		if (num > 3f)
		{
			ic_cache = null;
			in_game_ui.igu.hide_info_bar();
			can_interact = false;
		}
		else if (num < 0.7f)
		{
			if (!cha_con.cha_physic.is_ground)
			{
				in_game_ui.igu.hide_info_bar();
				can_interact = false;
			}
			else if (!ic_cache.is_used)
			{
				detect_show_infobar(ic_cache);
				can_interact = true;
			}
			else
			{
				in_game_ui.igu.hide_info_bar();
				can_interact = false;
			}
		}
		else
		{
			in_game_ui.igu.hide_info_bar();
			can_interact = false;
		}
	}

	public void detect_do_interact()
	{
		if (!can_interact || !ic_cache || game_manager.gm.in_loading || game_manager.gm.in_event || game_manager.gm.in_pause || game_manager.gm.in_pray)
		{
			return;
		}
		if (ic_cache.interact_type_set == interact_con.interact_type.save)
		{
			in_game_ui.igu.show_save_bar();
			cha_con.cha_do_pray();
			in_game_ui.igu.hide_info_bar();
			game_manager.gm.in_pray = true;
			ic_cache.on_used();
			game_manager.gm.save_player_data();
		}
		else if (ic_cache.interact_type_set == interact_con.interact_type.port)
		{
			in_game_ui.igu.hide_info_bar();
			if (!game_manager.gm.in_loading)
			{
				audio_manager.am.play_audio_ui("enter");
				pre_load_scene();
			}
		}
		else if (ic_cache.interact_type_set == interact_con.interact_type.talk)
		{
			in_game_ui.igu.hide_info_bar();
			talk_data_con component = ic_cache.GetComponent<talk_data_con>();
			if ((bool)component)
			{
				in_game_ui.igu.show_talk_bar();
				game_manager.gm.in_talk = true;
				in_game_ui.igu.talk_con.talk_data_con = component;
				in_game_ui.igu.talk_con.start_new_talk();
			}
		}
		else if (ic_cache.interact_type_set == interact_con.interact_type.item)
		{
			if (!ic_cache.is_used)
			{
				in_game_ui.igu.hide_info_bar();
				can_interact = false;
				ic_cache.on_used();
				got_new_item();
			}
		}
		else if (ic_cache.interact_type_set == interact_con.interact_type.chest && !ic_cache.is_used)
		{
			in_game_ui.igu.hide_info_bar();
			can_interact = false;
			audio_manager.am.play_audio_ui("clickchest");
			Invoke("play_chest_ani", 0.7f);
			Invoke("got_new_item", 1.5f);
			game_manager.gm.in_event = true;
		}
	}

	public void play_chest_ani()
	{
		if ((bool)ic_cache)
		{
			ic_cache.on_used();
		}
	}

	public void got_new_item()
	{
		game_manager.gm.in_event = false;
		if ((bool)ic_cache)
		{
			if (ic_cache.item_type_set == interact_con.item_type.heal)
			{
				cha_con.state_con.do_heal_all();
				cha_con.state_con.update_game_manager();
				cha_con.state_con.refresh_player_ui();
			}
			else if (ic_cache.item_type_set == interact_con.item_type.hp_frag)
			{
				game_manager.gm.game_data.player_max_hp += 11;
				cha_con.state_con.update_game_manager();
				cha_con.state_con.refresh_player_ui();
				in_game_ui.igu.reset_player_hp_bar();
			}
			else if (ic_cache.item_type_set == interact_con.item_type.potion)
			{
				cha_con.state_con.get_heal_point(999f);
				cha_con.state_con.update_game_manager();
				cha_con.state_con.refresh_player_ui();
			}
			else if (ic_cache.item_type_set == interact_con.item_type.bottle_frag)
			{
				game_manager.gm.game_data.player_max_heal += 8f;
				cha_con.state_con.update_game_manager();
				cha_con.state_con.refresh_player_ui();
			}
			else if (ic_cache.item_type_set == interact_con.item_type.damage_frag)
			{
				game_manager.gm.game_data.player_damage += 6;
			}
			else if (ic_cache.item_type_set == interact_con.item_type.coin)
			{
				game_manager.gm.game_data.coin += 100;
			}
			else if (ic_cache.item_type_set == interact_con.item_type.arrow)
			{
				game_manager.gm.game_data.arrow += 3;
			}
			in_game_ui.igu.show_item_info(ic_cache.item_type_set);
			game_manager.gm.save_player_data();
		}
	}

	public void pre_load_scene()
	{
		in_game_ui.igu.hide_player_state_ui();
		in_game_ui.igu.show_screen_mask();
		cache_scene_name = ic_cache.scene_name;
		scene_con.road_port_id = ic_cache.next_scene_born_port_id;
		Invoke("load_scene", 0.7f);
		game_manager.gm.in_loading = true;
	}

	public void load_scene()
	{
		SceneManager.LoadScene(cache_scene_name);
	}

	private void Update()
	{
	}

	public void detect_show_infobar(interact_con ic)
	{
		int t = -1;
		if (ic.interact_type_set == interact_con.interact_type.chest || ic.interact_type_set == interact_con.interact_type.item)
		{
			t = 0;
		}
		else if (ic.interact_type_set == interact_con.interact_type.save)
		{
			t = 1;
		}
		else if (ic.interact_type_set == interact_con.interact_type.talk)
		{
			t = 2;
		}
		else if (ic.interact_type_set == interact_con.interact_type.port)
		{
			t = 3;
		}
		in_game_ui.igu.show_info_bar(t);
	}

	private void OnTriggerEnter(Collider c)
	{
		interact_con component = c.GetComponent<interact_con>();
		if (!component)
		{
			return;
		}
		ic_cache = component;
		if (ic_cache.interact_type_set == interact_con.interact_type.exit)
		{
			if (!game_manager.gm.in_loading)
			{
				pre_load_scene();
			}
		}
		else if (ic_cache.interact_type_set == interact_con.interact_type.callboss)
		{
			if (!ic_cache.is_used)
			{
				boss_intro component2 = ic_cache.GetComponent<boss_intro>();
				if ((bool)component2)
				{
					component2.call_boss();
				}
			}
		}
		else if (ic_cache.interact_type_set == interact_con.interact_type.tutorial_show)
		{
			if (!ic_cache.is_used)
			{
				ic_cache.on_used();
				in_game_ui.igu.show_tutorial(ic_cache.tutorial_id);
			}
		}
		else if (ic_cache.interact_type_set == interact_con.interact_type.tutorial_hide)
		{
			in_game_ui.igu.hide_tutorial();
		}
	}
}
