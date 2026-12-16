using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class game_manager : MonoBehaviour
{
	public static game_manager gm;

	public int gameversion = 100;

	public game_data game_data;

	public bool in_pray;

	public bool in_loading;

	public bool in_event;

	public bool in_pause;

	public bool in_talk;

	public bool in_info;

	public bool show_gameover_event = true;

	public string last_attack_monster_id;

	public string player_save_name = "player_save_00";

	public GameObject damage_text_base;

	public GameObject damage_text_yellow_base;

	public damage_text[] all_damage_text;

	public damage_text[] all_damage_yellow_text;

	public int next_damage_text_id;

	public int next_damage_text_yellow_id;

	private void Awake()
	{
		if (!gm)
		{
			gm = this;
			get_new_game_data();
			Object.DontDestroyOnLoad(base.gameObject);
			InvokeRepeating("check", 0.1f, 0.1f);
			game_data.player_cur_hp = game_data.player_max_hp;
			game_data.player_cur_heal = game_data.player_max_heal;
			get_damage_text_ready();
		}
		else
		{
			Object.DestroyImmediate(base.gameObject);
		}
		if (!Application.isMobilePlatform)
		{
			Cursor.visible = false;
			Cursor.lockState = CursorLockMode.Locked;
		}
	}

	private void check()
	{
	}

	public void add_entered_scene_name(string scene_name)
	{
		if (!check_entered_scene(scene_name))
		{
			game_data.all_entered_scene.Add(scene_name);
		}
	}

	public bool check_entered_scene(string scene_name)
	{
		bool result = false;
		if (game_data.all_entered_scene.Contains(scene_name))
		{
			result = true;
		}
		return result;
	}

	public void add_defeated_boss_name(string boss_name)
	{
		if (!check_defeated_boss(boss_name))
		{
			game_data.all_defeated_boss.Add(boss_name);
		}
	}

	public bool check_defeated_boss(string boss_name)
	{
		bool result = false;
		if (game_data.all_defeated_boss.Contains(boss_name))
		{
			result = true;
		}
		return result;
	}

	public void add_picked_item_name(string item_name)
	{
		if (!check_picked_item(item_name))
		{
			game_data.all_picked_item.Add(item_name);
		}
	}

	public bool check_picked_item(string item_name)
	{
		bool result = false;
		if (game_data.all_picked_item.Contains(item_name))
		{
			result = true;
		}
		return result;
	}

	public void add_used_switch_name(string switch_name)
	{
		if (!check_used_switch(switch_name))
		{
			game_data.all_used_switch.Add(switch_name);
		}
	}

	public bool check_used_switch(string switch_name)
	{
		bool result = false;
		if (game_data.all_used_switch.Contains(switch_name))
		{
			result = true;
		}
		return result;
	}

	public void add_entered_save_scene_name(string save_name)
	{
		if (!check_entered_save_scene(save_name))
		{
			game_data.all_entered_save_scene.Add(save_name);
		}
	}

	public bool check_entered_save_scene(string save_name)
	{
		bool result = false;
		if (game_data.all_entered_save_scene.Contains(save_name))
		{
			result = true;
		}
		return result;
	}

	public void get_new_game_data()
	{
		game_data = new game_data();
		game_data.all_entered_scene = new List<string>();
		game_data.all_defeated_boss = new List<string>();
		game_data.all_picked_item = new List<string>();
		game_data.all_used_switch = new List<string>();
		game_data.all_entered_save_scene = new List<string>();
		game_data.gameversion = gameversion;
		game_data.player_max_heal = 40f;
		game_data.player_max_hp = 60;
		game_data.player_damage = 10;
		game_data.coin = 0;
		game_data.arrow = 0;
	}

	public void resporn_player()
	{
		game_data.player_cur_hp = game_data.player_max_hp;
	}

	public void reset_player_data()
	{
		get_new_game_data();
		game_data.player_cur_hp = game_data.player_max_hp;
		game_data.player_cur_heal = game_data.player_max_heal;
	}

	public void save_player_data()
	{
		string text = "";
		text = JsonUtility.ToJson(game_data);
		gm.SaveData(player_save_name, text);
	}

	public void SaveData(string dataname, string datastring)
	{
		File.WriteAllText(Path.Combine(Application.persistentDataPath, dataname + ".json"), datastring);
	}

	public void read_player_data(string pd)
	{
		game_data game_data2 = JsonUtility.FromJson<game_data>(pd);
		if (game_data2 != null && game_data2.gameversion > gameversion - 100 && game_data2.gameversion <= gameversion)
		{
			gm.game_data = game_data2;
			gm.game_data.gameversion = gameversion;
		}
	}

	public string LoadData(string dataname)
	{
		player_save_name = dataname;
		string path = Path.Combine(Application.persistentDataPath, dataname + ".json");
		string result = "";
		if (File.Exists(path))
		{
			result = File.ReadAllText(path);
		}
		return result;
	}

	public void show_damage_text(Vector3 pos, int dmg, int crttype)
	{
		if (crttype == 0)
		{
			next_damage_text_id++;
			if (next_damage_text_id >= all_damage_text.Length)
			{
				next_damage_text_id = 0;
			}
			all_damage_text[next_damage_text_id].show_damage(pos, dmg);
		}
		else
		{
			next_damage_text_yellow_id++;
			if (next_damage_text_yellow_id >= all_damage_yellow_text.Length)
			{
				next_damage_text_yellow_id = 0;
			}
			all_damage_yellow_text[next_damage_text_yellow_id].show_damage(pos, dmg);
		}
	}

	public void get_damage_text_ready()
	{
		all_damage_text = new damage_text[16];
		for (int i = 0; i < all_damage_text.Length; i++)
		{
			GameObject gameObject = Object.Instantiate(damage_text_base, base.transform.position, base.transform.rotation);
			gameObject.transform.parent = base.transform;
			all_damage_text[i] = gameObject.GetComponent<damage_text>();
		}
		all_damage_yellow_text = new damage_text[16];
		for (int j = 0; j < all_damage_yellow_text.Length; j++)
		{
			GameObject gameObject2 = Object.Instantiate(damage_text_yellow_base, base.transform.position, base.transform.rotation);
			gameObject2.transform.parent = base.transform;
			all_damage_yellow_text[j] = gameObject2.GetComponent<damage_text>();
		}
	}

	private void OnApplicationFocus(bool hasFocus)
	{
		if (hasFocus && !Application.isMobilePlatform)
		{
			Cursor.visible = false;
			Cursor.lockState = CursorLockMode.Locked;
		}
	}
}
